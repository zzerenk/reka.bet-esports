from flask import Blueprint, jsonify, request
from database import get_db_connection

teams_bp = Blueprint('teams', __name__)

@teams_bp.route('/api/teams/top', methods=['GET'])
def get_top_teams():
    limit = request.args.get('limit', 10, type=int)
    conn = get_db_connection()
    cursor = conn.cursor()
    
    # Puan durumu tablosundan sıralama
    # Not: Beraberlik kolonu şemada yok, o yüzden 0 dönüyoruz frontend kırılmasın diye
    query = """
        SELECT 
            t.takim_id as "takimId",
            t.isim as "takimAdi",
            t.logo_url as "logo",
            pd.puan,
            pd.galibiyet,
            pd.maglubiyet,
            0 as beraberlik, 
            pd.oynanan_mac as "oynananMac",
            ROW_NUMBER() OVER (ORDER BY pd.puan DESC) as siralama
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