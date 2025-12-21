from flask import Blueprint, jsonify
from database import get_db_connection

matches_bp = Blueprint('matches', __name__)

@matches_bp.route('/api/matches/live', methods=['GET'])
def get_live_matches():
    """Canlı maçları frontend formatında getir"""
    conn = get_db_connection()
    cursor = conn.cursor()
    
    # Frontendcinin istediği "macId", "takim1Adi" gibi formatları koruyoruz
    query = """
        SELECT 
            m.mac_id as "macId",
            t.isim as "turnuvaAdi",  -- Bizim tabloda turnuva adı 'isim' kolonunda
            m.takim1_id as "takim1Id",
            tk1.isim as "takim1Adi", -- Bizim tabloda takım adı 'isim' kolonunda
            tk1.logo_url as "takim1Logo", -- Bizde 'logo_url' var
            m.takim2_id as "takim2Id",
            tk2.isim as "takim2Adi",
            tk2.logo_url as "takim2Logo",
            m.skor_takim1 as "skorTakim1",
            m.skor_takim2 as "skorTakim2",
            m.mac_durumu as "durum", -- Bizde 'mac_durumu' var
            m.baslangic_tarihi as "macTarihi",
            
            -- Oranlar tablosundan çekilmesi gerekirse LEFT JOIN gerekir ama 
            -- şimdilik maç tablosundan manuel veya sabit dönüyoruz (Frontendci isteğine göre):
            1.85 as "oran1",
            3.40 as "oranX",
            1.85 as "oran2",
            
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