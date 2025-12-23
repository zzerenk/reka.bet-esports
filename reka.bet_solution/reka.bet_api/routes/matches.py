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

# 5. ADVANCED MATCHES LIST (for Matches Page with Filtering & Pagination)
@matches_bp.route('/api/matches/list', methods=['GET'])
def list_matches():
    from flask import request
    import math
    from datetime import datetime, timedelta
    
    conn = get_db_connection()
    cursor = conn.cursor()
    
    # Query parametreleri
    game_id = request.args.get('game', type=int)
    team_country = request.args.get('team_country', '').strip()
    team_id = request.args.get('team', type=int)
    rival_team_id = request.args.get('rival_team', type=int)
    time_filter = request.args.get('time', 'past')  # past, live, upcoming
    time_range = request.args.get('time_range', 'last_month')  # last_week, last_month, last_year
    sort_by = request.args.get('sort_by', 'date')
    sort_order = request.args.get('sort_order', 'desc')
    page = request.args.get('page', 1, type=int)
    limit = request.args.get('limit', 20, type=int)
    
    # WHERE koşulları
    where_clauses = ["m.onay_durumu = 'Onaylandi'", "m.aktif_mi = TRUE"]
    params = []
    
    # Game filter
    if game_id:
        where_clauses.append("o.oyun_id = %s")
        params.append(game_id)
    
    # Team country filter (takım 1 VEYA takım 2'nin ülkesi)
    if team_country:
        where_clauses.append("(tk1.ulke = %s OR tk2.ulke = %s)")
        params.extend([team_country, team_country])
    
    # Team filter (specific team - home or away)
    if team_id:
        where_clauses.append("(m.takim1_id = %s OR m.takim2_id = %s)")
        params.extend([team_id, team_id])
    
    # Rival team filter
    if rival_team_id:
        where_clauses.append("(m.takim1_id = %s OR m.takim2_id = %s)")
        params.extend([rival_team_id, rival_team_id])
    
    # Match time filter
    if time_filter == 'live':
        where_clauses.append("m.mac_durumu = 'Canli'")
    elif time_filter == 'upcoming':
        where_clauses.append("m.mac_durumu = 'Baslamadi'")
        where_clauses.append("m.planlanan_tarih > NOW()")
    elif time_filter == 'past':
        where_clauses.append("m.mac_durumu = 'Bitti'")
        
        # Time range for past matches
        if time_range == 'last_week':
            where_clauses.append("m.bitis_tarihi >= NOW() - INTERVAL '7 days'")
        elif time_range == 'last_month':
            where_clauses.append("m.bitis_tarihi >= NOW() - INTERVAL '30 days'")
        elif time_range == 'last_year':
            where_clauses.append("m.bitis_tarihi >= NOW() - INTERVAL '365 days'")
    
    where_sql = " AND ".join(where_clauses)
    
    # Sıralama
    order_column = {
        'date': 'm.planlanan_tarih',
        'viewers': 'COALESCE(m.anlik_izleyici_sayisi, 0)'
    }.get(sort_by, 'm.planlanan_tarih')
    
    order_direction = 'DESC' if sort_order == 'desc' else 'ASC'
    
    # Toplam sayı sorgusu
    count_query = f"""
        SELECT COUNT(*)
        FROM maclar m
        JOIN turnuvalar t ON m.turnuva_id = t.turnuva_id
        JOIN seriler s ON t.seri_id = s.seri_id
        JOIN ligler l ON s.lig_id = l.lig_id
        JOIN oyunlar o ON l.oyun_id = o.oyun_id
        JOIN takimlar tk1 ON m.takim1_id = tk1.takim_id
        JOIN takimlar tk2 ON m.takim2_id = tk2.takim_id
        WHERE {where_sql}
    """
    
    cursor.execute(count_query, params)
    total_count = cursor.fetchone()[0]
    total_pages = math.ceil(total_count / limit)
    
    # Ana sorgu
    offset = (page - 1) * limit
    
    query = f"""
        SELECT 
            m.mac_id as "macId",
            t.isim as "turnuvaAdi",
            o.isim as "oyunAdi",
            o.logo_url as "oyunLogo",
            json_build_object(
                'id', tk1.takim_id,
                'adi', tk1.isim,
                'logo', tk1.logo_url,
                'ulke', tk1.ulke
            ) as "takim1",
            json_build_object(
                'id', tk2.takim_id,
                'adi', tk2.isim,
                'logo', tk2.logo_url,
                'ulke', tk2.ulke
            ) as "takim2",
            m.mac_durumu as "durum",
            TO_CHAR(COALESCE(m.baslangic_tarihi, m.planlanan_tarih), 'YYYY-MM-DD"T"HH24:MI:SS') as "macTarihi",
            m.skor_takim1 as "skorTakim1",
            m.skor_takim2 as "skorTakim2",
            COALESCE(m.anlik_izleyici_sayisi, 0) as "anlikIzleyici",
            json_build_object(
                'takim1', COALESCE((SELECT oran FROM mac_bahisleri WHERE mac_id = m.mac_id AND secenek = 'MS 1' LIMIT 1), 1.85),
                'takim2', COALESCE((SELECT oran FROM mac_bahisleri WHERE mac_id = m.mac_id AND secenek = 'MS 2' LIMIT 1), 2.10)
            ) as "oranlar"
        FROM maclar m
        JOIN turnuvalar t ON m.turnuva_id = t.turnuva_id
        JOIN seriler s ON t.seri_id = s.seri_id
        JOIN ligler l ON s.lig_id = l.lig_id
        JOIN oyunlar o ON l.oyun_id = o.oyun_id
        JOIN takimlar tk1 ON m.takim1_id = tk1.takim_id
        JOIN takimlar tk2 ON m.takim2_id = tk2.takim_id
        WHERE {where_sql}
        ORDER BY {order_column} {order_direction}
        LIMIT %s OFFSET %s
    """
    
    params.extend([limit, offset])
    cursor.execute(query, params)
    matches = cursor.fetchall()
    
    cursor.close()
    conn.close()
    
    return jsonify({
        'matches': matches,
        'totalCount': total_count,
        'page': page,
        'totalPages': total_pages,
        'limit': limit
    })

