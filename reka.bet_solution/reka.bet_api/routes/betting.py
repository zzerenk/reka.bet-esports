from flask import Blueprint, jsonify, request
from database import get_db_connection

betting_bp = Blueprint('betting', __name__)

@betting_bp.route('/api/bets/place', methods=['POST'])
def place_bet():
    data = request.json
    user_id = data.get('userId')
    amount = data.get('tutar')
    total_odds = data.get('toplamOran')
    matches = data.get('maclar') # Liste: [{bahisId: 1, oran: 1.85}, ...]

    conn = get_db_connection()
    cursor = conn.cursor()

    try:
        # 1. Bakiye Kontrolü
        cursor.execute("SELECT cuzdan_bakiyesi FROM users WHERE user_id = %s", (user_id,))
        current_balance = cursor.fetchone()['cuzdan_bakiyesi']

        if current_balance < amount:
            return jsonify({'success': False, 'message': 'Yetersiz bakiye!'}), 400

        # 2. Bakiyeden Düş ve Hareket Ekle
        new_balance = float(current_balance) - float(amount)
        cursor.execute("UPDATE users SET cuzdan_bakiyesi = %s WHERE user_id = %s", (new_balance, user_id))
        
        cursor.execute("""
            INSERT INTO cuzdan_hareketleri (user_id, islem_tipi, tutar, aciklama) 
            VALUES (%s, 'Bahis_Yatirma', %s, 'Kupon Oynandı')
        """, (user_id, -amount))

        # 3. Kuponu Oluştur
        potential_win = float(amount) * float(total_odds)
        cursor.execute("""
            INSERT INTO kuponlar (user_id, yatirilan_tutar, toplam_oran, olasi_kazanc, durum) 
            VALUES (%s, %s, %s, %s, 'Bekliyor') RETURNING kupon_id
        """, (user_id, amount, total_odds, potential_win))
        
        kupon_id = cursor.fetchone()['kupon_id']

        # 4. Kupon Detaylarını (Maçları) Ekle
        for match in matches:
            cursor.execute("""
                INSERT INTO kupon_detaylari (kupon_id, bahis_id, oynanan_oran) 
                VALUES (%s, %s, %s)
            """, (kupon_id, match['bahisId'], match['oran']))

        conn.commit() # İşlemi onayla
        
        return jsonify({'success': True, 'message': 'Kupon başarıyla oynandı!', 'newBalance': new_balance})

    except Exception as e:
        conn.rollback() # Hata olursa her şeyi geri al (Para gitmesin)
        print(f"Hata: {e}")
        return jsonify({'success': False, 'message': 'Bir hata oluştu'}), 500
    finally:
        cursor.close()
        conn.close()