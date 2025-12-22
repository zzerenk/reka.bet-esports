-- =========================================================
-- REKA.BET FINAL MASTER SEED DATA (Sequence Updated)
-- =========================================================

-- 1. KULLANICILAR (USERS)
INSERT INTO users (user_id, kullanici_adi, email, sifre_hash, rol, uyelik_tipi, cuzdan_bakiyesi) VALUES
(1, 'admin', 'admin@reka.bet', 'admin123', 'admin', 'premium', 100000.00),
(2, 'moderator_ahmet', 'mod@reka.bet', 'mod123', 'moderator', 'standart', 0.00),
(3, 'zengin_uye', 'vip@gmail.com', 'user123', 'user', 'vip', 50000.00),
(4, 'gariban_uye', 'user@gmail.com', 'user123', 'user', 'standart', 100.00),
(5, 'yeni_uye', 'new@gmail.com', 'user123', 'user', 'standart', 0.00)
ON CONFLICT (user_id) DO NOTHING;

-- 2. OYUNLAR VE LİGLER
INSERT INTO oyunlar (oyun_id, isim, slug, guncel_versiyon) VALUES
(1, 'League of Legends', 'lol', '14.3'),
(2, 'Valorant', 'valorant', '8.02'),
(3, 'Counter-Strike 2', 'cs2', 'Latest')
ON CONFLICT (oyun_id) DO NOTHING;

INSERT INTO ligler (lig_id, oyun_id, isim, slug, logo_url) VALUES
(10, 1, 'LEC (EMEA)', 'lec', 'https://cdn.pandascore.co/images/league/image/4132/LEC_2023.png'),
(11, 1, 'LCK (Korea)', 'lck', 'https://cdn.pandascore.co/images/league/image/293/LCK_2023.png'),
(20, 2, 'VCT EMEA', 'vct-emea', 'https://cdn.pandascore.co/images/league/image/4854/VCT_EMEA_2024.png')
ON CONFLICT (lig_id) DO NOTHING;

-- 3. SERİLER VE TURNUVALAR
INSERT INTO seriler (seri_id, lig_id, yil, sezon, baslangic_tarihi, bitis_tarihi) VALUES
(100, 10, 2025, 'Winter Split', '2025-01-01', '2025-02-28'),
(101, 11, 2025, 'Spring Split', '2025-01-15', '2025-04-15')
ON CONFLICT (seri_id) DO NOTHING;

-- Turnuvalar (Sequence olduğu için manuel ID veriyorsak Conflict yönetmeliyiz)
INSERT INTO turnuvalar (turnuva_id, seri_id, isim, baslangic_tarihi, bitis_tarihi, canli_mi, onay_durumu) VALUES
(1000, 100, 'Regular Season', NOW() - INTERVAL '2 weeks', NOW() + INTERVAL '3 weeks', TRUE, 'Onaylandi'),
(1001, 101, 'Group Stage', NOW() - INTERVAL '5 days', NOW() + INTERVAL '1 month', TRUE, 'Onaylandi'),
(1002, 100, 'Playoffs', NOW() + INTERVAL '3 weeks', NOW() + INTERVAL '4 weeks', FALSE, 'Onaylandi')
ON CONFLICT (turnuva_id) DO NOTHING;

-- 4. TAKIMLAR
INSERT INTO takimlar (takim_id, isim, kisaltma, logo_url, slug, onay_durumu) VALUES
(50, 'G2 Esports', 'G2', 'https://cdn.pandascore.co/images/team/image/3983/G2_Esports_2020.png', 'g2', 'Onaylandi'),
(51, 'Fnatic', 'FNC', 'https://cdn.pandascore.co/images/team/image/3984/Fnatic_2020.png', 'fnc', 'Onaylandi'),
(52, 'T1', 'T1', 'https://cdn.pandascore.co/images/team/image/126061/t1_2022.png', 't1', 'Onaylandi'),
(53, 'Gen.G', 'GEN', 'https://cdn.pandascore.co/images/team/image/126060/geng_2020.png', 'geng', 'Onaylandi'),
(54, 'Team Heretics', 'TH', 'https://cdn.pandascore.co/images/team/image/126581/team_heretics_2022.png', 'th', 'Onaylandi'),
(55, 'Karmine Corp', 'KC', 'https://cdn.pandascore.co/images/team/image/126580/karmine_corp_2021.png', 'kc', 'Onaylandi')
ON CONFLICT (takim_id) DO NOTHING;

