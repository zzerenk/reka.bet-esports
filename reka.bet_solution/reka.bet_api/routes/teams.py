from flask import Blueprint, jsonify, request
from database import get_db_connection
import sys # Hata yazdırmak için

teams_bp = Blueprint('teams', __name__)

@teams_bp.route('/api/teams/top', methods=['GET'])
def get_top_teams():
    try:
        # Limit kontrolü
        limit = request.args.get('limit', 10, type=int)
        
        conn = get_db_connection()
        cursor = conn.cursor()
        
        # Daha basit ve güvenli bir sorgu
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

    except Exception as e:
        # HATAYI TERMİNALE KIRMIZI YAZDIR
        print(f"\n❌ [TEAMS API HATASI]: {str(e)}\n", file=sys.stderr)
        # Frontend'e de hatayı döndür (Opsiyonel)
        return jsonify({"error": str(e)}), 500