from flask import Blueprint, jsonify
from database import get_db_connection

users_bp = Blueprint('users', __name__)

# Cüzdan Geçmişi
@users_bp.route('/api/users/<int:user_id>/wallet', methods=['GET'])
def get_wallet_history(user_id):
    conn = get_db_connection()
    cursor = conn.cursor()
    
    query = """
        SELECT 
            TO_CHAR(tarih, 'YYYY-MM-DD"T"HH24:MI:SS') as tarih, 
            islem_tipi as "islemTipi", 
            tutar, 
            aciklama 
        FROM cuzdan_hareketleri 
        WHERE user_id = %s 
        ORDER BY tarih DESC
    """
    cursor.execute(query, (user_id,))
    history = cursor.fetchall()
    
    cursor.close()
    conn.close()
    return jsonify(history)

# Kupon Geçmişi
@users_bp.route('/api/users/<int:user_id>/coupons', methods=['GET'])
def get_user_coupons(user_id):
    conn = get_db_connection()
    cursor = conn.cursor()
    
    query = """
        SELECT 
            kupon_id as "kuponId", 
            yatirilan_tutar as "tutar", 
            toplam_oran as "oran", 
            olasi_kazanc as "kazanc", 
            durum, 
            TO_CHAR(oynanma_tarihi, 'YYYY-MM-DD"T"HH24:MI:SS') as "tarih"
        FROM kuponlar 
        WHERE user_id = %s 
        ORDER BY oynanma_tarihi DESC
    """
    cursor.execute(query, (user_id,))
    coupons = cursor.fetchall()
    
    cursor.close()
    conn.close()
    return jsonify(coupons)