# 6. TOP MATCHES (by Viewer Count)
@matches_bp.route('/api/matches/top', methods=['GET'])
def get_top_matches():
    from flask import request
    limit = request.args.get('limit', 5, type=int)
    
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
            m.skor_takim1 as "skorTakim1",
            m.skor_takim2 as "skorTakim2",
            COALESCE(m.anlik_izleyici_sayisi, 0) as "izleyiciSayisi",
            TO_CHAR(COALESCE(m.baslangic_tarihi, m.planlanan_tarih), 'YYYY-MM-DD"T"HH24:MI:SS') as "macTarihi"
        FROM maclar m
        JOIN takimlar tk1 ON m.takim1_id = tk1.takim_id
        JOIN takimlar tk2 ON m.takim2_id = tk2.takim_id
        JOIN turnuvalar t ON m.turnuva_id = t.turnuva_id
        WHERE m.onay_durumu = 'Onaylandi' AND m.aktif_mi = TRUE
        ORDER BY COALESCE(m.anlik_izleyici_sayisi, 0) DESC
        LIMIT %s
    """
    
    cursor.execute(query, (limit,))
    top_matches = cursor.fetchall()
    cursor.close()
    conn.close()
    
    return jsonify(top_matches)

# 7. TEAMS LIST (for Filter Dropdowns)
@matches_bp.route('/api/teams/list', methods=['GET'])
def get_teams_list():
    conn = get_db_connection()
    cursor = conn.cursor()
    
    query = """
        SELECT 
            takim_id as "takimId",
            isim as "isim",
            logo_url as "logoUrl",
            ulke as "ulke"
        FROM takimlar
        WHERE aktif_mi = TRUE
        ORDER BY isim ASC
    """
    
    cursor.execute(query)
    teams = cursor.fetchall()
    cursor.close()
    conn.close()
    
    return jsonify(teams)
