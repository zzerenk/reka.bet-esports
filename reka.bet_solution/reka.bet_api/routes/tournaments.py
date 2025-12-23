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

# 4. Turnuva Listesi (Advanced Filtering + Pagination)
@tournaments_bp.route('/api/tournaments/list', methods=['GET'])
def list_tournaments():
    from flask import request
    import math
    
    conn = get_db_connection()
    cursor = conn.cursor()
    
    # Query parametreleri
    game_id = request.args.get('game', type=int)
    org_id = request.args.get('organizer', type=int)
    time_filter = request.args.get('time', '')  # ongoing, upcoming, past
    search = request.args.get('search', '').strip()
    sort_by = request.args.get('sort_by', 'event_date')
    sort_order = request.args.get('sort_order', 'desc')
    page = request.args.get('page', 1, type=int)
    limit = request.args.get('limit', 20, type=int)
    
    # WHERE koşulları oluştur
    where_clauses = ["t.aktif_mi = TRUE"]
    params = []
    
    if game_id:
        where_clauses.append("o.oyun_id = %s")
        params.append(game_id)
    
    if org_id:
        where_clauses.append("t.organizator_id = %s")
        params.append(org_id)
    
    if time_filter == 'ongoing':
        where_clauses.append("t.canli_mi = TRUE")
    elif time_filter == 'upcoming':
        where_clauses.append("t.baslangic_tarihi > NOW()")
    elif time_filter == 'past':
        where_clauses.append("t.bitis_tarihi < NOW()")
    
    if search:
        where_clauses.append("(t.isim ILIKE %s OR o.isim ILIKE %s OR org.isim ILIKE %s)")
        search_pattern = f"%{search}%"
        params.extend([search_pattern, search_pattern, search_pattern])
    
    where_sql = " AND ".join(where_clauses)
    
    # Sıralama
    order_column = {
        'event_date': 't.baslangic_tarihi',
        'peak_viewers': 't.peak_izleyici'
    }.get(sort_by, 't.baslangic_tarihi')
    
    order_direction = 'DESC' if sort_order == 'desc' else 'ASC'
    
    # Toplam sayı sorgusu
    count_query = f"""
        SELECT COUNT(*)
        FROM turnuvalar t
        JOIN seriler s ON t.seri_id = s.seri_id
        JOIN ligler l ON s.lig_id = l.lig_id
        JOIN oyunlar o ON l.oyun_id = o.oyun_id
        LEFT JOIN organizatorler org ON t.organizator_id = org.organizator_id
        WHERE {where_sql}
    """
    
    cursor.execute(count_query, params)
    total_count = cursor.fetchone()[0]
    total_pages = math.ceil(total_count / limit)
    
    # Ana sorgu
    offset = (page - 1) * limit
    
    query = f"""
        SELECT 
            t.turnuva_id as "turnuvaId",
            t.isim as "turnuvaAdi",
            o.isim as "oyunAdi",
            o.oyun_id as "oyunId",
            l.logo_url as "logo",
            COALESCE(org.isim, 'Bilinmiyor') as "organizator",
            COALESCE(t.peak_izleyici, 0) as "peakIzleyici",
            TO_CHAR(t.baslangic_tarihi, 'YYYY-MM-DD"T"HH24:MI:SS') as "baslangicTarihi",
            TO_CHAR(t.bitis_tarihi, 'YYYY-MM-DD"T"HH24:MI:SS') as "bitisTarihi",
            CASE 
                WHEN t.canli_mi THEN 'Devam Ediyor'
                WHEN t.baslangic_tarihi > NOW() THEN 'Yaklaşan'
                ELSE 'Bitti'
            END as "durum",
            (SELECT COUNT(*) FROM maclar WHERE turnuva_id = t.turnuva_id) as "toplamMacSayisi"
        FROM turnuvalar t
        JOIN seriler s ON t.seri_id = s.seri_id
        JOIN ligler l ON s.lig_id = l.lig_id
        JOIN oyunlar o ON l.oyun_id = o.oyun_id
        LEFT JOIN organizatorler org ON t.organizator_id = org.organizator_id
        WHERE {where_sql}
        ORDER BY {order_column} {order_direction}
        LIMIT %s OFFSET %s
    """
    
    params.extend([limit, offset])
    cursor.execute(query, params)
    tournaments = cursor.fetchall()
    
    cursor.close()
    conn.close()
    
    return jsonify({
        'tournaments': tournaments,
        'totalCount': total_count,
        'page': page,
        'totalPages': total_pages,
        'limit': limit
    })

# 5. Oyun Listesi (Filtreleme için)
@tournaments_bp.route('/api/games/list', methods=['GET'])
def get_games_list():
    conn = get_db_connection()
    cursor = conn.cursor()
    
    query = """
        SELECT 
            oyun_id as "oyunId",
            isim as "isim",
            logo_url as "logoUrl"
        FROM oyunlar
        ORDER BY isim ASC
    """
    
    cursor.execute(query)
    games = cursor.fetchall()
    cursor.close()
    conn.close()
    
    return jsonify(games)

# 6. Organizatör Listesi (Filtreleme için)
@tournaments_bp.route('/api/organizers/list', methods=['GET'])
def get_organizers_list():
    conn = get_db_connection()
    cursor = conn.cursor()
    
    query = """
        SELECT 
            organizator_id as "organizatorId",
            isim as "isim",
            logo_url as "logoUrl"
        FROM organizatorler
        WHERE aktif_mi = TRUE
        ORDER BY isim ASC
    """
    
    cursor.execute(query)
    orgs = cursor.fetchall()
    cursor.close()
    conn.close()
    
    return jsonify(orgs)
