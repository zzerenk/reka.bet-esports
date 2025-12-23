import jwt
import datetime
import os
from flask import Blueprint, jsonify, request
from database import get_db_connection

auth_bp = Blueprint('auth', __name__)

# Gizli anahtar (Normalde .env dosyasından alınır)
SECRET_KEY = os.getenv('SECRET_KEY', 'reka_bet_super_secret_key_2025')

# =======================================================
# 1. LOGIN (Giriş Yap)
# =======================================================
@auth_bp.route('/api/auth/login', methods=['POST'])
def login():
    data = request.json
    username = data.get('kullaniciAdi')
    password = data.get('sifre')

    if not username or not password:
        return jsonify({'success': False, 'message': 'Kullanıcı adı ve şifre zorunludur'}), 400

    conn = get_db_connection()
    cursor = conn.cursor()

    try:
        # Kullanıcıyı bul
        # NOT: Seed verilerinde şifreler düz metin (örn: 'admin123') olduğu için
        # şimdilik direkt karşılaştırıyoruz. Prodüksiyonda hash kontrolü yapılmalı.
        query = """
            SELECT user_id, kullanici_adi, email, rol, uyelik_tipi, cuzdan_bakiyesi, sifre_hash
            FROM users 
            WHERE kullanici_adi = %s AND aktif_mi = TRUE
        """
        cursor.execute(query, (username,))
        user = cursor.fetchone()

        # Kullanıcı yoksa veya şifre yanlışsa
        if not user or user['sifre_hash'] != password:
            return jsonify({'success': False, 'message': 'Kullanıcı adı veya şifre hatalı'}), 401

        # --- JWT TOKEN OLUŞTURMA ---
        token_payload = {
            'sub': str(user['user_id']),              # Subject (Kullanıcı ID)
            'name': user['kullanici_adi'],       # Kullanıcı Adı
            'role': user['rol'],                 # Rol (admin, user vs.)
            'iat': datetime.datetime.utcnow(),   # Oluşturulma zamanı
            'exp': datetime.datetime.utcnow() + datetime.timedelta(hours=2) # 2 Saat geçerli
        }
        
        token = jwt.encode(token_payload, SECRET_KEY, algorithm='HS256')

        # Başarılı Yanıt
        return jsonify({
            'success': True,
            'message': 'Giriş başarılı',
            'user': {
                'userId': user['user_id'],
                'kullaniciAdi': user['kullanici_adi'],
                'email': user['email'],
                'rol': user['rol'],
                'uyelikTipi': user['uyelik_tipi'],
                'bakiye': float(user['cuzdan_bakiyesi']),
                'token': token # Frontend bunu saklayacak
            }
        })

    except Exception as e:
        print(f"Login Hatası: {e}")
        return jsonify({'success': False, 'message': 'Sunucu hatası oluştu'}), 500
    finally:
        cursor.close()
        conn.close()

# =======================================================
# 2. REGISTER (Kayıt Ol)
# =======================================================
@auth_bp.route('/api/auth/register', methods=['POST'])
def register():
    data = request.json
    username = data.get('kullaniciAdi')
    email = data.get('email')
    password = data.get('sifre')
    membership_type = data.get('uyelikTipi', 'standart')

    if not all([username, email, password]):
        return jsonify({'success': False, 'message': 'Tüm alanları doldurunuz'}), 400

    conn = get_db_connection()
    cursor = conn.cursor()

    try:
        # HATA BURADAYDI: [0] ile değil, alias vererek dictionary key ile okuyacağız.
        # "AS new_id" ekledik.
        cursor.execute("SELECT sp_user_register(%s, %s, %s, %s) AS new_id", 
                      (username, email, password, membership_type))
        
        # Dictionary'den 'new_id' anahtarıyla veriyi alıyoruz
        result = cursor.fetchone()
        new_user_id = result['new_id']
        
        conn.commit()

        return jsonify({
            'success': True, 
            'message': 'Kayıt başarılı! Lütfen giriş yapınız.',
            'userId': new_user_id
        })

    except Exception as e:
        conn.rollback()
        error_msg = str(e)
        print(f"Register Hatası: {error_msg}") # Artık gerçek hatayı görürüz
        
        if "users_kullanici_adi_key" in error_msg:
            return jsonify({'success': False, 'message': 'Bu kullanıcı adı zaten alınmış.'}), 409
        elif "users_email_key" in error_msg:
            return jsonify({'success': False, 'message': 'Bu e-posta adresi zaten kullanılıyor.'}), 409
            
        return jsonify({'success': False, 'message': 'Kayıt işlemi başarısız oldu.'}), 500
    finally:
        cursor.close()
        conn.close()