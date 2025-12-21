from flask import Blueprint, jsonify, request
from database import get_db_connection

betting_bp = Blueprint('betting', __name__)

@betting_bp.route('/api/bets/place', methods=['POST'])
def place_bet():
    data = request.json
    user_id = data.get('userId')
    amount = data.get('tutar')
    total_odds = data.get('toplamOran')
    matches = data.get('maclar') # [{bahisId: 1, oran: 1.85}, ...]

    conn = get_db_connection()
    cursor = conn.cursor()

    try:
        # 1. Bakiye Kontrolü
        cursor.execute("SELECT cuzdan_bakiyesi FROM users WHERE user_id = %s", (user_id,))
        row = cursor.fetchone()
        
        if not row:
             return jsonify({'success': False, 'message': 'Kullanıcı bulunamadı'}), 404
             
        current_balance = float(row['cuzdan_bakiyesi'])

        if current_balance < float(amount):
            return jsonify({'success': False, 'message': 'Yetersiz bakiye!'}), 400

        # 2. Kuponu Oluştur (Önce kupon oluşmalı ki ID alalım)
        potential_win = float(amount) * float(total_odds)
        
        cursor.execute("""
            INSERT INTO kuponlar (user_id, yatirilan_tutar, toplam_oran, olasi_kazanc, durum) 
            VALUES (%s, %s, %s, %s, 'Bekliyor') RETURNING kupon_id
        """, (user_id, amount, total_odds, potential_win))
        
        kupon_id = cursor.fetchone()['kupon_id']

        # 3. Bakiyeden Düş ve Hareket Ekle (Kupon ID ile ilişkilendirerek)
        new_balance = current_balance - float(amount)
        cursor.execute("UPDATE users SET cuzdan_bakiyesi = %s WHERE user_id = %s", (new_balance, user_id))
        
        # Schema: ilgili_kupon_id kolonu var, onu dolduruyoruz
        cursor.execute("""
            INSERT INTO cuzdan_hareketleri (user_id, islem_tipi, tutar, ilgili_kupon_id, aciklama) 
            VALUES (%s, 'Bahis_Yatirma', %s, %s, 'Kupon Oynandı')
        """, (user_id, -float(amount), kupon_id))

        # 4. Kupon Detaylarını Ekle
        for match in matches:
            # Schema: kupon_detaylari (kupon_id, bahis_id, oynanan_oran)
            cursor.execute("""
                INSERT INTO kupon_detaylari (kupon_id, bahis_id, oynanan_oran) 
                VALUES (%s, %s, %s)
            """, (kupon_id, match['bahisId'], match['oran']))

        conn.commit()
        
        return jsonify({'success': True, 'message': 'Kupon başarıyla oluşturuldu!', 'newBalance': new_balance})

    except Exception as e:
        conn.rollback()
        print(f"Bahis Hatası: {e}")
        return jsonify({'success': False, 'message': 'Bir hata oluştu'}), 500
    finally:
        cursor.close()
        conn.close()