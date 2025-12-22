from flask import Blueprint, jsonify, request
from database import get_db_connection
import jwt
import os

admin_bp = Blueprint('admin', __name__)
SECRET_KEY = os.getenv('SECRET_KEY', 'reka_bet_super_secret_key_2025')

# Yardımcı Fonksiyon: Token Kontrolü
def check_admin_token():
    token = request.headers.get('Authorization')
    if not token: return False
    try:
        if token.startswith('Bearer '): token = token.split(" ")[1]
        data = jwt.decode(token, SECRET_KEY, algorithms=['HS256'])
        return data['role'] in ['admin', 'moderator']
    except:
        return False

# 1. BEKLEYEN ONAYLAR (Moderatör/Admin İçin)
@admin_bp.route('/api/admin/pending', methods=['GET'])
def get_pending_items():
    if not check_admin_token():
        return jsonify({'message': 'Yetkisiz erişim'}), 403

    conn = get_db_connection()
    cursor = conn.cursor()
    
    # Bekleyen Turnuvalar
    cursor.execute("SELECT turnuva_id, isim, 'Turnuva' as tip FROM turnuvalar WHERE onay_durumu = 'Beklemede'")
    tournaments = cursor.fetchall()
    
    # Bekleyen Maçlar
    cursor.execute("SELECT mac_id, 'Maç' as isim, 'Maç' as tip FROM maclar WHERE onay_durumu = 'Beklemede'")
    matches = cursor.fetchall()
    
    cursor.close()
    conn.close()
    
    return jsonify({
        'tournaments': tournaments,
        'matches': matches,
        'totalPending': len(tournaments) + len(matches)
    })

# 2. DASHBOARD İSTATİSTİKLERİ
@admin_bp.route('/api/admin/stats', methods=['GET'])
def get_admin_stats():
    if not check_admin_token():
        return jsonify({'message': 'Yetkisiz erişim'}), 403

    conn = get_db_connection()
    cursor = conn.cursor()
    
    stats = {}
    
    cursor.execute("SELECT COUNT(*) FROM users")
    stats['totalUsers'] = cursor.fetchone()[0]
    
    cursor.execute("SELECT SUM(yatirilan_tutar) FROM kuponlar")
    stats['totalBetAmount'] = float(cursor.fetchone()[0] or 0)
    
    cursor.execute("SELECT COUNT(*) FROM maclar WHERE mac_durumu = 'Canli'")
    stats['liveMatches'] = cursor.fetchone()[0]
    
    cursor.close()
    conn.close()
    return jsonify(stats)