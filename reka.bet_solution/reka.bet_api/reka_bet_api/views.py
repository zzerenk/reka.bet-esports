from flask import jsonify, request
from . import app  # <-- Doğru import yapısı bu
import psycopg2

# --- VERİTABANI AYARLARI ---
# Şifreyi senin belirlediğin 'yeni_sifren_123' olarak girdim.
DB_CONFIG = {
    "host": "localhost",
    "database": "reka.bet_db",
    "user": "postgres",
    "password": "password" 
}

def get_db_connection():
    try:
        conn = psycopg2.connect(**DB_CONFIG)
        return conn
    except Exception as e:
        print(f"DB Bağlantı Hatası: {e}")
        return None

@app.route('/')
def home():
    return "Reka.Bet API Çalışıyor! 🚀"

# Veritabanı Test Rotası
@app.route('/api/test-db')
def test_db():
    conn = get_db_connection()
    if conn is None:
        return jsonify({"status": "error", "message": "Veritabanına bağlanılamadı! Şifre veya sunucu hatası."}), 500
    
    try:
        cur = conn.cursor()
        # Veritabanı sürümünü ve Takımlar tablosunu çekelim
        cur.execute('SELECT version();')
        db_version = cur.fetchone()
        
        cur.execute('SELECT * FROM TEAMS;')
        teams = cur.fetchall()
        
        cur.close()
        conn.close()
        
        return jsonify({
            "status": "success",
            "message": "PostgreSQL Bağlantısı Başarılı! 🎉",
            "db_version": db_version[0],
            "teams": teams
        })
    except Exception as e:
        return jsonify({"status": "error", "message": str(e)}), 500