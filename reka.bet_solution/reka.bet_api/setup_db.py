import psycopg2
import os
from dotenv import load_dotenv 

basedir = os.path.abspath(os.path.dirname(__file__))
load_dotenv(os.path.join(basedir, '.env'))

# Veritabanı Ayarları (views.py ile aynı olmalı)
DB_CONFIG = {
    "host": "localhost",
    "database": os.getenv("DATABASE_NAME", "reka.bet_db"), # Bulamazsa varsayılanı kullanır
    "user": os.getenv("POSTGRE_USERNAME", "postgres"),
    "password": os.getenv("POSTGRE_PASSWORD", "password"), 
    "port": os.getenv("POSTGRE_PORT","5432")
}

def run_sql_file(filename, connection):
    """Verilen SQL dosyasını okur ve çalıştırır."""
    try:
        # Dosya yolunu bul (Bir üst klasördeki database klasörüne gider)
        # Script reka_bet_api içinde olduğu için, 2 üst dizine çıkıp database'i buluyoruz
        base_dir = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
        # Eğer reka.bet_solution içindeyse bir kez daha dirname gerekebilir,
        # dosya yapına göre şurası 'database' klasörünü bulmalı:
        
        # Garanti yöntem: Proje kök dizinine gidip database klasörünü arayalım
        # Senin yapın: reka.bet-esports -> database
        # Scriptin yeri: reka.bet-esports -> reka.bet_solution -> reka.bet_api -> setup_db.py
        
        file_path = os.path.join(base_dir, '..', 'database', filename)
        
        # Yolun tam olarak doğru olup olmadığını kontrol et (Debug için)
        print(f"Dosya aranıyor: {os.path.abspath(file_path)}")

        if not os.path.exists(file_path):
             # Alternatif yol denemesi (Bazen VS çalışma dizini farklı olabilir)
             file_path = os.path.join('..', '..', 'database', filename)

        with open(file_path, 'r', encoding='utf-8-sig') as f:
            sql_content = f.read()
            
        with connection.cursor() as cur:
            cur.execute(sql_content)
            print(f"✅ {filename} başarıyla çalıştırıldı.")
            
    except Exception as e:
        print(f"❌ {filename} hatası: {e}")
        raise e

def main():
    print("Veritabanı Kurulumu Başlatılıyor...")
    conn = None
    try:
        conn = psycopg2.connect(**DB_CONFIG)
        conn.autocommit = False # Transaction başlat
        
        # 1. Tabloları oluştur
        run_sql_file('schema.sql', conn)
        
        # 2. Verileri doldur
        run_sql_file('seed.sql', conn)
        
        conn.commit() # Her şey yolundaysa kaydet
        print("🎉 Veritabanı başarıyla güncellendi ve veriler yüklendi!")
        
    except Exception as e:
        if conn:
            conn.rollback() # Hata varsa geri al
        print(f"\nBÜYÜK HATA: İşlem iptal edildi.\nDetay: {e}")
    finally:
        if conn:
            conn.close()

if __name__ == "__main__":
    main()