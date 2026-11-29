-- =====================================================================
-- HASTANE VERİTABANI – SORU 4: TABLOLARIN OLUŞTURULMASI (CREATE)
-- VTYS: Microsoft Access (ACE SQL, ANSI-89 uyumlu)
-- =====================================================================

-- @ad: S4_01_CREATE_poliklinik
CREATE TABLE poliklinik (
    poliklinik_no   INTEGER    NOT NULL,
    poliklinik_adi  TEXT(60)   NOT NULL,
    CONSTRAINT pk_poliklinik PRIMARY KEY (poliklinik_no),
    CONSTRAINT uq_poliklinik_adi UNIQUE (poliklinik_adi)
);

-- @ad: S4_02_CREATE_doktor
CREATE TABLE doktor (
    doktor_tc       TEXT(11)   NOT NULL,
    ad              TEXT(40)   NOT NULL,
    soyad           TEXT(40)   NOT NULL,
    uzmanlik_alani  TEXT(60)   NOT NULL,
    poliklinik_no   INTEGER    NOT NULL,
    CONSTRAINT pk_doktor PRIMARY KEY (doktor_tc),
    CONSTRAINT fk_doktor_poliklinik FOREIGN KEY (poliklinik_no)
        REFERENCES poliklinik (poliklinik_no)
);

-- @ad: S4_03_CREATE_hasta
CREATE TABLE hasta (
    hasta_tc      TEXT(11)    NOT NULL,
    ad            TEXT(40)    NOT NULL,
    soyad         TEXT(40)    NOT NULL,
    cinsiyet      TEXT(1)     NOT NULL,
    dogum_tarihi  DATETIME    NOT NULL,
    medeni_durum  TEXT(10)    NOT NULL,
    kan_grubu     TEXT(6)     NOT NULL,
    adres         TEXT(250)   NOT NULL,
    CONSTRAINT pk_hasta PRIMARY KEY (hasta_tc)
);

-- @ad: S4_04_CREATE_hasta_telefon
CREATE TABLE hasta_telefon (
    hasta_tc    TEXT(11)  NOT NULL,
    telefon_no  TEXT(11)  NOT NULL,
    CONSTRAINT pk_hasta_telefon PRIMARY KEY (hasta_tc, telefon_no),
    CONSTRAINT fk_hasta_telefon_hasta FOREIGN KEY (hasta_tc)
        REFERENCES hasta (hasta_tc)
);

-- @ad: S4_05_CREATE_muayene
CREATE TABLE muayene (
    muayene_no      AUTOINCREMENT  NOT NULL,
    doktor_tc       TEXT(11)       NOT NULL,
    hasta_tc        TEXT(11)       NOT NULL,
    muayene_tarihi  DATETIME       NOT NULL,
    muayene_saati   DATETIME       NOT NULL,
    tani            TEXT(250)      NOT NULL,
    recete          LONGTEXT,
    CONSTRAINT pk_muayene PRIMARY KEY (muayene_no),
    CONSTRAINT uq_muayene_doktor_zaman UNIQUE (doktor_tc, muayene_tarihi, muayene_saati),
    CONSTRAINT uq_muayene_hasta_zaman UNIQUE (hasta_tc, muayene_tarihi, muayene_saati),
    CONSTRAINT fk_muayene_doktor FOREIGN KEY (doktor_tc)
        REFERENCES doktor (doktor_tc),
    CONSTRAINT fk_muayene_hasta FOREIGN KEY (hasta_tc)
        REFERENCES hasta (hasta_tc)
);

-- @ad: S4_06_INDEX_muayene_tarih
CREATE INDEX ix_muayene_tarih ON muayene (muayene_tarihi);

