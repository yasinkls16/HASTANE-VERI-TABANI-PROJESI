-- =====================================================================
-- HASTANE VERİTABANI – SORU 4: ÖRNEK VERİLERİN EKLENMESİ (INSERT)
-- VTYS: Microsoft Access (ACE SQL, ANSI-89 uyumlu)
-- =====================================================================

-- Not: Tüm kişiler, T.C. kimlik numaraları ve telefonlar kurgusaldır.
-- Access tek seferde tek INSERT çalıştırır; her satır ayrı bir komuttur.

-- ------------------------------ POLIKLINIK (7 kayıt)
INSERT INTO poliklinik (poliklinik_no, poliklinik_adi) VALUES (1, 'Dahiliye');
INSERT INTO poliklinik (poliklinik_no, poliklinik_adi) VALUES (2, 'Kardiyoloji');
INSERT INTO poliklinik (poliklinik_no, poliklinik_adi) VALUES (3, 'Ortopedi ve Travmatoloji');
INSERT INTO poliklinik (poliklinik_no, poliklinik_adi) VALUES (4, 'Göz Hastalıkları');
INSERT INTO poliklinik (poliklinik_no, poliklinik_adi) VALUES (5, 'Kulak Burun Boğaz');
INSERT INTO poliklinik (poliklinik_no, poliklinik_adi) VALUES (6, 'Nöroloji');
INSERT INTO poliklinik (poliklinik_no, poliklinik_adi) VALUES (7, 'Dermatoloji');

-- ------------------------------ DOKTOR (8 kayıt)
INSERT INTO doktor (doktor_tc, ad, soyad, uzmanlik_alani, poliklinik_no) VALUES ('21458963254', 'Ahmet', 'Yılmaz', 'İç Hastalıkları', 1);
INSERT INTO doktor (doktor_tc, ad, soyad, uzmanlik_alani, poliklinik_no) VALUES ('32569874125', 'Elif', 'Kaya', 'İç Hastalıkları', 1);
INSERT INTO doktor (doktor_tc, ad, soyad, uzmanlik_alani, poliklinik_no) VALUES ('45871236984', 'Mehmet', 'Demir', 'Kardiyoloji', 2);
INSERT INTO doktor (doktor_tc, ad, soyad, uzmanlik_alani, poliklinik_no) VALUES ('51236987456', 'Zeynep', 'Şahin', 'Kardiyoloji', 2);
INSERT INTO doktor (doktor_tc, ad, soyad, uzmanlik_alani, poliklinik_no) VALUES ('62014587963', 'Mustafa', 'Çelik', 'Ortopedi ve Travmatoloji', 3);
INSERT INTO doktor (doktor_tc, ad, soyad, uzmanlik_alani, poliklinik_no) VALUES ('73365214789', 'Ayşe', 'Öztürk', 'Göz Hastalıkları', 4);
INSERT INTO doktor (doktor_tc, ad, soyad, uzmanlik_alani, poliklinik_no) VALUES ('84512369875', 'Emre', 'Arslan', 'Kulak Burun Boğaz Hastalıkları', 5);
INSERT INTO doktor (doktor_tc, ad, soyad, uzmanlik_alani, poliklinik_no) VALUES ('95687412365', 'Selin', 'Doğan', 'Nöroloji', 6);

