-- =====================================================================
-- HASTANE VERİTABANI – SORU 5: SELECT SORGULARI
-- VTYS: Microsoft Access (ACE SQL, ANSI-89 uyumlu)
-- =====================================================================

-- Doktorların çalıştıkları poliklinikle birlikte listesi (INNER JOIN)
-- @ad: S5_SELECT_1_Doktor_Poliklinik_Listesi
SELECT d.doktor_tc, d.ad, d.soyad, d.uzmanlik_alani, p.poliklinik_adi
FROM doktor AS d INNER JOIN poliklinik AS p ON d.poliklinik_no = p.poliklinik_no
ORDER BY p.poliklinik_adi, d.soyad, d.ad;

-- Her poliklinikteki doktor sayısı – türetilmiş nitelik doktor_sayısı (LEFT JOIN + GROUP BY)
-- @ad: S5_SELECT_2_Poliklinik_Doktor_Sayisi
SELECT p.poliklinik_no, p.poliklinik_adi, Count(d.doktor_tc) AS doktor_sayisi
FROM poliklinik AS p LEFT JOIN doktor AS d ON p.poliklinik_no = d.poliklinik_no
GROUP BY p.poliklinik_no, p.poliklinik_adi
ORDER BY p.poliklinik_no;

-- Hastaların yaşları – türetilmiş nitelik yaş (tarih fonksiyonları)
-- @ad: S5_SELECT_3_Hasta_Yaslari
SELECT hasta_tc, ad, soyad, dogum_tarihi,
       DateDiff('yyyy', dogum_tarihi, Date()) + (Format(dogum_tarihi, 'mmdd') > Format(Date(), 'mmdd')) AS yas
FROM hasta
ORDER BY dogum_tarihi;

-- Kimlik numarası girilen hastanın muayene geçmişi (parametreli sorgu, üç tablolu JOIN)
-- @ad: S5_SELECT_4_Hasta_Muayene_Gecmisi
PARAMETERS [Hasta TC kimlik no:] Text ( 11 );
SELECT m.muayene_tarihi, Format(m.muayene_saati, 'hh:nn') AS saat,
       d.ad & ' ' & d.soyad AS doktor, p.poliklinik_adi, m.tani, m.recete
FROM (muayene AS m INNER JOIN doktor AS d ON m.doktor_tc = d.doktor_tc)
     INNER JOIN poliklinik AS p ON d.poliklinik_no = p.poliklinik_no
WHERE m.hasta_tc = [Hasta TC kimlik no:]
ORDER BY m.muayene_tarihi, m.muayene_saati;

-- Birden fazla telefon numarası olan hastalar (GROUP BY + HAVING)
-- @ad: S5_SELECT_5_Birden_Fazla_Telefonu_Olanlar
SELECT h.hasta_tc, h.ad, h.soyad, Count(t.telefon_no) AS telefon_sayisi
FROM hasta AS h INNER JOIN hasta_telefon AS t ON h.hasta_tc = t.hasta_tc
GROUP BY h.hasta_tc, h.ad, h.soyad
HAVING Count(t.telefon_no) > 1
ORDER BY Count(t.telefon_no) DESC, h.soyad;

-- Hiç muayene olmamış hastalar (NOT EXISTS alt sorgusu)
-- @ad: S5_SELECT_6_Muayene_Olmamis_Hastalar
SELECT h.hasta_tc, h.ad, h.soyad
FROM hasta AS h
WHERE NOT EXISTS (SELECT * FROM muayene AS m WHERE m.hasta_tc = h.hasta_tc);

