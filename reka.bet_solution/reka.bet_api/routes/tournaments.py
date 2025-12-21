from flask import Blueprint, jsonify
from database import get_db_connection

tournaments_bp = Blueprint('tournaments', __name__)

# 1. Devam Eden Turnuvalar
@tournaments_bp.route('/api/tournaments/ongoing', methods=['GET'])
def get_ongoing_tournaments():
    conn = get_db_connection()
    cursor = conn.cursor()
    
    # canli_mi = TRUE olanlar
    query = """
        SELECT 
            t.turnuva_id as "turnuvaId",
            t.isim as "turnuvaAdi",
            o.isim as "oyunAdi",
            l.logo_url as "logo",
            'S-Tier' as "tier",
            t.baslangic_tarihi as "baslangicTarihi",
            t.bitis_tarihi as "bitisTarihi",
            'Devam Ediyor' as "durum"
        FROM turnuvalar t
        JOIN seriler s ON t.seri_id = s.seri_id
        JOIN ligler l ON s.lig_id = l.lig_id
        JOIN oyunlar o ON l.oyun_id = o.oyun_id
        WHERE t.canli_mi = TRUE
        ORDER BY t.baslangic_tarihi DESC
    """
    
    cursor.execute(query)
    data = cursor.fetchall()
    cursor.close()
    conn.close()
    return jsonify(data)

# 2. Yaklaşan Turnuvalar
@tournaments_bp.route('/api/tournaments/upcoming', methods=['GET'])
def get_upcoming_tournaments():
    conn = get_db_connection()
    cursor = conn.cursor()
    
    # Başlangıç tarihi gelecekten büyük olanlar
    query = """
        SELECT 
            t.turnuva_id as "turnuvaId",
            t.isim as "turnuvaAdi",
            o.isim as "oyunAdi",
            l.logo_url as "logo",
            'A-Tier' as "tier",
            t.baslangic_tarihi as "baslangicTarihi",
            t.bitis_tarihi as "bitisTarihi",
            'Yaklaşan' as "durum"
        FROM turnuvalar t
        JOIN seriler s ON t.seri_id = s.seri_id
        JOIN ligler l ON s.lig_id = l.lig_id
        JOIN oyunlar o ON l.oyun_id = o.oyun_id
        WHERE t.baslangic_tarihi > NOW()
        ORDER BY t.baslangic_tarihi ASC
        LIMIT 5
    """
    
    cursor.execute(query)
    data = cursor.fetchall()
    cursor.close()
    conn.close()
    return jsonify(data)

# 3. Biten Turnuvalar (EKSİK OLAN KISIM BUYDU)
@tournaments_bp.route('/api/tournaments/recent', methods=['GET'])
def get_recent_tournaments():
    conn = get_db_connection()
    cursor = conn.cursor()
    
    # Bitiş tarihi geçmişte kalanlar
    query = """
        SELECT 
            t.turnuva_id as "turnuvaId",
            t.isim as "turnuvaAdi",
            o.isim as "oyunAdi",
            l.logo_url as "logo",
            'S-Tier' as "tier",
            t.baslangic_tarihi as "baslangicTarihi",
            t.bitis_tarihi as "bitisTarihi",
            'Bitti' as "durum"
        FROM turnuvalar t
        JOIN seriler s ON t.seri_id = s.seri_id
        JOIN ligler l ON s.lig_id = l.lig_id
        JOIN oyunlar o ON l.oyun_id = o.oyun_id
        WHERE t.bitis_tarihi < NOW()
        ORDER BY t.bitis_tarihi DESC
        LIMIT 5
    """
    
    cursor.execute(query)
    data = cursor.fetchall()
    cursor.close()
    conn.close()
    return jsonify(data)