INSERT INTO turnuva_takimlari (turnuva_id, takim_id) VALUES
(1000, 50), (1000, 51), (1000, 54), (1000, 55),
(1001, 52), (1001, 53)
ON CONFLICT DO NOTHING;

-- 5. OYUNCULAR
INSERT INTO oyuncular (oyuncu_id, suanki_takim_id, suanki_oyun_id, kullanici_adi, ad, soyad, rol, resim_url, onay_durumu) VALUES
(501, 50, 1, 'Caps', 'Rasmus', 'Winther', 'Mid', 'https://img.pandascore.co/player/caps.png', 'Onaylandi'),
(502, 50, 1, 'Hans Sama', 'Steven', 'Liv', 'ADC', 'https://img.pandascore.co/player/hans_sama.png', 'Onaylandi'),
(511, 51, 1, 'Humanoid', 'Marek', 'Brázda', 'Mid', 'https://img.pandascore.co/player/humanoid.png', 'Onaylandi'),
(521, 52, 1, 'Faker', 'Lee', 'Sang-hyeok', 'Mid', 'https://img.pandascore.co/player/faker.png', 'Onaylandi'),
(522, 52, 1, 'Gumayusi', 'Lee', 'Min-hyeong', 'ADC', 'https://img.pandascore.co/player/gumayusi.png', 'Onaylandi')
ON CONFLICT (oyuncu_id) DO NOTHING;

INSERT INTO oyuncu_transfer_gecmisi (oyuncu_id, eski_takim_id, yeni_takim_id, transfer_tarihi, aciklama) VALUES
(501, 51, 50, '2018-11-20', 'Transfer - Yüzyılın İhaneti :)');

-- 6. MAÇLAR
-- Bitmiş
INSERT INTO maclar (mac_id, turnuva_id, takim1_id, takim2_id, kazanan_takim_id, mac_durumu, onay_durumu, format, skor_takim1, skor_takim2, planlanan_tarih, baslangic_tarihi, bitis_tarihi) VALUES
(901, 1000, 50, 51, 50, 'Bitti', 'Onaylandi', 'bo1', 1, 0, NOW() - INTERVAL '3 days', NOW() - INTERVAL '3 days', NOW() - INTERVAL '3 days' + INTERVAL '40 minutes'),
(902, 1000, 54, 55, 54, 'Bitti', 'Onaylandi', 'bo1', 1, 0, NOW() - INTERVAL '3 days', NOW() - INTERVAL '3 days', NOW() - INTERVAL '3 days' + INTERVAL '45 minutes'),
(903, 1001, 52, 53, 53, 'Bitti', 'Onaylandi', 'bo3', 1, 2, NOW() - INTERVAL '2 days', NOW() - INTERVAL '2 days', NOW() - INTERVAL '2 days' + INTERVAL '3 hours');

-- Canlı
INSERT INTO maclar (mac_id, turnuva_id, takim1_id, takim2_id, mac_durumu, onay_durumu, format, skor_takim1, skor_takim2, planlanan_tarih, baslangic_tarihi, canli_yayin_url) VALUES
(904, 1000, 51, 54, 'Canli', 'Onaylandi', 'bo1', 12, 8, NOW(), NOW(), 'https://twitch.tv/lec');

-- Yaklaşan
INSERT INTO maclar (mac_id, turnuva_id, takim1_id, takim2_id, mac_durumu, onay_durumu, format, planlanan_tarih, baslangic_tarihi) VALUES
(905, 1000, 50, 55, 'Baslamadi', 'Onaylandi', 'bo1', NOW() + INTERVAL '1 day', NOW() + INTERVAL '1 day'),
(906, 1001, 52, 53, 'Baslamadi', 'Onaylandi', 'bo3', NOW() + INTERVAL '2 days', NOW() + INTERVAL '2 days');

-- Onay Bekleyen (Moderatör)
INSERT INTO maclar (mac_id, turnuva_id, takim1_id, takim2_id, mac_durumu, onay_durumu, format, planlanan_tarih, baslangic_tarihi) VALUES
(999, 1000, 51, 55, 'Baslamadi', 'Beklemede', 'bo1', NOW() + INTERVAL '5 days', NOW() + INTERVAL '5 days');

