from flask import Blueprint, jsonify, request
from database import get_db_connection

auth_bp = Blueprint('auth', __name__)

@auth_bp.route('/api/auth/login', methods=['POST'])
def login():
    data = request.json
    username = data.get('kullaniciAdi')  # Frontend'den gelen veri
    password = data.get('sifre')

    if not username or not password:
        return jsonify({'success': False, 'message': 'Eksik bilgi'}), 400

    conn = get_db_connection()
    cursor = conn.cursor()

    # Basit giriş kontrolü (Gerçek hayatta şifreler hash'li olmalı)
    query = """
        SELECT user_id, kullanici_adi, email, rol, uyelik_tipi, cuzdan_bakiyesi 
        FROM users 
        WHERE kullanici_adi = %s AND sifre_hash = %s
    """
    cursor.execute(query, (username, password))
    user = cursor.fetchone()

    cursor.close()
    conn.close()

    if user:
        # Frontend'in beklediği formatta dönüyoruz
        return jsonify({
            'success': True,
            'user': {
                'userId': user['user_id'],
                'kullaniciAdi': user['kullanici_adi'],
                'rol': user['rol'],
                'bakiye': float(user['cuzdan_bakiyesi']),
                'token': 'fake-jwt-token-123' # Şimdilik dummy token
            }
        })
    else:
        return jsonify({'success': False, 'message': 'Kullanıcı adı veya şifre hatalı'}), 401