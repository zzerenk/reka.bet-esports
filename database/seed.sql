-- =============================================
-- 1. KULLANICILAR (USERS)
-- =============================================
-- ON CONFLICT DO NOTHING: Eğer bu kullanıcı zaten varsa hata verme, pas geç.
INSERT INTO users (kullanici_adi, email, sifre_hash, rol, uyelik_tipi, cuzdan_bakiyesi) VALUES
('admin', 'admin@reka.bet', 'admin_hash_123', 'admin', 'premium', 50000.00),
('moderator_ahmet', 'mod@reka.bet', 'mod_hash_123', 'moderator', 'standart', 0.00),
('zengin_uye', 'vip@gmail.com', 'user_hash_123', 'user', 'vip', 15000.00),
('gariban_uye', 'user@gmail.com', 'user_hash_123', 'user', 'standart', 50.00)
ON CONFLICT (kullanici_adi) DO NOTHING;

-- Para yatırma geçmişi
INSERT INTO cuzdan_hareketleri (user_id, islem_tipi, tutar, aciklama) VALUES
(3, 'Yatirma', 15000.00, 'Kredi Kartı ile yükleme'),
(4, 'Yatirma', 100.00, 'Havale ile yükleme'),
(4, 'Bahis_Yatirma', -50.00, 'Kupon ödemesi');

-- =============================================
-- 2. OYUNLAR VE LİGLER
-- =============================================
INSERT INTO oyunlar (oyun_id, isim, slug, guncel_versiyon) VALUES
(1, 'League of Legends', 'lol', '14.2'),
(2, 'Valorant', 'valorant', '8.0'),
(3, 'CS2', 'csgo', 'Release')
ON CONFLICT (oyun_id) DO NOTHING;

INSERT INTO ligler (lig_id, oyun_id, isim, slug, logo_url) VALUES
(10, 1, 'LEC', 'lec', 'https://cdn.pandascore.co/images/league/image/4132/LEC_2023.png'),
(11, 1, 'LCK', 'lck', 'https://cdn.pandascore.co/images/league/image/293/LCK_2023.png'),
(20, 2, 'VCT EMEA', 'vct-emea', 'https://cdn.pandascore.co/images/league/image/4854/VCT_EMEA_2024.png')
ON CONFLICT (lig_id) DO NOTHING;

-- =============================================
-- 3. SEZON VE TURNUVALAR
-- =============================================
INSERT INTO seriler (seri_id, lig_id, yil, sezon, baslangic_tarihi, bitis_tarihi) VALUES
(100, 10, 2025, 'Winter Split', '2025-01-10', '2025-02-20'),
(101, 11, 2025, 'Spring Split', '2025-01-15', '2025-04-10')
ON CONFLICT (seri_id) DO NOTHING;

INSERT INTO turnuvalar (turnuva_id, seri_id, isim, canli_mi) VALUES
(1000, 100, 'Regular Season', TRUE),
(1001, 101, 'Group Stage', FALSE)
ON CONFLICT (turnuva_id) DO NOTHING;

-- =============================================
-- 4. TAKIMLAR
-- =============================================
INSERT INTO takimlar (takim_id, isim, kisaltma, slug, logo_url) VALUES
(50, 'G2 Esports', 'G2', 'g2-esports', 'https://cdn.pandascore.co/images/team/image/3983/G2_Esports_2020.png'),
(51, 'Fnatic', 'FNC', 'fnatic', 'https://cdn.pandascore.co/images/team/image/3984/Fnatic_2020.png'),
(52, 'T1', 'T1', 't1', 'https://cdn.pandascore.co/images/team/image/126061/t1_2022.png'),
(53, 'Gen.G', 'GEN', 'geng', 'https://cdn.pandascore.co/images/team/image/126060/geng_2020.png')
ON CONFLICT (takim_id) DO NOTHING;

INSERT INTO turnuva_takimlari (turnuva_id, takim_id) VALUES
(1000, 50), (1000, 51),
(1001, 52), (1001, 53)
ON CONFLICT DO NOTHING;

-- =============================================
-- 5. OYUNCULAR VE TRANSFER
-- =============================================
INSERT INTO oyuncular (oyuncu_id, suanki_takim_id, suanki_oyun_id, kullanici_adi, ad, soyad, rol, resim_url) VALUES
(501, 50, 1, 'Caps', 'Rasmus', 'Winther', 'Mid', 'https://img.pandascore.co/player/caps.png'),
(502, 50, 1, 'Hans Sama', 'Steven', 'Liv', 'ADC', 'https://img.pandascore.co/player/hans_sama.png'),
(511, 51, 1, 'Humanoid', 'Marek', 'Brázda', 'Mid', 'https://img.pandascore.co/player/humanoid.png'),
(521, 52, 1, 'Faker', 'Lee', 'Sang-hyeok', 'Mid', 'https://img.pandascore.co/player/faker.png'),
(522, 52, 1, 'Gumayusi', 'Lee', 'Min-hyeong', 'ADC', 'https://img.pandascore.co/player/gumayusi.png')
ON CONFLICT (oyuncu_id) DO NOTHING;

