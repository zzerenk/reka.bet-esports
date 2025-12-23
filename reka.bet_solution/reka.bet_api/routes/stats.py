from flask import Blueprint, jsonify
from database import get_db_connection
from datetime import datetime

stats_bp = Blueprint('stats', __name__)

# ================== TOP ORGANIZATIONS ==================
@stats_bp.route('/api/organizations/top', methods=['GET'])
def get_top_organizations():
    """
    En iyi organizatörleri yıl içinde düzenlenen turnuva sayısına göre sıralar.
    Query params: 
        - year: int (opsiyonel, default: current year)
        - limit: int (opsiyonel, default: 5)
    """
    from flask import request
    
    year = request.args.get('year', str(datetime.now().year), type=int)
    limit = request.args.get('limit', 5, type=int)
    
    conn = get_db_connection()
    cursor = conn.cursor()
    
    try:
        query = """
            SELECT 
                o.organizator_id,
                o.isim as organizator_name,
                o.logo_url,
                COUNT(DISTINCT t.turnuva_id) as tournament_count
            FROM organizatorler o
            LEFT JOIN turnuvalar t ON o.organizator_id = t.organizator_id
            LEFT JOIN seriler s ON t.seri_id = s.seri_id
            WHERE 
                o.aktif_mi = TRUE
                AND (s.yil = %s OR s.yil IS NULL)
                AND (t.aktif_mi = TRUE OR t.aktif_mi IS NULL)
            GROUP BY o.organizator_id, o.isim, o.logo_url
            HAVING COUNT(DISTINCT t.turnuva_id) > 0
            ORDER BY tournament_count DESC
            LIMIT %s
        """
        
        cursor.execute(query, (year, limit))
        rows = cursor.fetchall()
        
        result = []
        for row in rows:
            result.append({
                'organizator_id': row[0],
                'organizator_name': row[1],
                'logo_url': row[2] or '',
                'tournament_count': row[3]
            })
        
        return jsonify(result), 200
        
    except Exception as e:
        return jsonify({'error': str(e)}), 500
    finally:
        cursor.close()
        conn.close()


# ================== TOP GAMES ==================
@stats_bp.route('/api/games/top', methods=['GET'])
def get_top_games():
    """
    En iyi oyunları peak izleyici sayısına göre sıralar.
    Query params:
        - year: int (opsiyonel, default: current year) 
        - limit: int (opsiyonel, default: 5)
    """
    from flask import request
    
    year = request.args.get('year', str(datetime.now().year), type=int)
    limit = request.args.get('limit', 5, type=int)
    
    conn = get_db_connection()
    cursor = conn.cursor()
    
    try:
        # Oyunları turnuvalardaki max peak_izleyici değerine göre sıralıyoruz
        query = """
            SELECT 
                o.oyun_id,
                o.isim as game_name,
                o.logo_url,
                COALESCE(MAX(t.peak_izleyici), 0) as peak_viewers,
                COUNT(DISTINCT t.turnuva_id) as tournament_count
            FROM oyunlar o
            LEFT JOIN ligler l ON o.oyun_id = l.oyun_id
            LEFT JOIN seriler s ON l.lig_id = s.lig_id
            LEFT JOIN turnuvalar t ON s.seri_id = t.seri_id
            WHERE 
                (s.yil = %s OR s.yil IS NULL)
                AND (t.aktif_mi = TRUE OR t.aktif_mi IS NULL)
            GROUP BY o.oyun_id, o.isim, o.logo_url
            ORDER BY peak_viewers DESC, tournament_count DESC
            LIMIT %s
        """
        
        cursor.execute(query, (year, limit))
        rows = cursor.fetchall()
        
        result = []
        for row in rows:
            result.append({
                'game_id': row[0],
                'game_name': row[1],
                'logo_url': row[2] or '',
                'peak_viewers': row[3],
                'tournament_count': row[4]
            })
        
        return jsonify(result), 200
        
    except Exception as e:
        return jsonify({'error': str(e)}), 500
    finally:
        cursor.close()
        conn.close()


# ================== UPCOMING MATCHES ==================
@stats_bp.route('/api/matches/upcoming', methods=['GET'])
def get_upcoming_matches():
    """
    Yaklaşan maçları tarihe göre sıralar.
    Query params:
        - limit: int (opsiyonel, default: 10)
    """
    from flask import request
    
    limit = request.args.get('limit', 10, type=int)
    
    conn = get_db_connection()
    cursor = conn.cursor()
    
    try:
        query = """
            SELECT 
                m.mac_id,
                m.planlanan_tarih,
                m.format,
                m.canli_yayin_url,
                t1.takim_id as takim1_id,
                t1.isim as takim1_adi,
                t1.logo_url as takim1_logo,
                t2.takim_id as takim2_id,
                t2.isim as takim2_adi,
                t2.logo_url as takim2_logo,
                tr.isim as turnuva_adi,
                l.isim as lig_adi
            FROM maclar m
            JOIN takimlar t1 ON m.takim1_id = t1.takim_id
            JOIN takimlar t2 ON m.takim2_id = t2.takim_id
            LEFT JOIN turnuvalar tr ON m.turnuva_id = tr.turnuva_id
            LEFT JOIN seriler s ON tr.seri_id = s.seri_id
            LEFT JOIN ligler l ON s.lig_id = l.lig_id
            WHERE 
                m.mac_durumu = 'Baslamadi'
                AND m.planlanan_tarih > NOW()
                AND m.aktif_mi = TRUE
            ORDER BY m.planlanan_tarih ASC
            LIMIT %s
        """
        
        cursor.execute(query, (limit,))
        rows = cursor.fetchall()
        
        result = []
        for row in rows:
            result.append({
                'mac_id': row[0],
                'planlanan_tarih': row[1].isoformat() if row[1] else None,
                'format': row[2],
                'canli_yayin_url': row[3],
                'takim1_id': row[4],
                'takim1_adi': row[5],
                'takim1_logo': row[6] or '',
                'takim2_id': row[7],
                'takim2_adi': row[8],
                'takim2_logo': row[9] or '',
                'turnuva_adi': row[10] or '',
                'lig_adi': row[11] or ''
            })
        
        return jsonify(result), 200
        
    except Exception as e:
        return jsonify({'error': str(e)}), 500
    finally:
        cursor.close()
        conn.close()