-- ==========================================
-- 0. TEMİZLİK (Her şeyi sıfırlamak için)
-- ==========================================
DROP TABLE IF EXISTS cuzdan_hareketleri CASCADE;
DROP TABLE IF EXISTS kupon_detaylari CASCADE;
DROP TABLE IF EXISTS kuponlar CASCADE;
DROP TABLE IF EXISTS mac_bahisleri CASCADE;
DROP TABLE IF EXISTS bahis_turleri CASCADE;
DROP TABLE IF EXISTS mac_oyuncu_skorlari CASCADE;
DROP TABLE IF EXISTS oyuncu_istatistikleri CASCADE;
DROP TABLE IF EXISTS puan_durumu CASCADE;
DROP TABLE IF EXISTS maclar CASCADE;
DROP TABLE IF EXISTS oyuncu_transfer_gecmisi CASCADE; -- Yeni eklendi
DROP TABLE IF EXISTS oyuncular CASCADE;
DROP TABLE IF EXISTS turnuva_takimlari CASCADE;
DROP TABLE IF EXISTS turnuvalar CASCADE;
DROP TABLE IF EXISTS seriler CASCADE;
DROP TABLE IF EXISTS ligler CASCADE;
DROP TABLE IF EXISTS takimlar CASCADE;
DROP TABLE IF EXISTS oyunlar CASCADE;
DROP TABLE IF EXISTS users CASCADE;

