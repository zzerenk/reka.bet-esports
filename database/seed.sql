-- =========================================================
-- 1. TEMİZLİK
-- =========================================================
TRUNCATE 
    cuzdan_hareketleri, kupon_detaylari, kuponlar, mac_bahisleri, bahis_turleri, 
    oyuncu_istatistikleri, mac_oyuncu_skorlari, puan_durumu, maclar, 
    oyuncu_transfer_gecmisi, oyuncular, turnuva_takimlari, takimlar, 
    turnuvalar, organizatorler, seriler, ligler, oyunlar, users 
    RESTART IDENTITY CASCADE;

-- =========================================================
-- 2. KULLANICILAR (admin123 / user123)
-- =========================================================
INSERT INTO users (kullanici_adi, email, sifre_hash, rol, uyelik_tipi, cuzdan_bakiyesi) VALUES
('admin', 'admin@reka.bet', 'admin123', 'admin', 'premium', 100000.00),
('user1', 'user1@example.com', 'user123', 'user', 'standart', 1500.00),
('user2', 'user2@example.com', 'user123', 'user', 'premium', 5000.00),
('user3', 'user3@example.com', 'user123', 'user', 'standart', 250.00),
('mod_deniz', 'deniz@reka.bet', 'admin123', 'moderator', 'standart', 1000.00);

-- =========================================================
-- 3. OYUNLAR (Görselli)
-- =========================================================
INSERT INTO oyunlar (oyun_id, isim, slug, guncel_versiyon, logo_url) VALUES
(1, 'League of Legends', 'league-of-legends', '15.1', 'https://esports-logos.com/lol.png'),
(2, 'Counter-Strike 2', 'cs-2', 'v2.0', 'https://esports-logos.com/cs2.png'),
(3, 'Valorant', 'valorant', 'v9.0', 'https://esports-logos.com/valorant.png'),
(4, 'Dota 2', 'dota-2', '7.37', 'https://esports-logos.com/dota2.png'),
(5, 'Rocket League', 'rocket-league', 'v3.1', 'https://esports-logos.com/rl.png');

-- =========================================================
-- 4. LİGLER & ORGANİZATÖRLER
-- =========================================================
INSERT INTO ligler (lig_id, oyun_id, isim, slug, logo_url) VALUES
(10, 1, 'Şampiyonluk Ligi (TCL)', 'tcl', 'https://cdn.reka.bet/ligs/tcl.png'),
(20, 2, 'PGL Major', 'pgl-major', 'https://cdn.reka.bet/ligs/pgl.png'),
(30, 3, 'VCT Masters', 'vct-masters', 'https://cdn.reka.bet/ligs/vct.png');

INSERT INTO organizatorler (isim, website, logo_url) VALUES 
('Riot Games', 'https://riot.com', 'https://cdn.reka.bet/orgs/riot.png'), 
('PGL', 'https://pgl.gg', 'https://cdn.reka.bet/orgs/pgl.png'),
('ESL', 'https://eslgaming.com', 'https://cdn.reka.bet/orgs/esl.png'),
('Blast', 'https://blast.tv', 'https://cdn.reka.bet/orgs/blast.png'),
('Valve', 'https://valvesoftware.com', 'https://cdn.reka.bet/orgs/valve.png');

-- =========================================================
-- 5. SERİLER & TURNUVALAR
-- =========================================================
INSERT INTO seriler (seri_id, lig_id, yil, sezon, baslangic_tarihi, bitis_tarihi) VALUES
(100, 10, 2025, 'Kış Mevsimi', '2025-12-01', '2026-03-01'),
(200, 20, 2026, 'Kopenhag 2026', '2026-01-10', '2026-06-01');

INSERT INTO turnuvalar (seri_id, organizator_id, isim, baslangic_tarihi, bitis_tarihi, canli_mi) VALUES
(100, 1, 'TCL 2025 Finals', '2025-12-20', '2026-02-20', TRUE),
(100, 1, 'LEC Winter 2025', '2025-12-25', '2026-01-30', FALSE),
(200, 2, 'Major Kopenhag', '2026-03-01', '2026-03-15', FALSE),
(100, 3, 'ESL One 2025', '2025-12-10', '2025-12-28', FALSE),
(200, 4, 'Blast Premier', '2026-04-01', '2026-04-20', FALSE);

