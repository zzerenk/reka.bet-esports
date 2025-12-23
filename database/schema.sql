-- =========================================================
-- REKA.BET FINAL MASTER SCHEMA (SERIAL FIX)
-- =========================================================

-- 0. TEMİZLİK
DROP SCHEMA public CASCADE;
CREATE SCHEMA public;

-- 1. ENUM TİPLERİ
CREATE TYPE rol_enum AS ENUM ('user', 'admin', 'moderator');
CREATE TYPE mac_durumu_enum AS ENUM ('Baslamadi', 'Canli', 'Bitti', 'Iptal');
CREATE TYPE onay_durumu_enum AS ENUM ('Beklemede', 'Onaylandi', 'Reddedildi');
CREATE TYPE kupon_durumu_enum AS ENUM ('Bekliyor', 'Kazandi', 'Kaybetti');

-- =========================================================
-- 2. TABLOLAR (Toplam 18 Adet)
-- =========================================================

-- [1] KULLANICILAR
CREATE TABLE users (
    user_id SERIAL PRIMARY KEY,
    kullanici_adi VARCHAR(50) UNIQUE NOT NULL,
    email VARCHAR(100) UNIQUE NOT NULL,
    sifre_hash VARCHAR(255) NOT NULL,
    rol rol_enum DEFAULT 'user',
    uyelik_tipi VARCHAR(20) DEFAULT 'standart',
    cuzdan_bakiyesi DECIMAL(15, 2) DEFAULT 0.00 CHECK (cuzdan_bakiyesi >= 0),
    aktif_mi BOOLEAN DEFAULT TRUE,
    olusturulma_tarihi TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    guncellenme_tarihi TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- [2] OYUNLAR (Statik ID kalabilir)
CREATE TABLE oyunlar (
    oyun_id INT PRIMARY KEY,
    isim VARCHAR(100) NOT NULL,
    slug VARCHAR(100) NOT NULL,
    guncel_versiyon VARCHAR(50),
    peak_izleyici INT DEFAULT 0,
    logo_url TEXT
);

-- [3] LİGLER (Statik ID kalabilir)
CREATE TABLE ligler (
    lig_id INT PRIMARY KEY,
    oyun_id INT REFERENCES oyunlar(oyun_id),
    isim VARCHAR(100) NOT NULL,
    slug VARCHAR(100),
    logo_url TEXT,
    guncellenme_tarihi TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- [4] SERİLER (Statik ID kalabilir)
CREATE TABLE seriler (
    seri_id INT PRIMARY KEY,
    lig_id INT REFERENCES ligler(lig_id),
    yil INTEGER,
    sezon VARCHAR(100),
    baslangic_tarihi TIMESTAMP NOT NULL,
    bitis_tarihi TIMESTAMP NOT NULL,
    guncellenme_tarihi TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- [4.5] ORGANİZATÖRLER (YENİ TABLO)
CREATE TABLE organizatorler (
    organizator_id SERIAL PRIMARY KEY,
    isim VARCHAR(100) NOT NULL,
    logo_url TEXT,
    website VARCHAR(255),
    aktif_mi BOOLEAN DEFAULT TRUE,
    guncellenme_tarihi TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- [5] TURNUVALAR (SERIAL YAPILDI)
CREATE TABLE turnuvalar (
    turnuva_id SERIAL PRIMARY KEY, -- Değişti: INT -> SERIAL
    seri_id INT REFERENCES seriler(seri_id),
    organizator_id INT REFERENCES organizatorler(organizator_id),
    isim VARCHAR(100),
    baslangic_tarihi TIMESTAMP NOT NULL,
    bitis_tarihi TIMESTAMP NOT NULL,
    canli_mi BOOLEAN DEFAULT FALSE,
    peak_izleyici INT DEFAULT 0,
    onay_durumu onay_durumu_enum DEFAULT 'Onaylandi',
    aktif_mi BOOLEAN DEFAULT TRUE,
    guncellenme_tarihi TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- [6] TAKIMLAR (SERIAL YAPILDI)
CREATE TABLE takimlar (
    takim_id SERIAL PRIMARY KEY, -- Değişti: INT -> SERIAL
    isim VARCHAR(100) NOT NULL,
    kisaltma VARCHAR(10),
    logo_url TEXT,
    slug VARCHAR(100),
    onay_durumu onay_durumu_enum DEFAULT 'Onaylandi',
    aktif_mi BOOLEAN DEFAULT TRUE,
    guncellenme_tarihi TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- [7] TURNUVA TAKIMLARI
CREATE TABLE turnuva_takimlari (
    turnuva_id INT REFERENCES turnuvalar(turnuva_id),
    takim_id INT REFERENCES takimlar(takim_id),
    PRIMARY KEY (turnuva_id, takim_id)
);

-- [8] OYUNCULAR (SERIAL YAPILDI)
CREATE TABLE oyuncular (
    oyuncu_id SERIAL PRIMARY KEY, -- Değişti: INT -> SERIAL
    suanki_takim_id INT REFERENCES takimlar(takim_id),
    suanki_oyun_id INT REFERENCES oyunlar(oyun_id),
    kullanici_adi VARCHAR(100) NOT NULL,
    ad VARCHAR(100),
    soyad VARCHAR(100),
    rol VARCHAR(50),
    resim_url TEXT,
    onay_durumu onay_durumu_enum DEFAULT 'Onaylandi',
    aktif_mi BOOLEAN DEFAULT TRUE,
    guncellenme_tarihi TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- [9] OYUNCU TRANSFER GEÇMİŞİ
CREATE TABLE oyuncu_transfer_gecmisi (
    transfer_id SERIAL PRIMARY KEY,
    oyuncu_id INT REFERENCES oyuncular(oyuncu_id) ON DELETE CASCADE,
    eski_takim_id INT REFERENCES takimlar(takim_id),
    yeni_takim_id INT REFERENCES takimlar(takim_id),
    transfer_tarihi TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    aciklama VARCHAR(255) 
);

-- [10] MAÇLAR (SERIAL YAPILDI - SORUN ÇIKARAN TABLO BUYDU)
CREATE TABLE maclar (
    mac_id SERIAL PRIMARY KEY, -- Değişti: INT -> SERIAL
    turnuva_id INT REFERENCES turnuvalar(turnuva_id),
    takim1_id INT REFERENCES takimlar(takim_id),
    takim2_id INT REFERENCES takimlar(takim_id),
    kazanan_takim_id INT REFERENCES takimlar(takim_id),
    mac_durumu mac_durumu_enum DEFAULT 'Baslamadi',
    onay_durumu onay_durumu_enum DEFAULT 'Onaylandi',
    format VARCHAR(20),
    skor_takim1 INT DEFAULT 0,
    skor_takim2 INT DEFAULT 0,
    planlanan_tarih TIMESTAMP NOT NULL,
    baslangic_tarihi TIMESTAMP NOT NULL,
    bitis_tarihi TIMESTAMP,
    canli_yayin_url TEXT,
    aktif_mi BOOLEAN DEFAULT TRUE,
    guncellenme_tarihi TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- [11] PUAN DURUMU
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

-- [12] MAÇ OYUNCU SKORLARI
CREATE TABLE mac_oyuncu_skorlari (
    skor_id SERIAL PRIMARY KEY,
    mac_id INT REFERENCES maclar(mac_id) ON DELETE CASCADE,
    oyuncu_id INT REFERENCES oyuncular(oyuncu_id),
    oynanan_karakter VARCHAR(50),
    kill INT DEFAULT 0,
    death INT DEFAULT 0,
    assist INT DEFAULT 0,
    gold_earned INT
);

-- [13] OYUNCU İSTATİSTİKLERİ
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
    CONSTRAINT uq_oyuncu_turnuva UNIQUE (turnuva_id, oyuncu_id),
    guncellenme_tarihi TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- [14] BAHİS TÜRLERİ
CREATE TABLE bahis_turleri (
    tur_id SERIAL PRIMARY KEY,
    ad VARCHAR(100) NOT NULL, 
    kod VARCHAR(50) UNIQUE NOT NULL,
    aktif_mi BOOLEAN DEFAULT TRUE
);

-- [15] MAÇ BAHİSLERİ
CREATE TABLE mac_bahisleri (
    bahis_id SERIAL PRIMARY KEY,
    mac_id INT REFERENCES maclar(mac_id) ON DELETE CASCADE,
    tur_id INT REFERENCES bahis_turleri(tur_id),
    secenek VARCHAR(50) NOT NULL,
    oran DECIMAL(5, 2) NOT NULL,
    durum VARCHAR(20) DEFAULT 'Acik',
    kazanan_secenek BOOLEAN,
    olusturulma_tarihi TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    guncellenme_tarihi TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- [16] KUPONLAR
CREATE TABLE kuponlar (
    kupon_id SERIAL PRIMARY KEY,
    user_id INT REFERENCES users(user_id),
    yatirilan_tutar DECIMAL(10, 2) NOT NULL,
    toplam_oran DECIMAL(10, 2) NOT NULL,
    olasi_kazanc DECIMAL(10, 2),
    durum kupon_durumu_enum DEFAULT 'Bekliyor',
    oynanma_tarihi TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    guncellenme_tarihi TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- [17] KUPON DETAYLARI
CREATE TABLE kupon_detaylari (
    detay_id SERIAL PRIMARY KEY,
    kupon_id INT REFERENCES kuponlar(kupon_id) ON DELETE CASCADE,
    bahis_id INT REFERENCES mac_bahisleri(bahis_id),
    oynanan_oran DECIMAL(5, 2) NOT NULL,
    sonuc VARCHAR(20) DEFAULT 'Bekliyor'
);

-- [18] CÜZDAN HAREKETLERİ
CREATE TABLE cuzdan_hareketleri (
    hareket_id SERIAL PRIMARY KEY,
    user_id INT REFERENCES users(user_id),
    islem_tipi VARCHAR(50) NOT NULL,
    tutar DECIMAL(10, 2) NOT NULL,
    ilgili_kupon_id INT REFERENCES kuponlar(kupon_id),
    tarih TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    aciklama TEXT
);

-- =========================================================
-- 3. TRIGGERLAR
-- =========================================================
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
        ortalama_kda = ((toplam_kill + NEW.kill + toplam_assist + NEW.assist)::DECIMAL / GREATEST((toplam_death + NEW.death), 1)::DECIMAL)
    WHERE oyuncu_id = NEW.oyuncu_id AND turnuva_id = (SELECT turnuva_id FROM maclar WHERE mac_id = NEW.mac_id);
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_update_stats AFTER INSERT ON mac_oyuncu_skorlari FOR EACH ROW EXECUTE FUNCTION update_leaderboard();

-- =========================================================
-- 4. STORED PROCEDURES (FULL CRUD - GÜNCELLENDİ)
-- =========================================================

-- ---------------------------------------------------------
-- A. GENEL YARDIMCI: ONAY FONKSİYONU
-- ---------------------------------------------------------
CREATE OR REPLACE FUNCTION sp_approve_item(p_table_name VARCHAR, p_id INT) RETURNS BOOLEAN AS $$
BEGIN
    IF p_table_name = 'turnuvalar' THEN
        UPDATE turnuvalar SET onay_durumu = 'Onaylandi' WHERE turnuva_id = p_id;
    ELSIF p_table_name = 'maclar' THEN
        UPDATE maclar SET onay_durumu = 'Onaylandi' WHERE mac_id = p_id;
    ELSIF p_table_name = 'takimlar' THEN
        UPDATE takimlar SET onay_durumu = 'Onaylandi' WHERE takim_id = p_id;
    ELSIF p_table_name = 'oyuncular' THEN
        UPDATE oyuncular SET onay_durumu = 'Onaylandi' WHERE oyuncu_id = p_id;
    ELSE
        RETURN FALSE;
    END IF;
    RETURN FOUND;
END;
$$ LANGUAGE plpgsql;

-- ---------------------------------------------------------
-- B. TURNUVA CRUD
-- ---------------------------------------------------------
-- CREATE (GÜNCELLENDİ: Artık SERIAL kullanıyor, ID'yi manuel hesaplamıyoruz)
CREATE OR REPLACE FUNCTION sp_create_tournament(p_role VARCHAR, p_seri_id INT, p_isim VARCHAR, p_baslangic TIMESTAMP, p_bitis TIMESTAMP) RETURNS INT AS $$
DECLARE v_id INT; v_status onay_durumu_enum;
BEGIN
    IF p_role = 'admin' THEN v_status := 'Onaylandi'; ELSE v_status := 'Beklemede'; END IF;
    
    INSERT INTO turnuvalar (seri_id, isim, baslangic_tarihi, bitis_tarihi, onay_durumu) 
    VALUES (p_seri_id, p_isim, p_baslangic, p_bitis, v_status) RETURNING turnuva_id INTO v_id;
    
    RETURN v_id;
END;
$$ LANGUAGE plpgsql;



-- DELETE


-- ---------------------------------------------------------
-- C. TAKIM CRUD
-- ---------------------------------------------------------
-- CREATE (GÜNCELLENDİ: SERIAL)
CREATE OR REPLACE FUNCTION sp_create_team(p_role VARCHAR, p_isim VARCHAR, p_kisaltma VARCHAR, p_logo TEXT) RETURNS INT AS $$
DECLARE v_id INT; v_status onay_durumu_enum;
BEGIN
    IF p_role = 'admin' THEN v_status := 'Onaylandi'; ELSE v_status := 'Beklemede'; END IF;
    
    INSERT INTO takimlar (isim, kisaltma, logo_url, slug, onay_durumu) 
    VALUES (p_isim, p_kisaltma, p_logo, LOWER(p_kisaltma), v_status) RETURNING takim_id INTO v_id;
    
    RETURN v_id;
END;
$$ LANGUAGE plpgsql;



-- DELETE


-- ---------------------------------------------------------
-- D. OYUNCU CRUD
-- ---------------------------------------------------------
-- CREATE (GÜNCELLENDİ: SERIAL)
CREATE OR REPLACE FUNCTION sp_create_player(p_role VARCHAR, p_takim_id INT, p_kullanici_adi VARCHAR, p_rol_adi VARCHAR) RETURNS INT AS $$
DECLARE v_id INT; v_status onay_durumu_enum;
BEGIN
    IF p_role = 'admin' THEN v_status := 'Onaylandi'; ELSE v_status := 'Beklemede'; END IF;
    
    INSERT INTO oyuncular (suanki_takim_id, kullanici_adi, rol, onay_durumu) 
    VALUES (p_takim_id, p_kullanici_adi, p_rol_adi, v_status) RETURNING oyuncu_id INTO v_id;
    
    RETURN v_id;
END;
$$ LANGUAGE plpgsql;

-- DELETE
CREATE OR REPLACE FUNCTION sp_delete_player(p_role VARCHAR, p_id INT) RETURNS BOOLEAN AS $$
BEGIN
    IF p_role = 'admin' THEN
        UPDATE oyuncular SET aktif_mi = FALSE WHERE oyuncu_id = p_id;
    ELSE
        UPDATE oyuncular SET aktif_mi = FALSE, onay_durumu = 'Beklemede' WHERE oyuncu_id = p_id;
    END IF;
    RETURN FOUND;
END;
$$ LANGUAGE plpgsql;

-- ---------------------------------------------------------
-- E. MAÇ CRUD
-- ---------------------------------------------------------
-- CREATE (GÜNCELLENDİ: SERIAL)
CREATE OR REPLACE FUNCTION sp_create_match(p_role VARCHAR, p_turnuva_id INT, p_takim1 INT, p_takim2 INT, p_tarih TIMESTAMP, p_format VARCHAR) RETURNS INT AS $$
DECLARE v_id INT; v_status onay_durumu_enum;
BEGIN
    IF p_role = 'admin' THEN v_status := 'Onaylandi'; ELSE v_status := 'Beklemede'; END IF;
    
    INSERT INTO maclar (turnuva_id, takim1_id, takim2_id, mac_durumu, onay_durumu, planlanan_tarih, baslangic_tarihi, format) 
    VALUES (p_turnuva_id, p_takim1, p_takim2, 'Baslamadi', v_status, p_tarih, p_tarih, p_format) RETURNING mac_id INTO v_id;
    
    RETURN v_id;
END;
$$ LANGUAGE plpgsql;



-- MAÇ SONUÇLANDIRMA (Finalize)
CREATE OR REPLACE FUNCTION sp_finalize_match(p_mac_id INT, p_kazanan_takim_id INT) RETURNS BOOLEAN AS $$
DECLARE v_turnuva_id INT; v_takim1_id INT; v_takim2_id INT; v_maglup_takim_id INT;
BEGIN
    SELECT turnuva_id, takim1_id, takim2_id INTO v_turnuva_id, v_takim1_id, v_takim2_id FROM maclar WHERE mac_id = p_mac_id;
    IF NOT FOUND THEN RETURN FALSE; END IF;
    IF p_kazanan_takim_id = v_takim1_id THEN v_maglup_takim_id := v_takim2_id; ELSE v_maglup_takim_id := v_takim1_id; END IF;
    
    UPDATE maclar SET kazanan_takim_id = p_kazanan_takim_id, mac_durumu = 'Bitti', bitis_tarihi = NOW(), onay_durumu = 'Onaylandi' WHERE mac_id = p_mac_id;
    
    INSERT INTO puan_durumu (turnuva_id, takim_id, oynanan_mac, galibiyet, maglubiyet, puan) VALUES (v_turnuva_id, p_kazanan_takim_id, 1, 1, 0, 3) 
    ON CONFLICT (turnuva_id, takim_id, grup_adi) DO UPDATE SET oynanan_mac = puan_durumu.oynanan_mac + 1, galibiyet = puan_durumu.galibiyet + 1, puan = puan_durumu.puan + 3;
    
    INSERT INTO puan_durumu (turnuva_id, takim_id, oynanan_mac, galibiyet, maglubiyet, puan) VALUES (v_turnuva_id, v_maglup_takim_id, 1, 0, 1, 0)
    ON CONFLICT (turnuva_id, takim_id, grup_adi) DO UPDATE SET oynanan_mac = puan_durumu.oynanan_mac + 1, maglubiyet = puan_durumu.maglubiyet + 1;
    RETURN TRUE;
END;
$$ LANGUAGE plpgsql;

-- =========================================================
-- 6. TRİGGER'LAR (Otomatik Güncelleme Tarihleri)
-- =========================================================

-- Trigger fonksiyonu: guncellenme_tarihi'ni otomatik günceller
CREATE OR REPLACE FUNCTION update_guncellenme_tarihi()
RETURNS TRIGGER AS $$
BEGIN
    NEW.guncellenme_tarihi = CURRENT_TIMESTAMP;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

-- Trigger'ları ilgili tablolara uygula
CREATE TRIGGER trigger_update_users_timestamp
    BEFORE UPDATE ON users
    FOR EACH ROW
    EXECUTE FUNCTION update_guncellenme_tarihi();

CREATE TRIGGER trigger_update_ligler_timestamp
    BEFORE UPDATE ON ligler
    FOR EACH ROW
    EXECUTE FUNCTION update_guncellenme_tarihi();

CREATE TRIGGER trigger_update_seriler_timestamp
    BEFORE UPDATE ON seriler
    FOR EACH ROW
    EXECUTE FUNCTION update_guncellenme_tarihi();

CREATE TRIGGER trigger_update_organizatorler_timestamp
    BEFORE UPDATE ON organizatorler
    FOR EACH ROW
    EXECUTE FUNCTION update_guncellenme_tarihi();

CREATE TRIGGER trigger_update_turnuvalar_timestamp
    BEFORE UPDATE ON turnuvalar
    FOR EACH ROW
    EXECUTE FUNCTION update_guncellenme_tarihi();

CREATE TRIGGER trigger_update_takimlar_timestamp
    BEFORE UPDATE ON takimlar
    FOR EACH ROW
    EXECUTE FUNCTION update_guncellenme_tarihi();

CREATE TRIGGER trigger_update_oyuncular_timestamp
    BEFORE UPDATE ON oyuncular
    FOR EACH ROW
    EXECUTE FUNCTION update_guncellenme_tarihi();

CREATE TRIGGER trigger_update_maclar_timestamp
    BEFORE UPDATE ON maclar
    FOR EACH ROW
    EXECUTE FUNCTION update_guncellenme_tarihi();


-- ---------------------------------------------------------
-- F. KULLANICI (AUTH & YÖNETİM)
-- ---------------------------------------------------------
CREATE OR REPLACE FUNCTION sp_user_register(p_kullanici_adi VARCHAR, p_email VARCHAR, p_sifre_hash VARCHAR, p_uyelik_tipi VARCHAR) RETURNS INT AS $$
DECLARE v_user_id INT;
BEGIN
    INSERT INTO users (kullanici_adi, email, sifre_hash, rol, uyelik_tipi) VALUES (p_kullanici_adi, p_email, p_sifre_hash, 'user', p_uyelik_tipi) RETURNING user_id INTO v_user_id;
    RETURN v_user_id;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE FUNCTION sp_admin_soft_delete_user(p_user_id INT) RETURNS BOOLEAN AS $$
BEGIN
    UPDATE users SET aktif_mi = FALSE WHERE user_id = p_user_id;
    RETURN FOUND;
END;
$$ LANGUAGE plpgsql;

-- =========================================================
-- G. ADMIN: KULLANICI YÖNETİMİ (Full CRUD)
-- =========================================================

-- 1. LISTELEME
CREATE OR REPLACE FUNCTION sp_admin_list_users(p_search VARCHAR DEFAULT NULL, p_limit INT DEFAULT 50) 
RETURNS TABLE (
    user_id INT, 
    kullanici_adi VARCHAR, 
    email VARCHAR, 
    rol rol_enum, 
    uyelik_tipi VARCHAR, 
    bakiye DECIMAL, 
    aktif_mi BOOLEAN, 
    kayit_tarihi TIMESTAMP
) AS $$
BEGIN
    RETURN QUERY 
    SELECT u.user_id, u.kullanici_adi, u.email, u.rol, u.uyelik_tipi, u.cuzdan_bakiyesi, u.aktif_mi, u.olusturulma_tarihi 
    FROM users u
    WHERE (p_search IS NULL OR u.kullanici_adi ILIKE '%' || p_search || '%' OR u.email ILIKE '%' || p_search || '%')
    ORDER BY u.user_id DESC 
    LIMIT p_limit;
END;
$$ LANGUAGE plpgsql;

-- 2. EKLEME
CREATE OR REPLACE FUNCTION sp_admin_create_user(
    p_kullanici_adi VARCHAR, 
    p_email VARCHAR, 
    p_sifre_hash VARCHAR, 
    p_rol rol_enum, 
    p_uyelik_tipi VARCHAR, 
    p_bakiye DECIMAL
) RETURNS INT AS $$
DECLARE v_user_id INT;
BEGIN
    INSERT INTO users (kullanici_adi, email, sifre_hash, rol, uyelik_tipi, cuzdan_bakiyesi, aktif_mi) 
    VALUES (p_kullanici_adi, p_email, p_sifre_hash, p_rol, p_uyelik_tipi, p_bakiye, TRUE) 
    RETURNING user_id INTO v_user_id;
    RETURN v_user_id;
END;
$$ LANGUAGE plpgsql;



-- 4. BAKİYE GÜNCELLEME
CREATE OR REPLACE FUNCTION sp_admin_update_balance(p_user_id INT, p_miktar DECIMAL) RETURNS DECIMAL AS $$
DECLARE v_yeni_bakiye DECIMAL;
BEGIN
    UPDATE users SET cuzdan_bakiyesi = cuzdan_bakiyesi + p_miktar WHERE user_id = p_user_id 
    RETURNING cuzdan_bakiyesi INTO v_yeni_bakiye;
    
    INSERT INTO cuzdan_hareketleri (user_id, islem_tipi, tutar, aciklama) 
    VALUES (p_user_id, 'Admin_Duzeltme', p_miktar, 'Admin tarafından bakiye güncellemesi');
    
    RETURN v_yeni_bakiye;
END;
$$ LANGUAGE plpgsql;

-- Bu fonksiyon backend'den çağrılacak ve gerçek silme yapacak
CREATE OR REPLACE FUNCTION sp_admin_delete_user(p_user_id INT)
RETURNS BOOLEAN AS $$
BEGIN
    -- Önce alt tablolardaki bağımlılıkları temizle
    DELETE FROM cuzdan_hareketleri WHERE user_id = p_user_id;
    
    -- Kuponları silerken kupon_detaylari tablosu ON DELETE CASCADE olduğu için otomatik silinir
    DELETE FROM kuponlar WHERE user_id = p_user_id;
    
    -- Şimdi kullanıcıyı silebilirsin
    DELETE FROM users WHERE user_id = p_user_id;
    
    RETURN FOUND;
END;
$$ LANGUAGE plpgsql;

-- 1. KULLANICI GÜNCELLEME (Kullanıcı Adı ve Bakiye eklendi)
CREATE OR REPLACE FUNCTION sp_admin_update_user(
    p_user_id INT, 
    p_email VARCHAR, 
    p_rol rol_enum, 
    p_uyelik_tipi VARCHAR, 
    p_aktif_mi BOOLEAN,
    p_kullanici_adi VARCHAR, -- Yeni
    p_bakiye DECIMAL -- Yeni
) RETURNS BOOLEAN AS $$
BEGIN
    UPDATE users 
    SET 
        email = COALESCE(p_email, email),
        rol = COALESCE(p_rol, rol),
        uyelik_tipi = COALESCE(p_uyelik_tipi, uyelik_tipi),
        aktif_mi = COALESCE(p_aktif_mi, aktif_mi),
        kullanici_adi = COALESCE(p_kullanici_adi, kullanici_adi), -- Değişen kısım
        cuzdan_bakiyesi = COALESCE(p_bakiye, cuzdan_bakiyesi)     -- Değişen kısım
    WHERE user_id = p_user_id;
    RETURN FOUND;
END;
$$ LANGUAGE plpgsql;

-- 2. TURNUVA GÜNCELLEME (Oyun/Seri, Başlangıç ve Bitiş Tarihleri eklendi)
CREATE OR REPLACE FUNCTION sp_update_tournament(
    p_role VARCHAR, 
    p_id INT, 
    p_isim VARCHAR,
    p_seri_id INT, -- Yeni (Oyun değiştirmek için)
    p_baslangic TIMESTAMP, -- Yeni
    p_bitis TIMESTAMP -- Yeni
) RETURNS BOOLEAN AS $$
DECLARE v_status onay_durumu_enum;
BEGIN
    IF p_role = 'admin' THEN v_status := 'Onaylandi'; ELSE v_status := 'Beklemede'; END IF;
    
    UPDATE turnuvalar 
    SET 
        isim = COALESCE(p_isim, isim),
        seri_id = COALESCE(p_seri_id, seri_id),
        baslangic_tarihi = COALESCE(p_baslangic, baslangic_tarihi),
        bitis_tarihi = COALESCE(p_bitis, bitis_tarihi),
        onay_durumu = v_status 
    WHERE turnuva_id = p_id;
    RETURN FOUND;
END;
$$ LANGUAGE plpgsql;

-- 3. TAKIM GÜNCELLEME (Kısaltma eklendi)
CREATE OR REPLACE FUNCTION sp_update_team(
    p_role VARCHAR, 
    p_id INT, 
    p_isim VARCHAR, 
    p_logo TEXT,
    p_kisaltma VARCHAR -- Yeni
) RETURNS BOOLEAN AS $$
DECLARE v_status onay_durumu_enum;
BEGIN
    IF p_role = 'admin' THEN v_status := 'Onaylandi'; ELSE v_status := 'Beklemede'; END IF;
    
    UPDATE takimlar 
    SET 
        isim = COALESCE(p_isim, isim),
        logo_url = COALESCE(p_logo, logo_url),
        kisaltma = COALESCE(p_kisaltma, kisaltma),
        slug = LOWER(COALESCE(p_kisaltma, kisaltma)), -- Slug'ı da güncelleyelim
        onay_durumu = v_status 
    WHERE takim_id = p_id;
    RETURN FOUND;
END;
$$ LANGUAGE plpgsql;

-- 4. MAÇ GÜNCELLEME (Bu yeni bir fonksiyon olabilir veya eskisini güncelle)
CREATE OR REPLACE FUNCTION sp_update_match(
    p_role VARCHAR,
    p_mac_id INT,
    p_turnuva_id INT,
    p_takim1_id INT,
    p_takim2_id INT,
    p_tarih TIMESTAMP,
    p_format VARCHAR,
    p_url VARCHAR
) RETURNS BOOLEAN AS $$
BEGIN
    UPDATE maclar 
    SET 
        turnuva_id = COALESCE(p_turnuva_id, turnuva_id),
        takim1_id = COALESCE(p_takim1_id, takim1_id),
        takim2_id = COALESCE(p_takim2_id, takim2_id),
        planlanan_tarih = COALESCE(p_tarih, planlanan_tarih),
        format = COALESCE(p_format, format),
        canli_yayin_url = COALESCE(p_url, canli_yayin_url)
    WHERE mac_id = p_mac_id;
    RETURN FOUND;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE FUNCTION sp_delete_tournament(p_role VARCHAR, p_id INT) RETURNS BOOLEAN AS $$
BEGIN
    IF p_role = 'admin' THEN
        -- Turnuvaya bağlı tüm maçları sil (FK hatalarını önlemek için)
        DELETE FROM maclar WHERE turnuva_id = p_id;
        -- Turnuva istatistiklerini ve puan durumunu sil
        DELETE FROM oyuncu_istatistikleri WHERE turnuva_id = p_id;
        DELETE FROM puan_durumu WHERE turnuva_id = p_id;
        -- Takım eşleşmelerini sil
        DELETE FROM turnuva_takimlari WHERE turnuva_id = p_id;
        -- Turnuvayı sil
        DELETE FROM turnuvalar WHERE turnuva_id = p_id;
        RETURN FOUND;
    END IF;
    RETURN FALSE;
END;
$$ LANGUAGE plpgsql;

-- [6] TAKIM SİL (HARD DELETE)
CREATE OR REPLACE FUNCTION sp_delete_team(p_role VARCHAR, p_id INT) RETURNS BOOLEAN AS $$
BEGIN
    IF p_role = 'admin' THEN
        -- Önce takıma bağlı oyuncu transfer geçmişini temizle
        DELETE FROM oyuncu_transfer_gecmisi WHERE eski_takim_id = p_id OR yeni_takim_id = p_id;
        -- Oyuncuların takım referansını kaldır (veya oyuncuları sil)
        UPDATE oyuncular SET suanki_takim_id = NULL WHERE suanki_takim_id = p_id;
        -- Takımın maçlarını sil (Yukarıdaki fonksiyonu tetikler veya manuel siler)
        DELETE FROM maclar WHERE takim1_id = p_id OR takim2_id = p_id;
        -- Puan durumunu temizle
        DELETE FROM puan_durumu WHERE takim_id = p_id;
        -- Turnuva eşleşmesini sil
        DELETE FROM turnuva_takimlari WHERE takim_id = p_id;
        -- Takımı sil
        DELETE FROM takimlar WHERE takim_id = p_id;
        RETURN FOUND;
    END IF;
    RETURN FALSE;
END;
$$ LANGUAGE plpgsql;

-- [10] MAÇ SİL (HARD DELETE)
CREATE OR REPLACE FUNCTION sp_delete_match(p_role VARCHAR, p_id INT) RETURNS BOOLEAN AS $$
BEGIN
    IF p_role = 'admin' THEN
        -- Maça bağlı bahis detaylarını kuponlardan temizle
        DELETE FROM kupon_detaylari WHERE bahis_id IN (SELECT bahis_id FROM mac_bahisleri WHERE mac_id = p_id);
        -- Maça bağlı bahisleri sil
        DELETE FROM mac_bahisleri WHERE mac_id = p_id;
        -- Maçtaki oyuncu skorlarını sil
        DELETE FROM mac_oyuncu_skorlari WHERE mac_id = p_id;
        -- Maçı sil
        DELETE FROM maclar WHERE mac_id = p_id;
        RETURN FOUND;
    END IF;
    RETURN FALSE;
END;
$$ LANGUAGE plpgsql;