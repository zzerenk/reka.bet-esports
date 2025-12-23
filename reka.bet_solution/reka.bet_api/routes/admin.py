from flask import Blueprint, jsonify, request
from database import get_db_connection
import jwt
import os

admin_bp = Blueprint('admin', __name__)
SECRET_KEY = os.getenv('SECRET_KEY', 'reka_bet_super_secret_key_2025')

def check_role(allowed_roles):
    token = request.headers.get('Authorization')
    if not token: return False
    try:
        if token.startswith('Bearer '): token = token.split(" ")[1]
        data = jwt.decode(token, SECRET_KEY, algorithms=['HS256'])
        return data['role'] in allowed_roles
    except: return False

# =======================================================
# 1. VERİ LİSTELEME (SENİN İSTEDİĞİN SADE YAPI)
# =======================================================
# =======================================================
# 1. VERİ LİSTELEME (DÜZELTİLMİŞ VERSİYON)
# =======================================================
@admin_bp.route('/api/admin/list/<string:entity_type>', methods=['GET'])
def admin_list(entity_type):
    if not check_role(['admin', 'moderator']): 
        return jsonify({'message': 'Yetkisiz'}), 403
    
    conn = get_db_connection()
    cursor = conn.cursor()
    data = []

    try:
        # --- KULLANICILAR (MANUEL FORMATLAMA) ---
        if entity_type == 'users': 
            cursor.execute("SELECT * FROM sp_admin_list_users(NULL, 100)")
            rows = cursor.fetchall() # Veriyi burada çekiyoruz
            
            for row in rows:
                data.append({
                    "user_id": row['user_id'], 
                    "kullanici_adi": row['kullanici_adi'],
                    "email": row['email'],
                    "rol": row['rol'],
                    "uyelik_tipi": row['uyelik_tipi'],
                    # Decimal -> Float
                    "bakiye": float(row['bakiye']) if row['bakiye'] is not None else 0.0,
                    "aktif_mi": row['aktif_mi'],
                    # Tarih -> ISO String
                    "kayit_tarihi": row['kayit_tarihi'].isoformat() if row['kayit_tarihi'] else None
                })
            # DİKKAT: Burada data artık dolu, aşağıda tekrar fetchall yapmayacağız!

        # --- TURNUVALAR ---
        elif entity_type == 'tournaments':
            query = """
                SELECT 
                    t.turnuva_id, t.isim, o.isim as oyun_adi, 
                    TO_CHAR(t.baslangic_tarihi, 'YYYY-MM-DD"T"HH24:MI:SS') as baslangic_tarihi,
                    TO_CHAR(t.bitis_tarihi, 'YYYY-MM-DD"T"HH24:MI:SS') as bitis_tarihi,
                    t.onay_durumu, t.aktif_mi, l.logo_url as logo_url
                FROM turnuvalar t
                LEFT JOIN seriler s ON t.seri_id = s.seri_id
                LEFT JOIN ligler l ON s.lig_id = l.lig_id
                LEFT JOIN oyunlar o ON l.oyun_id = o.oyun_id
                ORDER BY t.baslangic_tarihi DESC
            """
            cursor.execute(query)
            data = cursor.fetchall() # Turnuva verisini burada çekiyoruz

        # --- MAÇLAR ---
        elif entity_type == 'matches':
            query = """
                SELECT 
                    m.mac_id, t.isim as turnuva_adi, tk1.isim as takim1_adi, tk2.isim as takim2_adi,
                    TO_CHAR(m.planlanan_tarih, 'YYYY-MM-DD"T"HH24:MI:SS') as planlanan_tarih,
                    m.mac_durumu, m.onay_durumu, m.skor_takim1, m.skor_takim2, m.canli_yayin_url
                FROM maclar m
                LEFT JOIN turnuvalar t ON m.turnuva_id = t.turnuva_id
                LEFT JOIN takimlar tk1 ON m.takim1_id = tk1.takim_id
                LEFT JOIN takimlar tk2 ON m.takim2_id = tk2.takim_id
                ORDER BY m.planlanan_tarih DESC
            """
            cursor.execute(query)
            data = cursor.fetchall() # Maç verisini burada çekiyoruz

        # --- TAKIMLAR ---
        elif entity_type == 'teams':
            cursor.execute("SELECT takim_id, isim, logo_url, kisaltma, onay_durumu FROM takimlar ORDER BY isim ASC")
            data = cursor.fetchall() # Takım verisini burada çekiyoruz

        # --- PENDING ---
        elif entity_type == 'pending':
            cursor.execute("""
                SELECT turnuva_id as id, isim as name, 'tournaments' as type, 'Turnuva' as label, 
                       'admin' as requested_by, now() as request_date, 'create' as action 
                FROM turnuvalar WHERE onay_durumu = 'Beklemede' 
                UNION ALL 
                SELECT mac_id as id, 'Maç #' || mac_id as name, 'matches' as type, 'Maç' as label,
                       'admin' as requested_by, now() as request_date, 'create' as action
                FROM maclar WHERE onay_durumu = 'Beklemede'
            """)
            data = cursor.fetchall() # Onay bekleyenleri burada çekiyoruz
        elif entity_type == 'series':
            # Turnuva oluştururken hangi oyunu/seriyi seçeceğimizi listeler
            # s.isim olmadığı için Lig ismini (l.isim) kullanıyoruz.
            # Örn: "Şampiyonluk Ligi (League of Legends)"
            cursor.execute("""
                SELECT s.seri_id, l.isim || ' (' || o.isim || ')' as gorunen_isim 
                FROM seriler s
                JOIN ligler l ON s.lig_id = l.lig_id
                JOIN oyunlar o ON l.oyun_id = o.oyun_id
                ORDER BY o.isim, l.isim
            """)
            data = cursor.fetchall()
            
    except Exception as e:
        print(f"Liste Hatası ({entity_type}): {e}")
        return jsonify([])
    finally:
        cursor.close(); conn.close()
        
    return jsonify(data)