-- 7. İSTATİSTİK
INSERT INTO mac_oyuncu_skorlari (mac_id, oyuncu_id, oynanan_karakter, kill, death, assist, gold_earned) VALUES
(901, 501, 'Ahri', 5, 0, 10, 14000), 
(903, 521, 'Azir', 3, 2, 5, 12500);

INSERT INTO puan_durumu (turnuva_id, takim_id, oynanan_mac, galibiyet, maglubiyet, puan, averaj) VALUES
(1000, 50, 1, 1, 0, 3, 1),
(1000, 51, 1, 0, 1, 0, -1),
(1000, 54, 1, 1, 0, 3, 1),
(1000, 55, 1, 0, 1, 0, -1),
(1001, 53, 1, 1, 0, 3, 1),
(1001, 52, 1, 0, 1, 0, -1)
ON CONFLICT (turnuva_id, takim_id, grup_adi) DO NOTHING;

-- 8. BAHİS MARKETİ
INSERT INTO bahis_turleri (ad, kod) VALUES 
('Maç Sonucu', 'MS'),
('Skor Tahmini', 'SKOR'),
('Alt/Üst 2.5 Harita', 'AU_25'),
('Oyuncu Toplam Kill', 'O_KILL')
ON CONFLICT (kod) DO NOTHING;

INSERT INTO mac_bahisleri (mac_id, tur_id, secenek, oran, durum) 
SELECT 905, tur_id, 'MS 1 (G2)', 1.35, 'Acik' FROM bahis_turleri WHERE kod = 'MS'
UNION ALL
SELECT 905, tur_id, 'MS 2 (KC)', 3.10, 'Acik' FROM bahis_turleri WHERE kod = 'MS';

INSERT INTO mac_bahisleri (mac_id, tur_id, secenek, oran, durum) 
SELECT 906, tur_id, 'MS 1 (T1)', 1.85, 'Acik' FROM bahis_turleri WHERE kod = 'MS'
UNION ALL
SELECT 906, tur_id, 'MS 2 (GenG)', 1.85, 'Acik' FROM bahis_turleri WHERE kod = 'MS';

-- 9. KUPON VE CÜZDAN
INSERT INTO cuzdan_hareketleri (user_id, islem_tipi, tutar, aciklama, tarih) VALUES
(3, 'Yatirma', 50000.00, 'Kredi Kartı Yükleme', NOW() - INTERVAL '1 month'),
(4, 'Yatirma', 200.00, 'Havale', NOW() - INTERVAL '1 week'),
(4, 'Bahis_Yatirma', -50.00, 'Kupon #1 ödemesi', NOW());

INSERT INTO kuponlar (kupon_id, user_id, yatirilan_tutar, toplam_oran, olasi_kazanc, durum, oynanma_tarihi) VALUES
(1, 4, 50.00, 3.10, 155.00, 'Bekliyor', NOW())
ON CONFLICT (kupon_id) DO NOTHING;

INSERT INTO kupon_detaylari (kupon_id, bahis_id, oynanan_oran, sonuc)
SELECT 1, bahis_id, 3.10, 'Bekliyor' FROM mac_bahisleri WHERE mac_id = 905 AND secenek = 'MS 2 (KC)' LIMIT 1;

-- =========================================================
-- 10. KRİTİK ADIM: SERIAL SEQUENCE SIFIRLAMA (YENİ EKLENDİ)
-- =========================================================
-- Manuel olarak 1000 gibi yüksek ID'ler verdiğimiz için,
-- PostgreSQL'in otomatik sayacını (sequence) en son kullanılan ID'ye çekiyoruz.
-- Aksi takdirde yeni kayıt eklerken "ID 1 already exists" hatası alırız.

SELECT setval(pg_get_serial_sequence('users', 'user_id'), (SELECT MAX(user_id) FROM users));
SELECT setval(pg_get_serial_sequence('turnuvalar', 'turnuva_id'), (SELECT MAX(turnuva_id) FROM turnuvalar));
SELECT setval(pg_get_serial_sequence('takimlar', 'takim_id'), (SELECT MAX(takim_id) FROM takimlar));
SELECT setval(pg_get_serial_sequence('oyuncular', 'oyuncu_id'), (SELECT MAX(oyuncu_id) FROM oyuncular));
SELECT setval(pg_get_serial_sequence('maclar', 'mac_id'), (SELECT MAX(mac_id) FROM maclar));
SELECT setval(pg_get_serial_sequence('kuponlar', 'kupon_id'), (SELECT MAX(kupon_id) FROM kuponlar));