import os
import psycopg2
import psycopg2.extras
from dotenv import load_dotenv

# .env dosyasını yükle (Mevcut yapına uygun olarak)
load_dotenv()

def get_db_connection():
    """
    .env dosyasından okunan bilgilerle güvenli PostgreSQL bağlantısı.
    RealDictCursor kullanarak verileri JSON formatına uygun (Dict) döndürür.
    """
    try:
        conn = psycopg2.connect(
            host=os.getenv("DB_HOST", "localhost"),
            database=os.getenv("DB_NAME", "reka_bet"),
            user=os.getenv("DB_USER", "postgres"),
            password=os.getenv("DB_PASSWORD"), # Şifre .env'den gelir!
            port=os.getenv("DB_PORT", "5432"),
            cursor_factory=psycopg2.extras.RealDictCursor
        )
        return conn
    except Exception as e:
        print(f"Veritabanı bağlantı hatası: {e}")
        raise e