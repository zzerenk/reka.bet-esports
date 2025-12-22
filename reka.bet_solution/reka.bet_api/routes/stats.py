from flask import Blueprint, jsonify
from database import get_db_connection

stats_bp = Blueprint('stats', __name__)

# 1. EN İYİ OYUNCULAR (KDA'ya Göre)
@stats_bp.route('/api/stats/top-players', methods=['GET'])
def get_top_players():
    conn = get_db_connection()
    cursor = conn.cursor()
    query = """
        SELECT 
            o.oyuncu_id as "oyuncuId",
            o.kullanici_adi as "kullaniciAdi",
            o.rol as "rol",
            t.isim as "takimAdi",
            t.logo_url as "takimLogo",
            oi.ortalama_kda as "kda",
            oi.toplam_kill as "totalKills",
            oi.oynanan_mac as "macSayisi"
        FROM oyuncu_istatistikleri oi
        JOIN oyuncular o ON oi.oyuncu_id = o.oyuncu_id
        JOIN takimlar t ON oi.takim_id = t.takim_id
        ORDER BY oi.ortalama_kda DESC
        LIMIT 10
    """
    cursor.execute(query)
    data = cursor.fetchall()
    cursor.close(); conn.close()
    return jsonify(data)

# 2. TAKIM SIRALAMASI (Global)
@stats_bp.route('/api/stats/team-rankings', methods=['GET'])
def get_team_rankings():
    conn = get_db_connection()
    cursor = conn.cursor()
    query = """
        SELECT 
            t.takim_id as "takimId",
            t.isim as "takimAdi",
            t.logo_url as "logo",
            SUM(pd.puan) as "toplamPuan",
            SUM(pd.galibiyet) as "galibiyet",
            SUM(pd.maglubiyet) as "maglubiyet"
        FROM puan_durumu pd
        JOIN takimlar t ON pd.takim_id = t.takim_id
        GROUP BY t.takim_id, t.isim, t.logo_url
        ORDER BY "toplamPuan" DESC
        LIMIT 10
    """
    cursor.execute(query)
    data = cursor.fetchall()
    cursor.close(); conn.close()
    return jsonify(data)