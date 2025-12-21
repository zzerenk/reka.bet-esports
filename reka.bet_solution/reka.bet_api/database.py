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
            database=os.getenv("DATABASE_NAME", "reka.bet_db"),
            user=os.getenv("POSTGRE_USERNAME", "postgres"),
            password=os.getenv("POSTGRE_PASSWORD"), # Şifre .env'den gelir!
            port=os.getenv("POSTGRE_PORT", "5432"),
            cursor_factory=psycopg2.extras.RealDictCursor
        )
        return conn
    except Exception as e:
        print(f"Veritabanı bağlantı hatası: {e}")
        raise e