-- ==========================================
-- 1. KULLANICI YÖNETİMİ
-- ==========================================
CREATE TABLE users (
    user_id SERIAL PRIMARY KEY,
    kullanici_adi VARCHAR(50) UNIQUE NOT NULL,
    email VARCHAR(100) UNIQUE NOT NULL,
    sifre_hash VARCHAR(255) NOT NULL,
    rol VARCHAR(20) DEFAULT 'user' CHECK (rol IN ('user', 'admin', 'moderator')),
    uyelik_tipi VARCHAR(20) DEFAULT 'standart' CHECK (uyelik_tipi IN ('standart', 'vip', 'premium')),
    cuzdan_bakiyesi DECIMAL(15, 2) DEFAULT 0.00 CHECK (cuzdan_bakiyesi >= 0),
    aktif_mi BOOLEAN DEFAULT TRUE,
    son_giris_tarihi TIMESTAMP,
    olusturulma_tarihi TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- ==========================================
-- 2. E-SPOR VERİ TABANI
-- ==========================================
CREATE TABLE oyunlar (
    oyun_id INT PRIMARY KEY,
    isim VARCHAR(100) NOT NULL,
    slug VARCHAR(100) NOT NULL,
    guncel_versiyon VARCHAR(50)
);

CREATE TABLE ligler (
    lig_id INT PRIMARY KEY,
    oyun_id INT REFERENCES oyunlar(oyun_id),
    isim VARCHAR(100) NOT NULL,
    slug VARCHAR(100),
    logo_url TEXT,
    guncellenme_tarihi TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE seriler (
    seri_id INT PRIMARY KEY,
    lig_id INT REFERENCES ligler(lig_id),
    yil INTEGER,
    sezon VARCHAR(100),
    baslangic_tarihi TIMESTAMP,
    bitis_tarihi TIMESTAMP,
    guncellenme_tarihi TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE turnuvalar (
    turnuva_id INT PRIMARY KEY,
    seri_id INT REFERENCES seriler(seri_id),
    isim VARCHAR(100),
    baslangic_tarihi TIMESTAMP,
    bitis_tarihi TIMESTAMP,
    canli_mi BOOLEAN DEFAULT FALSE,
    guncellenme_tarihi TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE takimlar (
    takim_id INT PRIMARY KEY,
    isim VARCHAR(100) NOT NULL,
    kisaltma VARCHAR(10),
    logo_url TEXT,
    slug VARCHAR(100),
    guncellenme_tarihi TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE turnuva_takimlari (
    turnuva_id INT REFERENCES turnuvalar(turnuva_id),
    takim_id INT REFERENCES takimlar(takim_id),
    PRIMARY KEY (turnuva_id, takim_id)
);

CREATE TABLE oyuncular (
    oyuncu_id INT PRIMARY KEY,
    suanki_takim_id INT REFERENCES takimlar(takim_id),
    suanki_oyun_id INT REFERENCES oyunlar(oyun_id),
    kullanici_adi VARCHAR(100) NOT NULL,
    ad VARCHAR(100),
    soyad VARCHAR(100),
    rol VARCHAR(50),
    resim_url TEXT,
    aktif_mi BOOLEAN DEFAULT TRUE,
    guncellenme_tarihi TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- YENİ: TRANSFER GEÇMİŞİ TABLOSU
CREATE TABLE oyuncu_transfer_gecmisi (
    transfer_id SERIAL PRIMARY KEY,
    oyuncu_id INT REFERENCES oyuncular(oyuncu_id) ON DELETE CASCADE,
    eski_takim_id INT REFERENCES takimlar(takim_id),
    yeni_takim_id INT REFERENCES takimlar(takim_id),
    transfer_tarihi TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    aciklama VARCHAR(255) -- 'Free Agent', 'Buyout', 'Kiralık' vb.
);

CREATE TABLE maclar (
    mac_id INT PRIMARY KEY,
    turnuva_id INT REFERENCES turnuvalar(turnuva_id),
    takim1_id INT REFERENCES takimlar(takim_id),
    takim2_id INT REFERENCES takimlar(takim_id),
    kazanan_takim_id INT REFERENCES takimlar(takim_id),
    mac_durumu VARCHAR(20) DEFAULT 'Baslamadi' CHECK (mac_durumu IN ('Baslamadi', 'Canli', 'Bitti', 'Iptal')),
    format VARCHAR(20),
    skor_takim1 INT DEFAULT 0,
    skor_takim2 INT DEFAULT 0,
    planlanan_tarih TIMESTAMP,
    baslangic_tarihi TIMESTAMP,
    bitis_tarihi TIMESTAMP,
    canli_yayin_url TEXT,
    guncellenme_tarihi TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- ==========================================
-- 3. İSTATİSTİK VE SIRALAMA
-- ==========================================
CREATE TABLE puan_durumu (
    sirala_id SERIAL PRIMARY KEY,
    turnuva_id INT REFERENCES turnuvalar(turnuva_id) ON DELETE CASCADE,
    takim_id INT REFERENCES takimlar(takim_id) ON DELETE CASCADE,
    grup_adi VARCHAR(50) DEFAULT 'Genel',
    oynanan_mac INT DEFAULT 0,
    galibiyet INT DEFAULT 0,
    maglubiyet INT DEFAULT 0,
    puan INT DEFAULT 0,
    averaj INT DEFAULT 0,
    CONSTRAINT uq_takim_turnuva UNIQUE (turnuva_id, takim_id, grup_adi)
);

CREATE TABLE mac_oyuncu_skorlari (
    skor_id SERIAL PRIMARY KEY,
    mac_id INT REFERENCES maclar(mac_id) ON DELETE CASCADE,
    oyuncu_id INT REFERENCES oyuncular(oyuncu_id),
    oynanan_karakter VARCHAR(50),
    kill INT DEFAULT 0,
    death INT DEFAULT 0,
    assist INT DEFAULT 0,
    gold_earned INT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE oyuncu_istatistikleri (
    istatistik_id SERIAL PRIMARY KEY,
    turnuva_id INT REFERENCES turnuvalar(turnuva_id) ON DELETE CASCADE,
    oyuncu_id INT REFERENCES oyuncular(oyuncu_id),
    takim_id INT REFERENCES takimlar(takim_id),
    oynanan_mac INT DEFAULT 0,
    toplam_kill INT DEFAULT 0,
    toplam_death INT DEFAULT 0,
    toplam_assist INT DEFAULT 0,
    ortalama_kda DECIMAL(5, 2) DEFAULT 0.00,
    guncellenme_tarihi TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT uq_oyuncu_turnuva UNIQUE (turnuva_id, oyuncu_id)
);

-- ==========================================
-- 4. BAHİS VE MARKET SİSTEMİ
-- ==========================================
CREATE TABLE bahis_turleri (
    tur_id SERIAL PRIMARY KEY,
    ad VARCHAR(100) NOT NULL, 
    kod VARCHAR(50) UNIQUE NOT NULL,
    aktif_mi BOOLEAN DEFAULT TRUE
);

CREATE TABLE mac_bahisleri (
    bahis_id SERIAL PRIMARY KEY,
    mac_id INT REFERENCES maclar(mac_id) ON DELETE CASCADE,
    tur_id INT REFERENCES bahis_turleri(tur_id),
    oyuncu_id INT REFERENCES oyuncular(oyuncu_id), 
    secenek VARCHAR(50) NOT NULL,
    oran DECIMAL(5, 2) NOT NULL,
    barem DECIMAL(5, 2),
    durum VARCHAR(20) DEFAULT 'Acik' CHECK (durum IN ('Acik', 'Kapali', 'Sonuclandi')),
    kazanan_secenek BOOLEAN,
    olusturulma_tarihi TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE kuponlar (
    kupon_id SERIAL PRIMARY KEY,
    user_id INT REFERENCES users(user_id),
    yatirilan_tutar DECIMAL(10, 2) NOT NULL,
    toplam_oran DECIMAL(10, 2) NOT NULL,
    olasi_kazanc DECIMAL(10, 2),
    durum VARCHAR(20) DEFAULT 'Bekliyor' CHECK (durum IN ('Bekliyor', 'Kazandi', 'Kaybetti')),
    oynanma_tarihi TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE kupon_detaylari (
    detay_id SERIAL PRIMARY KEY,
    kupon_id INT REFERENCES kuponlar(kupon_id) ON DELETE CASCADE,
    bahis_id INT REFERENCES mac_bahisleri(bahis_id),
    oynanan_oran DECIMAL(5, 2) NOT NULL,
    sonuc VARCHAR(20) DEFAULT 'Bekliyor' CHECK (sonuc IN ('Bekliyor', 'Kazandi', 'Kaybetti', 'Iade'))
);

CREATE TABLE cuzdan_hareketleri (
    hareket_id SERIAL PRIMARY KEY,
    user_id INT REFERENCES users(user_id),
    islem_tipi VARCHAR(50) NOT NULL,
    tutar DECIMAL(10, 2) NOT NULL,
    ilgili_kupon_id INT REFERENCES kuponlar(kupon_id),
    tarih TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    aciklama TEXT
);


-- Trigger Tanımlamaları
CREATE OR REPLACE FUNCTION update_leaderboard() RETURNS TRIGGER AS $$
BEGIN
    INSERT INTO oyuncu_istatistikleri (turnuva_id, oyuncu_id, takim_id)
    SELECT m.turnuva_id, NEW.oyuncu_id, m.takim1_id
    FROM maclar m WHERE m.mac_id = NEW.mac_id
    ON CONFLICT (turnuva_id, oyuncu_id) DO NOTHING;

    UPDATE oyuncu_istatistikleri
    SET 
        oynanan_mac = oynanan_mac + 1,
        toplam_kill = toplam_kill + NEW.kill,
        toplam_death = toplam_death + NEW.death,
        toplam_assist = toplam_assist + NEW.assist,
        ortalama_kda = (
            (toplam_kill + NEW.kill + toplam_assist + NEW.assist)::DECIMAL / 
            GREATEST((toplam_death + NEW.death), 1)::DECIMAL
        )
    WHERE oyuncu_id = NEW.oyuncu_id 
      AND turnuva_id = (SELECT turnuva_id FROM maclar WHERE mac_id = NEW.mac_id);

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_update_stats
AFTER INSERT ON mac_oyuncu_skorlari
FOR EACH ROW
EXECUTE FUNCTION update_leaderboard();