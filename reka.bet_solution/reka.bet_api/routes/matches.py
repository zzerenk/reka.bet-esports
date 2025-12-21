from flask import Blueprint, jsonify
from database import get_db_connection

matches_bp = Blueprint('matches', __name__)

def get_matches_base_query():
    """Temel maç sorgusu - Kod tekrarını önlemek için"""
    return """
        SELECT 
            m.mac_id as "macId",
            t.isim as "turnuvaAdi",
            m.takim1_id as "takim1Id",
            tk1.isim as "takim1Adi",
            tk1.logo_url as "takim1Logo",
            m.takim2_id as "takim2Id",
            tk2.isim as "takim2Adi",
            tk2.logo_url as "takim2Logo",
            m.skor_takim1 as "skorTakim1",
            m.skor_takim2 as "skorTakim2",
            m.mac_durumu as "durum",
            m.baslangic_tarihi as "macTarihi",
            m.canli_yayin_url as "yayinUrl",
            
            -- Bahis oranları için basit bir mantık (İleride mac_bahisleri tablosundan joinlenebilir)
            1.85 as "oran1",
            1.85 as "oran2",
            
            CASE WHEN m.mac_durumu = 'Canli' THEN true ELSE false END as "isLive"
        FROM maclar m
        JOIN takimlar tk1 ON m.takim1_id = tk1.takim_id
        JOIN takimlar tk2 ON m.takim2_id = tk2.takim_id
        JOIN turnuvalar t ON m.turnuva_id = t.turnuva_id
    """

@matches_bp.route('/api/matches/live', methods=['GET'])
def get_live_matches():
    """Sadece 'Canli' statüsündeki maçları getirir"""
    conn = get_db_connection()
    cursor = conn.cursor()
    
    query = get_matches_base_query() + " WHERE m.mac_durumu = 'Canli' ORDER BY m.baslangic_tarihi DESC"
    
    cursor.execute(query)
    matches = cursor.fetchall()
    
    cursor.close()
    conn.close()
    return jsonify(matches)

@matches_bp.route('/api/matches/upcoming', methods=['GET'])
def get_upcoming_matches():
    """Sadece 'Baslamadi' statüsündeki maçları getirir"""
    conn = get_db_connection()
    cursor = conn.cursor()
    
    # Başlamamış ve gelecekteki maçlar
    query = get_matches_base_query() + " WHERE m.mac_durumu = 'Baslamadi' ORDER BY m.baslangic_tarihi ASC"
    
    cursor.execute(query)
    matches = cursor.fetchall()
    
    cursor.close()
    conn.close()
    return jsonify(matches)

@matches_bp.route('/api/matches/results', methods=['GET'])
def get_match_results():
    """Sadece 'Bitti' statüsündeki maçları getirir"""
    conn = get_db_connection()
    cursor = conn.cursor()
    
    query = get_matches_base_query() + " WHERE m.mac_durumu = 'Bitti' ORDER BY m.baslangic_tarihi DESC LIMIT 10"
    
    cursor.execute(query)
    matches = cursor.fetchall()
    
    cursor.close()
    conn.close()
    return jsonify(matches)