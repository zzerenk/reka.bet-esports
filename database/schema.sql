-- --- TEMİZLİK (Her şeyi sıfırlamak için) ---
DROP TABLE IF EXISTS bahis_oranlari CASCADE;
DROP TABLE IF EXISTS mac_istatistikleri CASCADE;
DROP TABLE IF EXISTS maclar CASCADE;
DROP TABLE IF EXISTS turnuvalar CASCADE;
DROP TABLE IF EXISTS transfer_gecmisi CASCADE;
DROP TABLE IF EXISTS takimlar CASCADE;
DROP TABLE IF EXISTS oyuncular CASCADE;
DROP TABLE IF EXISTS oyunlar CASCADE;
DROP TABLE IF EXISTS users CASCADE;

-- --- TABLO OLUŞTURMA ---

-- 1. Kullanıcılar (Login işlemleri için)
CREATE TABLE users (
    user_id SERIAL PRIMARY KEY,
    username VARCHAR(50) UNIQUE NOT NULL,
    password_hash VARCHAR(255) NOT NULL, -- Şifreler hashlenmiş tutulmalı
    role VARCHAR(20) CHECK (role IN ('Player', 'Organizer', 'Admin')) DEFAULT 'Player',
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- 2. Oyunlar (LoL, CS2, Valorant)
CREATE TABLE oyunlar (
    oyun_id SERIAL PRIMARY KEY,
    slug VARCHAR(50) UNIQUE NOT NULL, -- URL için (league-of-legends)
    isim VARCHAR(100) NOT NULL,
    tur VARCHAR(50), -- FPS, MOBA
    logo_url VARCHAR(255)
);

-- 3. Oyuncular (Kişisel Bilgiler)
CREATE TABLE oyuncular (
    oyuncu_id SERIAL PRIMARY KEY,
    nickname VARCHAR(50) NOT NULL,
    isim VARCHAR(100),
    soyisim VARCHAR(100),
    uyruk VARCHAR(50),
    dogum_tarihi DATE
);

-- 4. Takımlar
CREATE TABLE takimlar (
    takim_id SERIAL PRIMARY KEY,
    isim VARCHAR(100) NOT NULL,
    kisaltma VARCHAR(10), -- T1, G2
    logo_url VARCHAR(255),
    uyruk VARCHAR(50)
);

-- 5. Transfer Geçmişi (Hangi oyuncu ne zaman neredeydi)
CREATE TABLE transfer_gecmisi (
    transfer_id SERIAL PRIMARY KEY,
    oyuncu_id INT REFERENCES oyuncular(oyuncu_id) ON DELETE CASCADE,
    takim_id INT REFERENCES takimlar(takim_id) ON DELETE CASCADE,
    baslangic_tarihi DATE NOT NULL,
    bitis_tarihi DATE, -- NULL ise şu an hala o takımda
    rol VARCHAR(50) -- Mid, Support, IGL
);

-- 6. Turnuvalar
CREATE TABLE turnuvalar (
    turnuva_id SERIAL PRIMARY KEY,
    oyun_id INT REFERENCES oyunlar(oyun_id) ON DELETE CASCADE,
    isim VARCHAR(150) NOT NULL, -- 'Worlds 2024'
    odul_havuzu DECIMAL(15,2),
    baslangic_tarihi DATE,
    bitis_tarihi DATE
);

-- 7. Maçlar
CREATE TABLE maclar (
    mac_id SERIAL PRIMARY KEY,
    turnuva_id INT REFERENCES turnuvalar(turnuva_id) ON DELETE CASCADE,
    takim1_id INT REFERENCES takimlar(takim_id) ON DELETE CASCADE,
    takim2_id INT REFERENCES takimlar(takim_id) ON DELETE CASCADE,
    kazanan_takim_id INT REFERENCES takimlar(takim_id),
    baslangic_zamani TIMESTAMP,
    mac_format VARCHAR(10) -- BO1, BO3, BO5
);

-- 8. Maç İstatistikleri (Detaylar)
CREATE TABLE mac_istatistikleri (
    istatistik_id SERIAL PRIMARY KEY,
    mac_id INT REFERENCES maclar(mac_id) ON DELETE CASCADE,
    oyuncu_id INT REFERENCES oyuncular(oyuncu_id) ON DELETE CASCADE,
    takim_id INT REFERENCES takimlar(takim_id), 
    kills INT DEFAULT 0,
    deaths INT DEFAULT 0,
    assists INT DEFAULT 0,
    karakter_adi VARCHAR(50) -- Jett, Ahri vb.
);

-- 9. Bahis Oranları (Simülasyon için)
CREATE TABLE bahis_oranlari (
    oran_id SERIAL PRIMARY KEY,
    mac_id INT REFERENCES maclar(mac_id) ON DELETE CASCADE,
    bahis_turu VARCHAR(50), -- 'Mac Sonucu'
    secenek VARCHAR(50),    -- 'Takim1', 'Takim2'
    oran DECIMAL(5,2),      -- 1.85
    durum VARCHAR(20) DEFAULT 'aktif'
);