# =======================================================
# 2. CRUD İŞLEMLERİ (Schema Uyumlu)
# =======================================================
# =======================================================
# 2. CRUD İŞLEMLERİ (TAM VE GÜNCEL VERSİYON)
# =======================================================
@admin_bp.route('/api/admin/crud/<string:entity_type>', methods=['POST', 'PUT', 'DELETE'])
def admin_crud(entity_type):
    # 1. Yetki Kontrolü
    if not check_role(['admin']): 
        return jsonify({'message': 'Yetkisiz'}), 403
    
    # 2. Veri Okuma
    # Frontend bazen { data: { ... } } bazen direkt { ... } gönderir, ikisini de yakalıyoruz
    raw_data = request.json or {}
    data = raw_data.get('data', raw_data) 
    
    # ID'yi güvenli şekilde al (Dışarıda veya içeride olabilir)
    item_id = raw_data.get('id') or data.get('id')
    
    method = request.method
    conn = get_db_connection()
    cursor = conn.cursor()
    
    # Yardımcı: Boş string gelen tarihleri None (NULL) yapar
    def clean_val(val):
        return None if val == "" else val

    try:
        # --- USERS ---
        if entity_type in ['users', 'user']:
            if method == 'POST': 
                cursor.execute("SELECT sp_admin_create_user(%s, %s, %s, %s, %s, %s)", 
                              (data.get('kullanici_adi'), data.get('email'), data.get('sifre'), 
                               data.get('rol'), 'standart', data.get('bakiye') or 0))
            elif entity_type in ['users', 'user'] and method == 'PUT':
             cursor.execute("SELECT sp_admin_update_user(%s, %s, %s, %s, %s, %s, %s)",
                           (item_id, 
                            data.get('email'), 
                            data.get('rol'), 
                            'standart', 
                            data.get('aktif_mi'),
                            data.get('kullanici_adi'), # Yeni
                            data.get('bakiye')))       # Yeni
            elif method == 'DELETE': 
                # SQL Fonksiyon ismini düzelttik: sp_admin_delete_user
                cursor.execute("SELECT sp_admin_delete_user(%s)", (item_id,))
                

        # --- TURNUVALAR ---
        elif entity_type in ['tournaments', 'tournament']:
            if method == 'POST':
                # DÜZELTME: Sabit 1 yerine frontend'den gelen seriId kullanılıyor
                cursor.execute("SELECT sp_create_tournament('admin', %s, %s, %s, %s)", 
                              (data.get('seriId'), data.get('isim'), 
                               clean_val(data.get('baslangicTarihi')), 
                               clean_val(data.get('bitisTarihi'))))
            elif entity_type in ['tournaments', 'tournament'] and method == 'PUT':
             cursor.execute("SELECT sp_update_tournament('admin', %s, %s, %s, %s, %s)", 
                           (item_id, 
                            data.get('isim'),
                            data.get('seriId'),          # Yeni (Dropdown'dan)
                            clean_val(data.get('baslangicTarihi')), 
                            clean_val(data.get('bitisTarihi'))))
            elif method == 'DELETE':
                cursor.execute("SELECT sp_delete_tournament('admin', %s)", (item_id,))

        # --- TAKIMLAR ---
        elif entity_type in ['teams', 'team']:
            if method == 'POST':
                cursor.execute("SELECT sp_create_team('admin', %s, %s, %s)", 
                              (data.get('isim'), data.get('kisaltma'), data.get('logoUrl')))
            elif entity_type in ['teams', 'team'] and method == 'PUT':
             cursor.execute("SELECT sp_update_team('admin', %s, %s, %s, %s)", 
                           (item_id, 
                            data.get('isim'), 
                            data.get('logoUrl'),
                            data.get('kisaltma'))) # Yeni
            elif method == 'DELETE':
                cursor.execute("SELECT sp_delete_team('admin', %s)", (item_id,))

        # --- MAÇLAR ---
        elif entity_type in ['matches', 'match']:
            if method == 'POST':
                cursor.execute("SELECT sp_create_match('admin', %s, %s, %s, %s, %s)", 
                              (data.get('turnuvaId'), data.get('takim1Id'), data.get('takim2Id'), 
                               clean_val(data.get('planlananTarih')), data.get('format')))
            elif entity_type in ['matches', 'match'] and method == 'PUT':
             cursor.execute("SELECT sp_update_match('admin', %s, %s, %s, %s, %s, %s, %s)", 
                           (item_id,
                            data.get('turnuvaId'),
                            data.get('takim1Id'),
                            data.get('takim2Id'),
                            clean_val(data.get('planlananTarih')),
                            data.get('format'),
                            data.get('canliYayinUrl')))
            elif method == 'DELETE':
                cursor.execute("SELECT sp_delete_match('admin', %s)", (item_id,))

        conn.commit()
        return jsonify({'success': True, 'message': 'İşlem başarılı'})

    except Exception as e:
        conn.rollback()
        print(f"CRUD Error ({entity_type} - {method}): {e}") # Hatayı konsola yazdır
        return jsonify({'success': False, 'message': str(e)}), 500
    finally:
        cursor.close(); conn.close()

# ONAY İŞLEMİ
@admin_bp.route('/api/admin/approve', methods=['POST'])
def approve_item():
    if not check_role(['admin']): return jsonify({'message': 'Yetkisiz'}), 403
    data = request.json
    
    table_map = {'tournaments': 'turnuvalar', 'matches': 'maclar', 'teams': 'takimlar'}
    table_name = table_map.get(data.get('type'), data.get('type'))
    item_id = data.get('id')
    id_col = "turnuva_id" if "turnuva" in table_name else "mac_id" if "mac" in table_name else "takim_id"
    
    conn = get_db_connection(); cursor = conn.cursor()
    try:
        if data.get('decision') == 'approve':
            cursor.execute("SELECT sp_approve_item(%s, %s)", (table_name, item_id))
        else:
            cursor.execute(f"UPDATE {table_name} SET onay_durumu = 'Reddedildi' WHERE {id_col} = %s", (item_id,))
        conn.commit()
        return jsonify({'success': True})
    except Exception as e:
        conn.rollback(); return jsonify({'success': False, 'message': str(e)}), 500
    finally:
        cursor.close(); conn.close()