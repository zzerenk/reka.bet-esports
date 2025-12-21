-- Oyunları Ekle
INSERT INTO oyunlar (slug, isim, tur) VALUES 
('league-of-legends', 'League of Legends', 'MOBA'),
('valorant', 'Valorant', 'FPS'),
('counter-strike-2', 'Counter Strike 2', 'FPS');

-- Takımları Ekle
INSERT INTO takimlar (isim, kisaltma, uyruk) VALUES 
('T1', 'T1', 'South Korea'),
('G2 Esports', 'G2', 'Europe'),
('Eternal Fire', 'EF', 'Turkey'),
('FUT Esports', 'FUT', 'Turkey');

-- Oyuncuları Ekle
INSERT INTO oyuncular (nickname, isim, soyisim, uyruk) VALUES 
('Faker', 'Lee', 'Sang-hyeok', 'South Korea'),
('XANTARES', 'İsmailcan', 'Dörtkardeş', 'Turkey'),
('cNed', 'Mehmet Yağız', 'İpek', 'Turkey');

-- Transfer (Oyuncuları Takımlara Bağla)
INSERT INTO transfer_gecmisi (oyuncu_id, takim_id, baslangic_tarihi, rol) VALUES
(1, 1, '2013-01-01', 'Mid Laner'), -- Faker -> T1
(2, 3, '2021-08-01', 'Rifler'),    -- XANTARES -> EF
(3, 4, '2023-01-01', 'Duelist');   -- cNed -> FUT

-- Turnuva Ekle
INSERT INTO turnuvalar (oyun_id, isim, odul_havuzu, baslangic_tarihi) VALUES
(1, 'Worlds 2024', 2250000.00, '2024-10-01'),
(3, 'PGL Major Copenhagen', 1250000.00, '2024-03-17');

-- Maç Ekle (EF vs G2)
INSERT INTO maclar (turnuva_id, takim1_id, takim2_id, baslangic_zamani, mac_format) VALUES
(2, 3, 2, '2024-03-20 18:00:00', 'BO3');

-- Admin Kullanıcısı Ekle
INSERT INTO users (username, password_hash, role) VALUES 
('reka_admin', 'admin123', 'Admin');