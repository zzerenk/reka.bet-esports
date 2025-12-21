from flask import jsonify, request
from . import app  
import psycopg2
import os
from dotenv import load_dotenv 

basedir = os.path.abspath(os.path.dirname(__file__))
load_dotenv(os.path.join(basedir, '.env'))

DB_CONFIG = {
    "host": "localhost",
    "database": os.getenv("DATABASE_NAME", "reka.bet_db"), # Bulamazsa varsayılanı kullanır
    "user": os.getenv("POSTGRE_USERNAME", "postgres"),
    "password": os.getenv("POSTGRE_PASSWORD", "password"), # <-- .env'den okur
    "port": os.getenv("POSTGRE_PORT","5432")
}

PANDA_KEY = os.getenv("PANDASCORE_API_KEY")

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
        
        cur.execute('SELECT * FROM takimlar;')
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