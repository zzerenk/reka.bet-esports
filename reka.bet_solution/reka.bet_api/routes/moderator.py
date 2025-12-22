from flask import Blueprint, jsonify, request
from database import get_db_connection
import jwt
import os

mod_bp = Blueprint('moderator', __name__)
SECRET_KEY = os.getenv('SECRET_KEY', 'reka_bet_super_secret_key_2025')

# Token Kontrolü (Middleware benzeri)
def check_mod_token():
    token = request.headers.get('Authorization')
    if not token: return False
    try:
        if token.startswith('Bearer '): token = token.split(" ")[1]
        data = jwt.decode(token, SECRET_KEY, algorithms=['HS256'])
        return data['role'] in ['admin', 'moderator']
    except: return False

# MAÇ EKLEME İSTEĞİ (Beklemede olarak kaydeder)
@mod_bp.route('/api/moderator/request-match', methods=['POST'])
def request_match():
    if not check_mod_token(): return jsonify({'message': 'Yetkisiz'}), 403
    
    data = request.json
    # Stored Procedure Çağrısı
    conn = get_db_connection()
    cursor = conn.cursor()
    try:
        cursor.execute("""
            SELECT moderator_add_match_request(%s, %s, %s, %s, %s)
        """, (data['turnuvaId'], data['takim1Id'], data['takim2Id'], data['tarih'], data['format']))
        conn.commit()
        return jsonify({'success': True, 'message': 'Maç isteği admine iletildi.'})
    except Exception as e:
        conn.rollback()
        return jsonify({'success': False, 'message': str(e)}), 500
    finally:
        cursor.close(); conn.close()