-- =====================================================================
-- HASTANE VERİTABANI – SORU 5: UPDATE SORGULARI
-- VTYS: Microsoft Access (ACE SQL, ANSI-89 uyumlu)
-- =====================================================================

-- Evlenip taşınan hastanın medeni durumunu ve adresini güncelleme (birden çok sütun)
-- @ad: S5_UPDATE_1_Hasta_Adres_Medeni_Durum
UPDATE hasta
SET medeni_durum = 'Evli',
    adres = 'Yıldız Mah. Gül Sok. No:9 D:3, Keçiören/Ankara'
WHERE hasta_tc = '23456789012';

-- Bir muayenenin tarihini DateAdd fonksiyonuyla bir hafta ileri alma
-- @ad: S5_UPDATE_2_Muayene_Bir_Hafta_Ertele
UPDATE muayene
SET muayene_tarihi = DateAdd('d', 7, muayene_tarihi)
WHERE doktor_tc = '21458963254'
  AND hasta_tc = '12345678950'
  AND muayene_tarihi = #2026-11-10#;

-- Kardiyoloji polikliniğindeki tüm doktorların uzmanlık alanı adını güncelleme (alt sorgulu, çok satırlı)
-- @ad: S5_UPDATE_3_Kardiyoloji_Uzmanlik_Alani
UPDATE doktor
SET uzmanlik_alani = 'Kalp ve Damar Hastalıkları'
WHERE poliklinik_no = (SELECT poliklinik_no FROM poliklinik
                       WHERE poliklinik_adi = 'Kardiyoloji');

