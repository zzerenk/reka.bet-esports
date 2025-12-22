from flask import Blueprint, jsonify, request
from database import get_db_connection

teams_bp = Blueprint('teams', __name__)

@teams_bp.route('/api/teams/top', methods=['GET'])
def get_top_teams():
    limit = request.args.get('limit', 10, type=int)
    conn = get_db_connection()
    cursor = conn.cursor()
    
    # Beraberlik kolonu KALDIRILDI
    # Frontend'deki "Averaj" ve "GrupAdi" alanları eklendi
    query = """
        SELECT 
            t.takim_id as "takimId",
            t.isim as "takimAdi",
            t.logo_url as "logo",
            pd.puan,
            pd.galibiyet,
            pd.maglubiyet,
            pd.averaj,
            pd.grup_adi as "grupAdi",
            pd.oynanan_mac as "oynananMac"
        FROM puan_durumu pd
        JOIN takimlar t ON pd.takim_id = t.takim_id
        ORDER BY pd.puan DESC
        LIMIT %s
    """
    
    cursor.execute(query, (limit,))
    teams = cursor.fetchall()
    cursor.close()
    conn.close()
    
    return jsonify(teams)