-- =========================================================
-- 6. TAKIMLAR (Logolu)
-- =========================================================
INSERT INTO takimlar (isim, kisaltma, slug, logo_url) VALUES
('SuperMassive', 'SUP', 'supermassive', 'https://cdn.reka.bet/teams/sup.png'),
('Galatasaray Espor', 'GS', 'galatasaray', 'https://cdn.reka.bet/teams/gs.png'),
('Fenerbahçe Espor', 'FB', 'fenerbahce', 'https://cdn.reka.bet/teams/fb.png'),
('G2 Esports', 'G2', 'g2-esports', 'https://cdn.reka.bet/teams/g2.png'),
('Natus Vincere', 'NAVI', 'natus-vincere', 'https://cdn.reka.bet/teams/navi.png'),
('FaZe Clan', 'FAZE', 'faze-clan', 'https://cdn.reka.bet/teams/faze.png');

-- Turnuva-Takım Eşleşmesi
INSERT INTO turnuva_takimlari (turnuva_id, takim_id) VALUES 
(1, 1), (1, 2), (1, 3), (1, 4), (1, 5), (1, 6);

-- =========================================================
-- 7. OYUNCULAR (Resimli)
-- =========================================================
INSERT INTO oyuncular (suanki_takim_id, suanki_oyun_id, kullanici_adi, ad, soyad, rol, resim_url) VALUES
(1, 1, 'Armut', 'İrfan', 'Tükek', 'Top', 'https://cdn.reka.bet/players/armut.jpg'),
(1, 1, 'Closer', 'Can', 'Çelik', 'Jungle', 'https://cdn.reka.bet/players/closer.jpg'),
(2, 1, 'Bolulu', 'Onur', 'Can', 'Mid', 'https://cdn.reka.bet/players/bolulu.jpg'),
(4, 2, 'm0NESY', 'Ilya', 'Osipov', 'AWP', 'https://cdn.reka.bet/players/monesy.jpg'),
(5, 2, 's1mple', 'Oleksandr', 'Kostyliev', 'Rifler', 'https://cdn.reka.bet/players/s1mple.jpg'),
(6, 2, 'karrigan', 'Finn', 'Andersen', 'IGL', 'https://cdn.reka.bet/players/karrigan.jpg');

-- =========================================================
-- 8. MAÇLAR & PUAN DURUMU
-- =========================================================
INSERT INTO maclar (turnuva_id, takim1_id, takim2_id, mac_durumu, format, planlanan_tarih, baslangic_tarihi) VALUES
(1, 1, 2, 'Bitti', 'BO3', '2025-12-21', '2025-12-21'),
(1, 2, 3, 'Bitti', 'BO3', '2025-12-22', '2025-12-22'),
(1, 1, 3, 'Canli', 'BO3', '2025-12-23', '2025-12-23'),
(1, 4, 5, 'Baslamadi', 'BO3', '2025-12-24', '2025-12-24'),
(1, 2, 5, 'Baslamadi', 'BO1', '2025-12-25', '2025-12-25');

INSERT INTO puan_durumu (turnuva_id, takim_id, oynanan_mac, galibiyet, maglubiyet, puan) VALUES
(1, 1, 1, 1, 0, 3),
(1, 2, 2, 1, 1, 3),
(1, 3, 1, 0, 1, 0);

-- =========================================================
-- 9. BAHİS SİSTEMİ & CÜZDAN
-- =========================================================
INSERT INTO bahis_turleri (ad, kod) VALUES ('Maç Sonucu', 'MS'), ('Toplam Harita', 'MAP_TOTAL');

INSERT INTO mac_bahisleri (mac_id, tur_id, secenek, oran) VALUES
(3, 1, 'SUP Wins', 1.65),
(3, 1, 'FB Wins', 2.10);

INSERT INTO kuponlar (user_id, yatirilan_tutar, toplam_oran, olasi_kazanc, durum) VALUES
(2, 100.00, 1.65, 165.00, 'Bekliyor');

INSERT INTO kupon_detaylari (kupon_id, bahis_id, oynanan_oran) VALUES (1, 1, 1.65);

INSERT INTO cuzdan_hareketleri (user_id, islem_tipi, tutar, aciklama) VALUES
(2, 'Bahis', -100.00, 'Kupon No: 1');