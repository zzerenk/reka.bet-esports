from flask import Blueprint, jsonify, request
from database import get_db_connection

teams_bp = Blueprint('teams', __name__)

@teams_bp.route('/api/teams/top', methods=['GET'])
def get_top_teams():
    # URL parametresinden limiti al, varsayılan 5
    limit = request.args.get('limit', default=5, type=int)
    
    conn = get_db_connection()
    cursor = conn.cursor()
    
    # Puan durumuna göre en başarılı takımları getiriyoruz
    query = """
        SELECT 
            t.takim_id as "takimId",
            t.isim as "takimAdi",
            t.logo_url as "logo",
            SUM(pd.puan) as "toplamPuan",
            SUM(pd.galibiyet) as "toplamGalibiyet"
        FROM takimlar t
        JOIN puan_durumu pd ON t.takim_id = pd.takim_id
        GROUP BY t.takim_id, t.isim, t.logo_url
        ORDER BY "toplamPuan" DESC, "toplamGalibiyet" DESC
        LIMIT %s
    """
    
    cursor.execute(query, (limit,))
    teams = cursor.fetchall()
    
    cursor.close()
    conn.close()
    return jsonify(teams)