INSERT INTO oyuncu_transfer_gecmisi (oyuncu_id, eski_takim_id, yeni_takim_id, transfer_tarihi, aciklama) VALUES
(501, 51, 50, '2018-11-20', 'Transfer - Yüzyılın İhaneti :)');

-- =============================================
-- 6. MAÇLAR
-- =============================================
INSERT INTO maclar (mac_id, turnuva_id, takim1_id, takim2_id, kazanan_takim_id, mac_durumu, format, skor_takim1, skor_takim2, baslangic_tarihi, bitis_tarihi) VALUES
(901, 1001, 52, 53, 52, 'Bitti', 'bo3', 2, 1, NOW() - INTERVAL '2 days', NOW() - INTERVAL '2 days' + INTERVAL '3 hours')
ON CONFLICT (mac_id) DO NOTHING;

INSERT INTO maclar (mac_id, turnuva_id, takim1_id, takim2_id, mac_durumu, format, skor_takim1, skor_takim2, baslangic_tarihi, canli_yayin_url) VALUES
(902, 1000, 50, 51, 'Canli', 'bo1', 0, 0, NOW(), 'https://twitch.tv/lec')
ON CONFLICT (mac_id) DO NOTHING;

INSERT INTO maclar (mac_id, turnuva_id, takim1_id, takim2_id, mac_durumu, format, planlanan_tarih) VALUES
(903, 1000, 50, 52, 'Baslamadi', 'bo5', NOW() + INTERVAL '1 day')
ON CONFLICT (mac_id) DO NOTHING;

-- =============================================
-- 7. İSTATİSTİK VE SKORLAR
-- =============================================
INSERT INTO mac_oyuncu_skorlari (mac_id, oyuncu_id, oynanan_karakter, kill, death, assist, gold_earned) VALUES
(901, 521, 'Azir', 5, 1, 8, 14500),
(901, 522, 'Varus', 8, 2, 4, 16000);

INSERT INTO puan_durumu (turnuva_id, takim_id, oynanan_mac, galibiyet, maglubiyet, puan) VALUES
(1001, 52, 1, 1, 0, 3),
(1001, 53, 1, 0, 1, 0)
ON CONFLICT (turnuva_id, takim_id, grup_adi) DO NOTHING;

-- =============================================
-- 8. BAHİS MARKETİ
-- =============================================
-- Önce Bahis Türleri (Burası önemli, schema.sql'den sildiğin için burada olmalı)
INSERT INTO bahis_turleri (ad, kod) VALUES 
('Maç Sonucu', 'MS'),
('Skor Tahmini', 'SKOR'),
('Oyuncu Toplam Kill', 'O_KILL'),
('Oyuncu Toplam Death', 'O_DEATH'),
('Oyuncu KDA', 'O_KDA')
ON CONFLICT (kod) DO NOTHING;

INSERT INTO mac_bahisleri (mac_id, tur_id, secenek, oran, durum) 
SELECT 902, tur_id, 'MS 1', 1.65, 'Acik' FROM bahis_turleri WHERE kod = 'MS'
UNION ALL
SELECT 902, tur_id, 'MS 2', 2.10, 'Acik' FROM bahis_turleri WHERE kod = 'MS';

INSERT INTO mac_bahisleri (mac_id, tur_id, oyuncu_id, secenek, oran, barem, durum)
SELECT 903, tur_id, 521, 'Üst', 1.85, 3.5, 'Acik' FROM bahis_turleri WHERE kod = 'O_KILL'
UNION ALL
SELECT 903, tur_id, 521, 'Alt', 1.85, 3.5, 'Acik' FROM bahis_turleri WHERE kod = 'O_KILL';

-- =============================================
-- 9. KUPON
-- =============================================
INSERT INTO kuponlar (user_id, yatirilan_tutar, toplam_oran, olasi_kazanc, durum) VALUES
(4, 50.00, 1.85, 92.50, 'Bekliyor');

-- Bahis ID'yi dinamik alalım ki hata vermesin
INSERT INTO kupon_detaylari (kupon_id, bahis_id, oynanan_oran)
SELECT 1, bahis_id, 1.85 FROM mac_bahisleri WHERE mac_id = 903 LIMIT 1;