from flask import Blueprint, jsonify, request
from database import get_db_connection
import jwt
import os
import json

betting_bp = Blueprint('betting', __name__)
SECRET_KEY = os.getenv('SECRET_KEY', 'reka_bet_super_secret_key_2025')

# Token Kontrolü
def get_logged_in_user_id():
    token = request.headers.get('Authorization')
    if not token: return None
    try:
        if token.startswith('Bearer '): token = token.split(" ")[1]
        data = jwt.decode(token, SECRET_KEY, algorithms=['HS256'])
        return data['sub'] # user_id
    except: return None

@betting_bp.route('/api/bets/place', methods=['POST'])
def place_bet():
    user_id = get_logged_in_user_id()
    if not user_id:
        return jsonify({'success': False, 'message': 'Lütfen önce giriş yapınız.'}), 401

    data = request.json
    # Beklenen JSON: { "tutar": 100, "kupon": [ { "macId": 905, "secenek": "MS 1", "oran": 1.45 }, ... ] }
    yatirilan_tutar = data.get('tutar')
    bahisler = data.get('kupon', [])

    if not yatirilan_tutar or yatirilan_tutar <= 0:
        return jsonify({'success': False, 'message': 'Geçersiz tutar.'}), 400
    if not bahisler:
        return jsonify({'success': False, 'message': 'Kupon boş olamaz.'}), 400

    conn = get_db_connection()
    cursor = conn.cursor()

    try:
        # 1. Bakiye Kontrolü
        cursor.execute("SELECT cuzdan_bakiyesi FROM users WHERE user_id = %s", (user_id,))
        bakiye = cursor.fetchone()[0]

        if float(bakiye) < float(yatirilan_tutar):
            return jsonify({'success': False, 'message': 'Yetersiz bakiye!'}), 400

        # 2. Toplam Oran Hesaplama
        toplam_oran = 1.0
        for b in bahisler:
            toplam_oran *= float(b['oran'])
        
        olasi_kazanc = float(yatirilan_tutar) * toplam_oran

        # 3. Kuponu Oluştur (Transaction Başlangıcı)
        cursor.execute("""
            INSERT INTO kuponlar (user_id, yatirilan_tutar, toplam_oran, olasi_kazanc, durum)
            VALUES (%s, %s, %s, %s, 'Bekliyor') RETURNING kupon_id
        """, (user_id, yatirilan_tutar, toplam_oran, olasi_kazanc))
        kupon_id = cursor.fetchone()[0]

        # 4. Kupon Detaylarını Ekle ve Bakiyeyi Düş
        for b in bahisler:
            # Not: Gerçek senaryoda 'mac_bahisleri' tablosundan ilgili bahis_id'yi bulmamız gerekir.
            # Şimdilik sistemi basitleştirmek için: Eğer bahis veritabanında tanımlı değilse
            # dinamik olarak 'mac_bahisleri' tablosuna ekleyip oradan ID alıyoruz.
            
            # Bahis ID'yi bulmaya çalış
            cursor.execute("""
                SELECT bahis_id FROM mac_bahisleri 
                WHERE mac_id = %s AND secenek = %s 
                LIMIT 1
            """, (b['macId'], b['secenek']))
            bahis_row = cursor.fetchone()

            if bahis_row:
                bahis_id = bahis_row[0]
            else:
                # Bahis yoksa oluştur (Otomatik sistem)
                cursor.execute("""
                    INSERT INTO mac_bahisleri (mac_id, tur_id, secenek, oran)
                    VALUES (%s, (SELECT tur_id FROM bahis_turleri LIMIT 1), %s, %s)
                    RETURNING bahis_id
                """, (b['macId'], b['secenek'], b['oran']))
                bahis_id = cursor.fetchone()[0]

            # Detay tablosuna ekle
            cursor.execute("""
                INSERT INTO kupon_detaylari (kupon_id, bahis_id, oynanan_oran)
                VALUES (%s, %s, %s)
            """, (kupon_id, bahis_id, b['oran']))

        # 5. Bakiyeyi Güncelle
        cursor.execute("UPDATE users SET cuzdan_bakiyesi = cuzdan_bakiyesi - %s WHERE user_id = %s", (yatirilan_tutar, user_id))

        # 6. Cüzdan Hareketine İşle
        cursor.execute("""
            INSERT INTO cuzdan_hareketleri (user_id, islem_tipi, tutar, aciklama, ilgili_kupon_id)
            VALUES (%s, 'Bahis_Oynama', -%s, %s, %s)
        """, (user_id, yatirilan_tutar, f"Kupon #{kupon_id} Oynandı", kupon_id))

        conn.commit()
        
        # Güncel bakiyeyi dön
        cursor.execute("SELECT cuzdan_bakiyesi FROM users WHERE user_id = %s", (user_id,))
        yeni_bakiye = float(cursor.fetchone()[0])

        return jsonify({
            'success': True, 
            'message': 'Kupon başarıyla oynandı!',
            'newBalance': yeni_bakiye
        })

    except Exception as e:
        conn.rollback()
        print(f"Bet Error: {e}")
        return jsonify({'success': False, 'message': 'İşlem sırasında bir hata oluştu.'}), 500
    finally:
        cursor.close()
        conn.close()