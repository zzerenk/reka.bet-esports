from flask import Blueprint, jsonify, request
from database import get_db_connection
import jwt
import os

admin_bp = Blueprint('admin', __name__)
SECRET_KEY = os.getenv('SECRET_KEY', 'reka_bet_super_secret_key_2025')

# Yardımcı: Token ve Rol Kontrolü
def check_role(allowed_roles):
    token = request.headers.get('Authorization')
    if not token: return False
    try:
        if token.startswith('Bearer '): token = token.split(" ")[1]
        data = jwt.decode(token, SECRET_KEY, algorithms=['HS256'])
        return data['role'] in allowed_roles
    except: return False

# =======================================================
# 1. ONAY MEKANİZMASI (APPROVE / REJECT)
# =======================================================
@admin_bp.route('/api/admin/approve', methods=['POST'])
def approve_item():
    if not check_role(['admin']): return jsonify({'message': 'Yetkisiz'}), 403
    
    # Body: { "type": "turnuvalar", "id": 100, "decision": "approve" }
    data = request.json
    table_name = data.get('type') # 'turnuvalar', 'maclar', 'takimlar'
    item_id = data.get('id')
    decision = data.get('decision') # 'approve' veya 'reject'
    
    conn = get_db_connection()
    cursor = conn.cursor()
    try:
        if decision == 'approve':
            # SQL tarafındaki sp_approve_item fonksiyonunu çağırıyoruz
            cursor.execute("SELECT sp_approve_item(%s, %s)", (table_name, item_id))
            msg = "Kayıt başarıyla onaylandı."
        else:
            # Reddedilirse "Reddedildi" statüsüne çekiyoruz veya siliyoruz
            # Basitlik için statü güncelliyoruz:
            query = f"UPDATE {table_name} SET onay_durumu = 'Reddedildi' WHERE {table_name[:-1]}_id = %s" # basit plural-singular mantığı
            # Doğrusu dinamik SQL ama şimdilik manuel mapping daha güvenli:
            id_col = "turnuva_id" if table_name == "turnuvalar" else "mac_id" if table_name == "maclar" else "takim_id"
            cursor.execute(f"UPDATE {table_name} SET onay_durumu = 'Reddedildi' WHERE {id_col} = %s", (item_id,))
            msg = "Kayıt reddedildi."
            
        conn.commit()
        return jsonify({'success': True, 'message': msg})
    except Exception as e:
        conn.rollback()
        return jsonify({'success': False, 'message': str(e)}), 500
    finally:
        cursor.close(); conn.close()

# =======================================================
# 2. GENEL CRUD (Admin Doğrudan İşlem)
# =======================================================
@admin_bp.route('/api/admin/crud/<string:entity_type>', methods=['POST', 'PUT', 'DELETE'])
def admin_crud(entity_type):
    # entity_type: 'tournament', 'match', 'team', 'user'
    if not check_role(['admin']): return jsonify({'message': 'Yetkisiz'}), 403
    
    data = request.json or {}
    method = request.method
    conn = get_db_connection()
    cursor = conn.cursor()
    
    try:
        if entity_type == 'user':
            if method == 'DELETE': # Soft Delete
                user_id = request.args.get('id')
                cursor.execute("SELECT sp_admin_soft_delete_user(%s)", (user_id,))
                
            elif method == 'PUT': # Güncelleme
                cursor.execute("SELECT sp_admin_update_user(%s, %s, %s, %s, %s)",
                              (data['userId'], data['email'], data['rol'], data['uyelikTipi'], data['aktifMi']))
                              
        elif entity_type == 'tournament':
            if method == 'POST': # Ekleme (Doğrudan Onaylı)
                cursor.execute("SELECT sp_create_tournament('admin', %s, %s, %s, %s)",
                              (data['seriId'], data['isim'], data['baslangic'], data['bitis']))
            elif method == 'DELETE':
                t_id = request.args.get('id')
                cursor.execute("SELECT sp_delete_tournament('admin', %s)", (t_id,))
                
        # ... (Diğer tipler için benzer mantık eklenebilir) ...
        
        conn.commit()
        return jsonify({'success': True, 'message': 'İşlem başarılı'})
    except Exception as e:
        conn.rollback()
        return jsonify({'success': False, 'message': str(e)}), 500
    finally:
        cursor.close(); conn.close()

# =======================================================
# 3. VERİ LİSTELEME (Dashboard İçin)
# =======================================================
@admin_bp.route('/api/admin/list/<string:entity_type>', methods=['GET'])
def admin_list(entity_type):
    if not check_role(['admin', 'moderator']): return jsonify({'message': 'Yetkisiz'}), 403
    
    conn = get_db_connection()
    cursor = conn.cursor()
    
    if entity_type == 'users':
        cursor.execute("SELECT * FROM sp_admin_list_users(NULL, 100)")
    elif entity_type == 'pending':
        # Bekleyen İşlemler
        cursor.execute("SELECT turnuva_id as id, isim, 'turnuvalar' as type, 'Turnuva' as label FROM turnuvalar WHERE onay_durumu = 'Beklemede' UNION ALL SELECT mac_id as id, 'Maç #' || mac_id as isim, 'maclar' as type, 'Maç' as label FROM maclar WHERE onay_durumu = 'Beklemede'")
        
    data = cursor.fetchall()
    cursor.close(); conn.close()
    return jsonify(data)