-- ------------------------------ HASTA (10 kayıt)
INSERT INTO hasta (hasta_tc, ad, soyad, cinsiyet, dogum_tarihi, medeni_durum, kan_grubu, adres) VALUES ('12345678950', 'Ali', 'Korkmaz', 'E', #1985-03-14#, 'Evli', 'A Rh+', 'Atatürk Mah. Cumhuriyet Cad. No:12 D:4, Çankaya/Ankara');
INSERT INTO hasta (hasta_tc, ad, soyad, cinsiyet, dogum_tarihi, medeni_durum, kan_grubu, adres) VALUES ('23456789012', 'Fatma', 'Aydın', 'K', #1992-07-22#, 'Bekar', '0 Rh+', 'Yıldız Mah. Gül Sok. No:5, Keçiören/Ankara');
INSERT INTO hasta (hasta_tc, ad, soyad, cinsiyet, dogum_tarihi, medeni_durum, kan_grubu, adres) VALUES ('34567890124', 'Hasan', 'Polat', 'E', #1978-11-05#, 'Evli', 'B Rh-', 'Bahçelievler Mah. 7. Cad. No:48 D:9, Çankaya/Ankara');
INSERT INTO hasta (hasta_tc, ad, soyad, cinsiyet, dogum_tarihi, medeni_durum, kan_grubu, adres) VALUES ('45678901236', 'Merve', 'Güneş', 'K', #2001-01-30#, 'Bekar', 'AB Rh+', 'Kültür Mah. Lale Sok. No:3 D:2, Yenimahalle/Ankara');
INSERT INTO hasta (hasta_tc, ad, soyad, cinsiyet, dogum_tarihi, medeni_durum, kan_grubu, adres) VALUES ('56789012348', 'İbrahim', 'Kurt', 'E', #1965-09-18#, 'Dul', 'A Rh-', 'Fatih Mah. Çınar Cad. No:27, Mamak/Ankara');
INSERT INTO hasta (hasta_tc, ad, soyad, cinsiyet, dogum_tarihi, medeni_durum, kan_grubu, adres) VALUES ('67890123450', 'Büşra', 'Aksoy', 'K', #1998-05-09#, 'Bekar', '0 Rh-', 'Şehitler Mah. Menekşe Sok. No:14 D:6, Etimesgut/Ankara');
INSERT INTO hasta (hasta_tc, ad, soyad, cinsiyet, dogum_tarihi, medeni_durum, kan_grubu, adres) VALUES ('78901234562', 'Osman', 'Erdoğan', 'E', #1954-12-25#, 'Evli', 'B Rh+', 'Karşıyaka Mah. İstiklal Cad. No:101, Altındağ/Ankara');
INSERT INTO hasta (hasta_tc, ad, soyad, cinsiyet, dogum_tarihi, medeni_durum, kan_grubu, adres) VALUES ('89012345674', 'Esra', 'Yıldız', 'K', #1989-04-17#, 'Boşanmış', 'A Rh+', 'Güzeltepe Mah. Papatya Sok. No:8 D:1, Sincan/Ankara');
INSERT INTO hasta (hasta_tc, ad, soyad, cinsiyet, dogum_tarihi, medeni_durum, kan_grubu, adres) VALUES ('90123456786', 'Kemal', 'Özkan', 'E', #2010-08-03#, 'Bekar', 'AB Rh-', 'Yeşiltepe Mah. Okul Cad. No:19 D:3, Pursaklar/Ankara');
INSERT INTO hasta (hasta_tc, ad, soyad, cinsiyet, dogum_tarihi, medeni_durum, kan_grubu, adres) VALUES ('10987654328', 'Derya', 'Çakır', 'K', #1973-02-11#, 'Evli', '0 Rh+', 'Esentepe Mah. Zambak Sok. No:22, Gölbaşı/Ankara');

-- ------------------------------ HASTA_TELEFON (15 kayıt)
INSERT INTO hasta_telefon (hasta_tc, telefon_no) VALUES ('12345678950', '05321112233');
INSERT INTO hasta_telefon (hasta_tc, telefon_no) VALUES ('12345678950', '03124445566');
INSERT INTO hasta_telefon (hasta_tc, telefon_no) VALUES ('23456789012', '05423334455');
INSERT INTO hasta_telefon (hasta_tc, telefon_no) VALUES ('34567890124', '05055556677');
INSERT INTO hasta_telefon (hasta_tc, telefon_no) VALUES ('34567890124', '05367778899');
INSERT INTO hasta_telefon (hasta_tc, telefon_no) VALUES ('34567890124', '03122223344');
INSERT INTO hasta_telefon (hasta_tc, telefon_no) VALUES ('45678901236', '05519990011');
INSERT INTO hasta_telefon (hasta_tc, telefon_no) VALUES ('56789012348', '05332221100');
INSERT INTO hasta_telefon (hasta_tc, telefon_no) VALUES ('56789012348', '03126667788');
INSERT INTO hasta_telefon (hasta_tc, telefon_no) VALUES ('67890123450', '05448889900');
INSERT INTO hasta_telefon (hasta_tc, telefon_no) VALUES ('78901234562', '03123332211');
INSERT INTO hasta_telefon (hasta_tc, telefon_no) VALUES ('89012345674', '05061234567');
INSERT INTO hasta_telefon (hasta_tc, telefon_no) VALUES ('89012345674', '05359876543');
INSERT INTO hasta_telefon (hasta_tc, telefon_no) VALUES ('90123456786', '05427654321');
INSERT INTO hasta_telefon (hasta_tc, telefon_no) VALUES ('10987654328', '05304443322');

-- ------------------------------ MUAYENE (15 kayıt)
INSERT INTO muayene (doktor_tc, hasta_tc, muayene_tarihi, muayene_saati, tani, recete) VALUES ('21458963254', '12345678950', #2026-09-07#, #09:00:00#, 'Akut üst solunum yolu enfeksiyonu', 'Parasetamol 500 mg 3x1, bol sıvı tüketimi');
INSERT INTO muayene (doktor_tc, hasta_tc, muayene_tarihi, muayene_saati, tani, recete) VALUES ('21458963254', '56789012348', #2026-09-07#, #09:30:00#, 'Tip 2 diyabet kontrolü', 'Metformin 1000 mg 2x1');
INSERT INTO muayene (doktor_tc, hasta_tc, muayene_tarihi, muayene_saati, tani, recete) VALUES ('45871236984', '78901234562', #2026-09-10#, #10:15:00#, 'Esansiyel hipertansiyon', 'Ramipril 5 mg 1x1');
INSERT INTO muayene (doktor_tc, hasta_tc, muayene_tarihi, muayene_saati, tani, recete) VALUES ('62014587963', '34567890124', #2026-09-15#, #14:00:00#, 'Lomber disk hernisi', 'Naproksen 500 mg 2x1, fizik tedavi sevki');
INSERT INTO muayene (doktor_tc, hasta_tc, muayene_tarihi, muayene_saati, tani, recete) VALUES ('73365214789', '45678901236', #2026-09-21#, #11:00:00#, 'Miyopi', 'Gözlük reçetesi: sağ -1.50, sol -1.75');
INSERT INTO muayene (doktor_tc, hasta_tc, muayene_tarihi, muayene_saati, tani, recete) VALUES ('84512369875', '90123456786', #2026-09-28#, #15:30:00#, 'Akut tonsillit', 'Amoksisilin-klavulanat 625 mg 2x1');
INSERT INTO muayene (doktor_tc, hasta_tc, muayene_tarihi, muayene_saati, tani, recete) VALUES ('32569874125', '23456789012', #2026-10-05#, #09:45:00#, 'Demir eksikliği anemisi', 'Demir (II) sülfat 80 mg 1x1');
INSERT INTO muayene (doktor_tc, hasta_tc, muayene_tarihi, muayene_saati, tani, recete) VALUES ('95687412365', '89012345674', #2026-10-08#, #13:15:00#, 'Migren', 'Sumatriptan 50 mg (atak sırasında)');
INSERT INTO muayene (doktor_tc, hasta_tc, muayene_tarihi, muayene_saati, tani, recete) VALUES ('51236987456', '56789012348', #2026-10-12#, #10:00:00#, 'Koroner arter hastalığı şüphesi', NULL);
INSERT INTO muayene (doktor_tc, hasta_tc, muayene_tarihi, muayene_saati, tani, recete) VALUES ('45871236984', '78901234562', #2026-10-13#, #10:30:00#, 'Hipertansiyon kontrolü', 'Ramipril 10 mg 1x1');
INSERT INTO muayene (doktor_tc, hasta_tc, muayene_tarihi, muayene_saati, tani, recete) VALUES ('21458963254', '67890123450', #2026-10-20#, #11:30:00#, 'Gastrit', 'Pantoprazol 40 mg 1x1');
INSERT INTO muayene (doktor_tc, hasta_tc, muayene_tarihi, muayene_saati, tani, recete) VALUES ('62014587963', '12345678950', #2026-10-27#, #16:00:00#, 'Ayak bileği burkulması', 'Elastik bandaj, buz uygulaması, ibuprofen 400 mg 3x1');
INSERT INTO muayene (doktor_tc, hasta_tc, muayene_tarihi, muayene_saati, tani, recete) VALUES ('73365214789', '78901234562', #2026-11-03#, #09:15:00#, 'Senil katarakt', NULL);
INSERT INTO muayene (doktor_tc, hasta_tc, muayene_tarihi, muayene_saati, tani, recete) VALUES ('32569874125', '34567890124', #2026-11-05#, #14:45:00#, 'Hiperlipidemi', 'Atorvastatin 20 mg 1x1');
INSERT INTO muayene (doktor_tc, hasta_tc, muayene_tarihi, muayene_saati, tani, recete) VALUES ('21458963254', '12345678950', #2026-11-10#, #09:00:00#, 'Mevsimsel grip', 'Oseltamivir 75 mg 2x1, istirahat');

-- ------------------------------ SUNUM İÇİN KAYITLI INSERT SORGULARI
-- (Yukarıdaki veride bulunmayan yeni kayıtlar; .accdb içinde sırayla çalıştırılabilir.)
-- @ad: S4_07_INSERT_poliklinik_yeni
-- @kurulumda_calistirma
INSERT INTO poliklinik (poliklinik_no, poliklinik_adi) VALUES (8, 'Fiziksel Tıp ve Rehabilitasyon');

-- @ad: S4_08_INSERT_doktor_yeni
-- @kurulumda_calistirma
INSERT INTO doktor (doktor_tc, ad, soyad, uzmanlik_alani, poliklinik_no) VALUES ('19283746501', 'Burak', 'Aslan', 'Fiziksel Tıp ve Rehabilitasyon', 8);

-- @ad: S4_09_INSERT_hasta_yeni
-- @kurulumda_calistirma
INSERT INTO hasta (hasta_tc, ad, soyad, cinsiyet, dogum_tarihi, medeni_durum, kan_grubu, adres) VALUES ('11223344556', 'Ceren', 'Tekin', 'K', #1995-06-12#, 'Evli', 'B Rh+', 'Mimar Sinan Mah. Nilüfer Cad. No:7, Nilüfer/Bursa');

-- @ad: S4_10_INSERT_hasta_telefon_yeni
-- @kurulumda_calistirma
INSERT INTO hasta_telefon (hasta_tc, telefon_no) VALUES ('11223344556', '05301234567');

-- @ad: S4_11_INSERT_muayene_yeni
-- @kurulumda_calistirma
INSERT INTO muayene (doktor_tc, hasta_tc, muayene_tarihi, muayene_saati, tani, recete) VALUES ('19283746501', '11223344556', #2026-11-24#, #10:00:00#, 'Bel ağrısı (mekanik)', 'Fizik tedavi programı, 10 seans');

