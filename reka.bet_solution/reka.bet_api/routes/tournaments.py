from flask import Blueprint, jsonify
from database import get_db_connection

tournaments_bp = Blueprint('tournaments', __name__)

@tournaments_bp.route('/api/tournaments/ongoing', methods=['GET'])
def get_ongoing_tournaments():
    conn = get_db_connection()
    cursor = conn.cursor()
    
    # Bizim şemada 'turnuvalar' -> 'seriler' -> 'ligler' -> 'oyunlar' ilişkisi var.
    # Frontend basit bir join bekliyor.
    query = """
        SELECT 
            t.turnuva_id as "turnuvaId",
            t.isim as "turnuvaAdi",
            o.isim as "oyunAdi",
            l.logo_url as "logo",
            'S-Tier' as "tier", -- Veritabanımızda tier yoksa sabit değer
            t.baslangic_tarihi as "baslangicTarihi",
            t.bitis_tarihi as "bitisTarihi",
            CASE WHEN t.canli_mi THEN 'Devam Ediyor' ELSE 'Bitti' END as "durum",
            (SELECT COUNT(*) FROM maclar WHERE turnuva_id = t.turnuva_id) as "toplamMacSayisi"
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