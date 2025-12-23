from flask import Blueprint, jsonify
from database import get_db_connection

tournaments_bp = Blueprint('tournaments', __name__)

# Tarih formatı: YYYY-MM-DD"T"HH24:MI:SS (C# System.Text.Json ile uyumlu olması için T şart)

# 1. Devam Eden Turnuvalar
@tournaments_bp.route('/api/tournaments/ongoing', methods=['GET'])
def get_ongoing_tournaments():
    from flask import request
    conn = get_db_connection()
    cursor = conn.cursor()
    
    # sort_by parametresi: 'viewers' ise izleyiciye göre sırala
    sort_by = request.args.get('sort_by', 'date')
    
    query = """
        SELECT 
            t.turnuva_id as "turnuvaId",
            t.isim as "turnuvaAdi",
            o.isim as "oyunAdi",
            l.logo_url as "logo",
            'S-Tier' as "tier",
            -- ISO FORMAT DÜZELTMESİ
            TO_CHAR(t.baslangic_tarihi, 'YYYY-MM-DD"T"HH24:MI:SS') as "baslangicTarihi",
            TO_CHAR(t.bitis_tarihi, 'YYYY-MM-DD"T"HH24:MI:SS') as "bitisTarihi",
            
            CASE WHEN t.canli_mi THEN 'Devam Ediyor' ELSE 'Bitti' END as "durum",
            (SELECT COUNT(*) FROM maclar WHERE turnuva_id = t.turnuva_id) as "toplamMacSayisi",
            COALESCE(t.peak_izleyici, 0) as "peakIzleyici"
        FROM turnuvalar t
        JOIN seriler s ON t.seri_id = s.seri_id
        JOIN ligler l ON s.lig_id = l.lig_id
        JOIN oyunlar o ON l.oyun_id = o.oyun_id
        WHERE t.canli_mi = TRUE
        ORDER BY """ + ("t.peak_izleyici DESC" if sort_by == 'viewers' else "t.baslangic_tarihi DESC") + """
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
    
    query = """
        SELECT 
            t.turnuva_id as "turnuvaId",
            t.isim as "turnuvaAdi",
            o.isim as "oyunAdi",
            l.logo_url as "logo",
            'A-Tier' as "tier",
            -- ISO FORMAT DÜZELTMESİ
            TO_CHAR(t.baslangic_tarihi, 'YYYY-MM-DD"T"HH24:MI:SS') as "baslangicTarihi",
            TO_CHAR(t.bitis_tarihi, 'YYYY-MM-DD"T"HH24:MI:SS') as "bitisTarihi",
            
            'Yaklaşan' as "durum",
            0 as "toplamMacSayisi"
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

# 3. Biten Turnuvalar
@tournaments_bp.route('/api/tournaments/recent', methods=['GET'])
def get_recent_tournaments():
    conn = get_db_connection()
    cursor = conn.cursor()
    
    query = """
        SELECT 
            t.turnuva_id as "turnuvaId",
            t.isim as "turnuvaAdi",
            o.isim as "oyunAdi",
            l.logo_url as "logo",
            'S-Tier' as "tier",
            -- ISO FORMAT DÜZELTMESİ
            TO_CHAR(t.baslangic_tarihi, 'YYYY-MM-DD"T"HH24:MI:SS') as "baslangicTarihi",
            TO_CHAR(t.bitis_tarihi, 'YYYY-MM-DD"T"HH24:MI:SS') as "bitisTarihi",
            
            'Bitti' as "durum",
            (SELECT COUNT(*) FROM maclar WHERE turnuva_id = t.turnuva_id) as "toplamMacSayisi"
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