-- =====================================================================
-- HASTANE VERİTABANI – SORU 5: DELETE SORGULARI
-- VTYS: Microsoft Access (ACE SQL, ANSI-89 uyumlu)
-- =====================================================================

-- Hastanın kullanılmayan bir telefon numarasını silme
-- @ad: S5_DELETE_1_Hasta_Telefonu_Sil
DELETE FROM hasta_telefon
WHERE hasta_tc = '34567890124' AND telefon_no = '03122223344';

-- Belirli bir tarihten önceki muayene kayıtlarını silme (tarih karşılaştırması)
-- @ad: S5_DELETE_2_Eski_Muayeneleri_Sil
DELETE FROM muayene
WHERE muayene_tarihi < #2026-09-08#;

-- Hiç muayene kaydı olmayan hastaları silme (NOT EXISTS; telefonları ilişki üzerinden art arda silinir)
-- @ad: S5_DELETE_3_Muayene_Olmamis_Hastalari_Sil
DELETE FROM hasta
WHERE NOT EXISTS (SELECT * FROM muayene WHERE muayene.hasta_tc = hasta.hasta_tc);

