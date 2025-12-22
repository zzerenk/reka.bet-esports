from flask import Blueprint, jsonify
from database import get_db_connection

matches_bp = Blueprint('matches', __name__)

# 1. CANLI MAÇLAR
@matches_bp.route('/api/matches/live', methods=['GET'])
def get_live_matches():
    conn = get_db_connection()
    cursor = conn.cursor()
    query = """
        SELECT m.mac_id as "macId", t.isim as "turnuvaAdi",
            tk1.isim as "takim1Adi", tk1.logo_url as "takim1Logo",
            tk2.isim as "takim2Adi", tk2.logo_url as "takim2Logo",
            m.skor_takim1 as "skorTakim1", m.skor_takim2 as "skorTakim2", m.mac_durumu as "durum",
            TO_CHAR(COALESCE(m.baslangic_tarihi, NOW()), 'YYYY-MM-DD"T"HH24:MI:SS') as "macTarihi",
            m.canli_yayin_url as "yayinUrl", 1.85::float as "oran1", 1.85::float as "oran2",
            true as "isLive"
        FROM maclar m
        JOIN takimlar tk1 ON m.takim1_id = tk1.takim_id
        JOIN takimlar tk2 ON m.takim2_id = tk2.takim_id
        JOIN turnuvalar t ON m.turnuva_id = t.turnuva_id
        WHERE m.mac_durumu = 'Canli' ORDER BY m.baslangic_tarihi DESC
    """
    cursor.execute(query)
    matches = cursor.fetchall()
    cursor.close(); conn.close()
    return jsonify(matches)

# 2. YAKLAŞAN MAÇLAR (Limit 10)
@matches_bp.route('/api/matches/upcoming', methods=['GET'])
def get_upcoming_matches():
    conn = get_db_connection()
    cursor = conn.cursor()
    query = """
        SELECT m.mac_id as "macId", t.isim as "turnuvaAdi",
            tk1.isim as "takim1Adi", tk1.logo_url as "takim1Logo",
            tk2.isim as "takim2Adi", tk2.logo_url as "takim2Logo",
            m.mac_durumu as "durum",
            TO_CHAR(m.planlanan_tarih, 'YYYY-MM-DD"T"HH24:MI:SS') as "macTarihi",
            1.45::float as "oran1", 2.10::float as "oran2", false as "isLive"
        FROM maclar m
        JOIN takimlar tk1 ON m.takim1_id = tk1.takim_id
        JOIN takimlar tk2 ON m.takim2_id = tk2.takim_id
        JOIN turnuvalar t ON m.turnuva_id = t.turnuva_id
        WHERE m.mac_durumu = 'Baslamadi' AND m.onay_durumu = 'Onaylandi'
        ORDER BY m.planlanan_tarih ASC LIMIT 10
    """
    cursor.execute(query)
    matches = cursor.fetchall()
    cursor.close(); conn.close()
    return jsonify(matches)

# 3. SON SONUÇLAR (Limit 10 - Frontend İsteği)
@matches_bp.route('/api/matches/recent', methods=['GET'])
def get_recent_matches():
    conn = get_db_connection()
    cursor = conn.cursor()
    query = """
        SELECT m.mac_id as "macId", t.isim as "turnuvaAdi",
            tk1.isim as "takim1Adi", tk1.logo_url as "takim1Logo",
            tk2.isim as "takim2Adi", tk2.logo_url as "takim2Logo",
            m.skor_takim1 as "skorTakim1", m.skor_takim2 as "skorTakim2", m.mac_durumu as "durum",
            TO_CHAR(m.bitis_tarihi, 'YYYY-MM-DD"T"HH24:MI:SS') as "macTarihi",
            m.kazanan_takim_id as "kazananId",
            false as "isLive"
        FROM maclar m
        JOIN takimlar tk1 ON m.takim1_id = tk1.takim_id
        JOIN takimlar tk2 ON m.takim2_id = tk2.takim_id
        JOIN turnuvalar t ON m.turnuva_id = t.turnuva_id
        WHERE m.mac_durumu = 'Bitti'
        ORDER BY m.bitis_tarihi DESC LIMIT 10
    """
    cursor.execute(query)
    matches = cursor.fetchall()
    cursor.close(); conn.close()
    return jsonify(matches)

# 4. MAÇ DETAY (Tekil - Route Map İsteği)
@matches_bp.route('/api/matches/<int:match_id>', methods=['GET'])
def get_match_by_id(match_id):
    conn = get_db_connection()
    cursor = conn.cursor()
    query = """
        SELECT m.mac_id as "macId", t.isim as "turnuvaAdi",
            tk1.isim as "takim1Adi", tk1.logo_url as "takim1Logo",
            tk2.isim as "takim2Adi", tk2.logo_url as "takim2Logo",
            m.skor_takim1 as "skorTakim1", m.skor_takim2 as "skorTakim2", m.mac_durumu as "durum",
            TO_CHAR(COALESCE(m.baslangic_tarihi, m.planlanan_tarih), 'YYYY-MM-DD"T"HH24:MI:SS') as "macTarihi"
        FROM maclar m
        JOIN takimlar tk1 ON m.takim1_id = tk1.takim_id
        JOIN takimlar tk2 ON m.takim2_id = tk2.takim_id
        JOIN turnuvalar t ON m.turnuva_id = t.turnuva_id
        WHERE m.mac_id = %s
    """
    cursor.execute(query, (match_id,))
    match = cursor.fetchone()
    cursor.close(); conn.close()
    if match: return jsonify(match)
    return jsonify({"message": "Maç bulunamadı"}), 404


# 4. MAÇLARI FİLTRELE (Tüm Maçlar Sayfası İçin)
@matches_bp.route('/api/matches', methods=['GET'])
def get_all_matches():
    # Query parametreleri: ?status=Canli&gameId=1
    status = request.args.get('status') # Canli, Baslamadi, Bitti
    game_id = request.args.get('gameId')
    
    conn = get_db_connection()
    cursor = conn.cursor()
    
    query = """
        SELECT m.mac_id as "macId", t.isim as "turnuvaAdi",
            tk1.isim as "takim1Adi", tk1.logo_url as "takim1Logo",
            tk2.isim as "takim2Adi", tk2.logo_url as "takim2Logo",
            m.skor_takim1 as "skorTakim1", m.skor_takim2 as "skorTakim2", m.mac_durumu as "durum",
            TO_CHAR(COALESCE(m.baslangic_tarihi, m.planlanan_tarih), 'YYYY-MM-DD"T"HH24:MI:SS') as "macTarihi",
            o.isim as "oyunAdi"
        FROM maclar m
        JOIN turnuvalar t ON m.turnuva_id = t.turnuva_id
        JOIN seriler s ON t.seri_id = s.seri_id
        JOIN ligler l ON s.lig_id = l.lig_id
        JOIN oyunlar o ON l.oyun_id = o.oyun_id
        WHERE m.onay_durumu = 'Onaylandi'
    """
    
    params = []
    if status:
        query += " AND m.mac_durumu = %s"
        params.append(status)
    if game_id:
        query += " AND o.oyun_id = %s"
        params.append(game_id)
        
    query += " ORDER BY m.planlanan_tarih DESC LIMIT 50"
    
    cursor.execute(query, tuple(params))
    matches = cursor.fetchall()
    cursor.close(); conn.close()
    return jsonify(matches)