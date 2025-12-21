import requests
import os
import json
import time
from dotenv import load_dotenv

#PANDASCOREDAN VERİ ÇEKMEK İÇİN BASİT BİR SCRIPT#

# --- AYARLAR ---
basedir = os.path.abspath(os.path.dirname(__file__))
load_dotenv(os.path.join(basedir, '.env'))

API_KEY = os.getenv("PANDASCORE_API_KEY")
BASE_URL = "https://api.pandascore.co"

# 🛑 BURAYI DOLDUR: Çekmek istediğin tüm verileri buraya listele
# Dokümantasyondaki curl isteğinde gördüğün URL'nin son kısmını yaz.
# Örn: 'https://api.pandascore.co/lol/leagues' -> '/lol/leagues'
TARGET_ENDPOINTS = {
    "lol_leagues": "/lol/leagues",
    "lol_tournaments": "/lol/tournaments",
    "lol_matches_upcoming": "/lol/matches/upcoming",
    "lol_matches_past": "/lol/matches/past",
    "csgo_leagues": "/csgo/leagues",
    "valorant_leagues": "/valorant/leagues",
    # Buraya 40 tane de eklesen script hepsini çeker
}

# Verilerin kaydedileceği klasör
DATA_DIR = os.path.join(basedir, 'raw_data')

def fetch_and_save():
    if not API_KEY:
        print("❌ API Key bulunamadı (.env kontrol et).")
        return

    # Klasör yoksa oluştur
    if not os.path.exists(DATA_DIR):
        os.makedirs(DATA_DIR)

    print(f"🚜 Veri Hasadı Başlıyor... ({len(TARGET_ENDPOINTS)} hedef var)\n")

    headers = {
        "Authorization": f"Bearer {API_KEY}",
        "Accept": "application/json"
    }

    for name, endpoint in TARGET_ENDPOINTS.items():
        full_url = BASE_URL + endpoint
        print(f"📡 Çekiliyor: {name} -> {endpoint}")

        try:
            # sort=-modified_at: En son güncellenenleri getirir
            # per_page=100: Tek seferde maksimum veri (PandaScore limiti genelde 100)
            response = requests.get(full_url, headers=headers, params={"per_page": 50, "sort": "-modified_at"})
            
            if response.status_code == 200:
                data = response.json()
                
                # Dosyayı kaydet
                file_path = os.path.join(DATA_DIR, f"{name}.json")
                with open(file_path, "w", encoding="utf-8") as f:
                    json.dump(data, f, indent=4, ensure_ascii=False)
                
                print(f"✅ Kaydedildi: {file_path} ({len(data)} kayıt)")
            else:
                print(f"❌ HATA ({response.status_code}): {name} çekilemedi.")
                print(f"   Detay: {response.text}")

        except Exception as e:
            print(f"💥 Kritik Hata: {e}")

        # API'yi boğmamak için kısa mola (Rate Limit yememek için)
        time.sleep(1)
        print("-" * 40)

    print("\n🏁 TÜM İŞLEMLER TAMAMLANDI!")
    print(f"📂 Dosyalar '{DATA_DIR}' klasöründe.")

if __name__ == "__main__":
    fetch_and_save()