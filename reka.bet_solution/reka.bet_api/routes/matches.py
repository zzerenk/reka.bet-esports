from flask import Blueprint, jsonify
from database import get_db_connection

matches_bp = Blueprint('matches', __name__)

# =======================================================
# 1. CANLI MAÇLAR (Live)
# =======================================================
@matches_bp.route('/api/matches/live', methods=['GET'])
def get_live_matches():
    conn = get_db_connection()
    cursor = conn.cursor()
    
    query = """
        SELECT 
            m.mac_id as "macId",
            t.isim as "turnuvaAdi",
            tk1.isim as "takim1Adi",
            tk1.logo_url as "takim1Logo",
            tk2.isim as "takim2Adi",
            tk2.logo_url as "takim2Logo",
            m.skor_takim1 as "skorTakim1",
            m.skor_takim2 as "skorTakim2",
            m.mac_durumu as "durum",
            
            -- Tarih Formatı Fix
            TO_CHAR(COALESCE(m.baslangic_tarihi, NOW()), 'YYYY-MM-DD"T"HH24:MI:SS') as "macTarihi",
            
            m.canli_yayin_url as "yayinUrl",
            
            -- Decimal Fix (Oranlar)
            1.85::float as "oran1",
            1.85::float as "oran2",
            
            CASE WHEN m.mac_durumu = 'Canli' THEN true ELSE false END as "isLive"
        FROM maclar m
        JOIN takimlar tk1 ON m.takim1_id = tk1.takim_id
        JOIN takimlar tk2 ON m.takim2_id = tk2.takim_id
        JOIN turnuvalar t ON m.turnuva_id = t.turnuva_id
        WHERE m.mac_durumu = 'Canli'
        ORDER BY m.baslangic_tarihi DESC
    """
    
    cursor.execute(query)
    matches = cursor.fetchall()
    cursor.close()
    conn.close()
    return jsonify(matches)

# =======================================================
# 2. YAKLAŞAN MAÇLAR (Upcoming / Bahis Bülteni)
# =======================================================
@matches_bp.route('/api/matches/upcoming', methods=['GET'])
def get_upcoming_matches():
    conn = get_db_connection()
    cursor = conn.cursor()
    
    query = """
        SELECT 
            m.mac_id as "macId",
            t.isim as "turnuvaAdi",
            tk1.isim as "takim1Adi",
            tk1.logo_url as "takim1Logo",
            tk2.isim as "takim2Adi",
            tk2.logo_url as "takim2Logo",
            m.mac_durumu as "durum",
            
            -- Tarih Formatı Fix
            TO_CHAR(m.planlanan_tarih, 'YYYY-MM-DD"T"HH24:MI:SS') as "macTarihi",
            
            -- Decimal Fix (Oranlar - Gerçek veriden çekebiliriz veya sabit verebiliriz)
            -- Şimdilik örnek oranlar dönüyoruz
            1.45::float as "oran1",
            2.10::float as "oran2",
            
            false as "isLive"
        FROM maclar m
        JOIN takimlar tk1 ON m.takim1_id = tk1.takim_id
        JOIN takimlar tk2 ON m.takim2_id = tk2.takim_id
        JOIN turnuvalar t ON m.turnuva_id = t.turnuva_id
        WHERE m.mac_durumu = 'Baslamadi' AND m.onay_durumu = 'Onaylandi'
        ORDER BY m.planlanan_tarih ASC
        LIMIT 10
    """
    
    cursor.execute(query)
    matches = cursor.fetchall()
    cursor.close()
    conn.close()
    return jsonify(matches)

# =======================================================
# 3. SON SONUÇLAR (Recent / Biten Maçlar)
# =======================================================
@matches_bp.route('/api/matches/recent', methods=['GET'])
def get_recent_matches():
    conn = get_db_connection()
    cursor = conn.cursor()
    
    query = """
        SELECT 
            m.mac_id as "macId",
            t.isim as "turnuvaAdi",
            tk1.isim as "takim1Adi",
            tk1.logo_url as "takim1Logo",
            tk2.isim as "takim2Adi",
            tk2.logo_url as "takim2Logo",
            m.skor_takim1 as "skorTakim1",
            m.skor_takim2 as "skorTakim2",
            m.mac_durumu as "durum",
            
            -- Tarih Formatı Fix
            TO_CHAR(m.bitis_tarihi, 'YYYY-MM-DD"T"HH24:MI:SS') as "macTarihi",
            
            -- Biten maçta oran göstermeye gerek yok ama model bekliyorsa:
            0::float as "oran1",
            0::float as "oran2",
            
            false as "isLive"
        FROM maclar m
        JOIN takimlar tk1 ON m.takim1_id = tk1.takim_id
        JOIN takimlar tk2 ON m.takim2_id = tk2.takim_id
        JOIN turnuvalar t ON m.turnuva_id = t.turnuva_id
        WHERE m.mac_durumu = 'Bitti'
        ORDER BY m.bitis_tarihi DESC
        LIMIT 5
    """
    
    cursor.execute(query)
    matches = cursor.fetchall()
    cursor.close()
    conn.close()
    return jsonify(matches)