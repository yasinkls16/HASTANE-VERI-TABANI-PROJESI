# 🏥 Hastane Veritabanı — VTYS Dönem Projesi

![VTYS](https://img.shields.io/badge/VTYS-Microsoft%20Access%20(.accdb)-A4373A?logo=microsoftaccess&logoColor=white)
![SQL](https://img.shields.io/badge/SQL-ACE%20%2F%20ANSI--89-336791)
![Arayüz](https://img.shields.io/badge/Aray%C3%BCz-C%23%20WinForms-512BD4?logo=dotnet&logoColor=white)
![.NET](https://img.shields.io/badge/.NET%20Framework-4.x-512BD4)
![Normal form](https://img.shields.io/badge/Normalizasyon-3NF-success)
![Testler](https://img.shields.io/badge/otomatik%20test-29%2F29%20ge%C3%A7ti-brightgreen)

**Proje 13: Hastane** · Bursa Uludağ Üniversitesi · Bilgisayar Mühendisliği · *Veri Tabanı Yönetim Sistemleri*

Bir devlet hastanesindeki poliklinik, doktor, hasta ve muayene süreçlerini modelleyen ilişkisel veritabanı. Proje; kavramsal tasarımdan (E-R) ilişkisel şemaya, normalleştirmeden SQL ile uygulamaya kadar tüm aşamaları kapsar. Bunun yanında veritabanını **tek komutla sıfırdan üreten** bir PowerShell/DAO kurulum hattı ve **parametreli OLE DB erişimi** kullanan bir C# masaüstü arayüzü içerir.

---

## İçindekiler

1. [Senaryo](#1-senaryo)
2. [Öne çıkanlar](#2-öne-çıkanlar)
3. [Klasör yapısı](#3-klasör-yapısı)
4. [Veri modeli](#4-veri-modeli)
5. [Bütünlük kısıtları](#5-bütünlük-kısıtları)
6. [Normalleştirme](#6-normalleştirme)
7. [SQL betikleri ve kayıtlı sorgular](#7-sql-betikleri-ve-kayıtlı-sorgular)
8. [Gereksinimler](#8-gereksinimler)
9. [Veritabanını sıfırdan oluşturma](#9-veritabanını-sıfırdan-oluşturma)
10. [Masaüstü arayüzü](#10-masaüstü-arayüzü-bonus)
11. [Otomatik testler](#11-otomatik-testler)
12. [Tasarım kararları](#12-tasarım-kararları)
13. [Bilinen sınırlamalar](#13-bilinen-sınırlamalar)

---

## 1. Senaryo

> Bir devlet hastanesinde çeşitli poliklinikler bulunur ve her polikliniğin benzersiz bir numarası ve adı vardır. Her poliklinikte o polikliniğe atanmış doktorlar görev yapar. Her doktorun kimlik numarası, adı, soyadı ve uzmanlık alanı kaydedilir. Doktorlar hastaları muayene eder. Her hastanın kimlik numarası, adı, soyadı, cinsiyeti, doğum tarihi, medeni durumu, kan grubu, adresi ve birden fazla telefon numarası vardır. Her muayene için tanı, reçete, tarih ve saat bilgisi kaydedilir.

Senaryodan çıkan modelleme gereksinimleri:

| Gereksinim | Modeldeki karşılığı |
|---|---|
| Her doktor tek bir polikliniğe bağlı | `POLİKLİNİK 1 — N DOKTOR` (doktorda zorunlu FK) |
| Doktor birçok hastayı, hasta birçok doktoru görebilir | `DOKTOR M — N HASTA` → **muayene** ilişki tablosu |
| Muayenenin kendi nitelikleri var (tanı, reçete, tarih, saat) | İlişki nitelikleri muayene tablosuna taşındı |
| Hastanın birden fazla telefonu olabilir | Çok değerli nitelik → **hasta_telefon** tablosu |
| Yaş, doktor sayısı | Türetilmiş nitelik → saklanmaz, sorguyla hesaplanır |

## 2. Öne çıkanlar

- **3NF şema:** 5 tablo, adlandırılmış `PRIMARY KEY` / `UNIQUE` / `FOREIGN KEY` kısıtları ve tarih alanı üzerinde dizin.
- **Gerçek bilgi tutarlılığı:** Tüm FK'lerde *art arda güncelleme*; telefonlarda *art arda silme*; diğer ilişkilerde *kısıtlı silme (RESTRICT)*.
- **CHECK karşılığı alan kuralları:** TC kimlik ve telefon deseni, cinsiyet, kan grubu, medeni durum, gelecekte olmayan doğum tarihi.
- **Çakışma koruması:** Bir doktor ya da hasta aynı tarih ve saatte iki muayeneye yazılamaz (aday anahtarlar `UNIQUE` ile korunur).
- **Tekrar üretilebilir veritabanı:** `hastane.accdb`, `sql/` altındaki düz metin betiklerden tek tıkla yeniden üretilir. Yani kaynak, ikili `.accdb` dosyası değil, SQL betikleridir.
- **23 kayıtlı sorgu:** `.accdb` içinde Access'ten doğrudan çalıştırılabilir (CREATE, INSERT, SELECT, UPDATE, DELETE).
- **C# arayüzü:** Tüm tablolar için CRUD, telefon yönetimi, kayıtlı sorgu çalıştırıcı, özet paneli, Türkçe hata iletileri.
- **29 otomatik test:** Arayüzün kendisini sürerek CRUD akışlarını ve kısıtları doğrular.

## 3. Klasör yapısı

```
VTYS PROJE/
├── hastane.accdb                         # Access veritabanı (tablolar, ilişkiler, veriler, kayıtlı sorgular)
├── Hastane_VTYS_Proje_Raporu.docx        # Proje raporu (6 sorunun tamamı)
├── Hastane Veritabanı – VTYS Proje Sunumu.pptx
├── vtys_proje.txt                        # Ders tarafından verilen senaryo metni
│
├── sql/                                  # Veritabanının "kaynak kodu"
│   ├── 01_create_tablolar.sql            # DDL: 5 tablo + 1 dizin
│   ├── 02_insert_veriler.sql             # 55 örnek kayıt + 5 sunum INSERT'i
│   ├── 03_select_sorgular.sql            # 6 SELECT
│   ├── 04_update_sorgular.sql            # 3 UPDATE
│   └── 05_delete_sorgular.sql            # 3 DELETE
│
├── araclar/
│   ├── veritabanini_olustur.bat          # Çift tıklanabilir başlatıcı
│   └── veritabanini_olustur.ps1          # DAO tabanlı kurulum hattı
│
├── diyagram/
│   ├── er_diyagrami.png / .svg           # Chen gösterimli E-R diyagramı
│   └── iliskisel_sema.png / .svg         # İlişkisel şema diyagramı
│
└── arayuz/                               # Bonus: C# Windows Forms uygulaması
    ├── HastaneYonetim.exe                # Derlenmiş uygulama
    ├── derle.bat                         # csc.exe ile derleme betiği
    ├── hastane.ico
    ├── ekran_goruntuleri/                # 6 ekranın görüntüsü
    └── src/                              # 10 kaynak dosyası (bkz. §10)
```

## 4. Veri modeli

### 4.1 E-R diyagramı

![E-R diyagramı](diyagram/er_diyagrami.png)

### 4.2 İlişkisel şema

```mermaid
erDiagram
    POLIKLINIK ||--|{ DOKTOR : "görev yapar"
    DOKTOR     ||--o{ MUAYENE : "yapar"
    HASTA      ||--o{ MUAYENE : "olur"
    HASTA      ||--o{ HASTA_TELEFON : "sahiptir"

    POLIKLINIK {
        INTEGER  poliklinik_no PK
        TEXT_60  poliklinik_adi UK
    }
    DOKTOR {
        TEXT_11  doktor_tc PK
        TEXT_40  ad
        TEXT_40  soyad
        TEXT_60  uzmanlik_alani
        INTEGER  poliklinik_no FK
    }
    HASTA {
        TEXT_11  hasta_tc PK
        TEXT_40  ad
        TEXT_40  soyad
        TEXT_1   cinsiyet
        DATETIME dogum_tarihi
        TEXT_10  medeni_durum
        TEXT_6   kan_grubu
        TEXT_250 adres
    }
    HASTA_TELEFON {
        TEXT_11  hasta_tc PK, FK
        TEXT_11  telefon_no PK
    }
    MUAYENE {
        AUTOINCREMENT muayene_no PK
        TEXT_11  doktor_tc FK
        TEXT_11  hasta_tc FK
        DATETIME muayene_tarihi
        DATETIME muayene_saati
        TEXT_250 tani
        LONGTEXT recete
    }
```

Kısa gösterim (altı çizili = birincil anahtar, *italik* = yabancı anahtar):

- **poliklinik** (<u>poliklinik_no</u>, poliklinik_adi)
- **doktor** (<u>doktor_tc</u>, ad, soyad, uzmanlik_alani, *poliklinik_no*)
- **hasta** (<u>hasta_tc</u>, ad, soyad, cinsiyet, dogum_tarihi, medeni_durum, kan_grubu, adres)
- **hasta_telefon** (<u>*hasta_tc*, telefon_no</u>)
- **muayene** (<u>muayene_no</u>, *doktor_tc*, *hasta_tc*, muayene_tarihi, muayene_saati, tani, recete)

### 4.3 E-R → ilişkisel dönüşüm özeti

| E-R ögesi | Dönüşüm kuralı | Sonuç |
|---|---|---|
| Güçlü varlıklar (POLİKLİNİK, DOKTOR, HASTA) | Her biri bir tablo, anahtar nitelik PK olur | `poliklinik`, `doktor`, `hasta` |
| 1:N ilişki (POLİKLİNİK–DOKTOR) | "1" tarafının PK'si "N" tarafına FK olarak eklenir | `doktor.poliklinik_no` |
| M:N ilişki (DOKTOR–HASTA) | Ayrı ilişki tablosu; iki tarafın PK'leri FK olur, ilişki nitelikleri buraya taşınır | `muayene` |
| Çok değerli nitelik (telefon) | Sahip varlığın PK'si + nitelikten oluşan bileşik PK'li yeni tablo | `hasta_telefon` |
| Türetilmiş nitelikler (yaş, doktor_sayısı) | Saklanmaz | `S5_SELECT_3`, `S5_SELECT_2` |

### 4.4 Örnek veri

| Tablo | Kayıt |
|---|---:|
| poliklinik | 7 |
| doktor | 8 |
| hasta | 10 |
| hasta_telefon | 15 |
| muayene | 15 |
| **Toplam** | **55** |

> Tüm kişi adları, T.C. kimlik numaraları ve telefon numaraları **kurgusaldır**.

## 5. Bütünlük kısıtları

### 5.1 Anahtar kısıtları

| Kısıt | Tablo | Tanım |
|---|---|---|
| `pk_poliklinik` | poliklinik | `PRIMARY KEY (poliklinik_no)` |
| `uq_poliklinik_adi` | poliklinik | `UNIQUE (poliklinik_adi)`: aynı adda iki poliklinik olamaz |
| `pk_doktor` | doktor | `PRIMARY KEY (doktor_tc)` |
| `pk_hasta` | hasta | `PRIMARY KEY (hasta_tc)` |
| `pk_hasta_telefon` | hasta_telefon | `PRIMARY KEY (hasta_tc, telefon_no)` (bileşik) |
| `pk_muayene` | muayene | `PRIMARY KEY (muayene_no)` (vekil anahtar) |
| `uq_muayene_doktor_zaman` | muayene | `UNIQUE (doktor_tc, muayene_tarihi, muayene_saati)` |
| `uq_muayene_hasta_zaman` | muayene | `UNIQUE (hasta_tc, muayene_tarihi, muayene_saati)` |
| `ix_muayene_tarih` | muayene | Tarihe göre sorgu ve silme için dizin |

### 5.2 Bilgi tutarlılığı (referential integrity)

| İlişki | Ana → Çocuk | ON UPDATE | ON DELETE |
|---|---|---|---|
| `fk_doktor_poliklinik` | poliklinik → doktor | CASCADE | RESTRICT |
| `fk_muayene_doktor` | doktor → muayene | CASCADE | RESTRICT |
| `fk_muayene_hasta` | hasta → muayene | CASCADE | RESTRICT |
| `fk_hasta_telefon_hasta` | hasta → hasta_telefon | CASCADE | **CASCADE** |

Gerekçe: Bir telefon numarasının hastası olmadan anlamı yoktur, bu yüzden hasta silinince telefonları da silinir. Muayene kayıtları ise tıbbi geçmiştir. Bu yüzden muayenesi olan bir doktor ya da hasta, ya da doktoru olan bir poliklinik silinemez.

### 5.3 Alan geçerlilik kuralları (CHECK karşılığı)

| Alan | Kural |
|---|---|
| `poliklinik_no` | `> 0` |
| `doktor_tc`, `hasta_tc` | `Like "[1-9][0-9]…[0-9]"`: 0 ile başlamayan 11 hane |
| `telefon_no` | `Like "0[0-9]…[0-9]"`: 0 ile başlayan 11 hane |
| `cinsiyet` | `In ("E","K")` |
| `dogum_tarihi` | `<= Date()` |
| `medeni_durum` | `In ("Bekar","Evli","Dul","Boşanmış")` |
| `kan_grubu` | `In ("A Rh+","A Rh-","B Rh+","B Rh-","AB Rh+","AB Rh-","0 Rh+","0 Rh-")` |

Her kuralın Türkçe bir *geçerlilik metni* vardır. Sabit değer listeli alanlar Access'te açılan kutu (combo box) olarak görünür ve listeyle sınırlandırılmıştır.

## 6. Normalleştirme

Fonksiyonel bağımlılıklar:

```
poliklinik_no                         → poliklinik_adi
poliklinik_adi                        → poliklinik_no
doktor_tc                             → ad, soyad, uzmanlik_alani, poliklinik_no
hasta_tc                              → ad, soyad, cinsiyet, dogum_tarihi, medeni_durum, kan_grubu, adres
muayene_no                            → doktor_tc, hasta_tc, muayene_tarihi, muayene_saati, tani, recete
doktor_tc, muayene_tarihi, muayene_saati → muayene_no   (aday anahtar)
hasta_tc,  muayene_tarihi, muayene_saati → muayene_no   (aday anahtar)
```

| Adım | Sorun | Çözüm |
|---|---|---|
| **1NF** | Hastanın birden çok telefonu tek hücrede tekrarlayan grup oluşturur | Telefonlar `hasta_telefon` tablosuna ayrıldı. Tüm hücreler atomik |
| **2NF** | Tek tabloda toplanmış muayene verisinde hasta/doktor bilgileri anahtarın yalnızca bir kısmına bağlıdır | Hasta, doktor ve poliklinik bilgileri kendi tablolarına ayrıldı |
| **3NF** | `doktor_tc → poliklinik_no → poliklinik_adi` geçişli bağımlılığı | Poliklinik adı yalnızca `poliklinik` tablosunda tutulur |

Sonuçta her tabloda anahtar olmayan her nitelik **yalnızca ve tümüyle** anahtara bağlıdır. Ayrıntılı adımlar `Hastane_VTYS_Proje_Raporu.docx` içindedir.

## 7. SQL betikleri ve kayıtlı sorgular

Betikler Access'in varsayılan **ANSI-89** SQL lehçesiyle yazılmıştır (`#tarih#` sabitleri, `DateDiff`, `Format`, `&` birleştirme, `PARAMETERS`). Her ifadenin üstündeki `-- @ad:` satırı, kurulum sırasında o ifadenin `.accdb` içine hangi adla **kayıtlı sorgu** olarak ekleneceğini belirtir.

### 7.1 Soru 4: DDL ve DML

| Sorgu | Açıklama |
|---|---|
| `S4_01` … `S4_05` | `CREATE TABLE`: poliklinik, doktor, hasta, hasta_telefon, muayene |
| `S4_06` | `CREATE INDEX ix_muayene_tarih` |
| `S4_07` … `S4_11` | Sunumda canlı gösterim için yeni poliklinik → doktor → hasta → telefon → muayene ekleyen INSERT'ler. Kurulumda çalıştırılmaz (`-- @kurulumda_calistirma`), yalnızca kaydedilir. **Sırayla çalıştırılmalıdır** (FK bağımlılığı). |

### 7.2 Soru 5: Sorgular

| Sorgu | Ne yapar | Gösterdiği teknik |
|---|---|---|
| `S5_SELECT_1` | Doktorları polikliniğiyle listeler | `INNER JOIN`, çok sütunlu `ORDER BY` |
| `S5_SELECT_2` | Poliklinik başına doktor sayısı | `LEFT JOIN` + `GROUP BY` (doktoru olmayan poliklinik 0 görünür), türetilmiş nitelik |
| `S5_SELECT_3` | Hastaların yaşları | `DateDiff` + doğum günü düzeltmesi, türetilmiş nitelik |
| `S5_SELECT_4` | TC'si girilen hastanın muayene geçmişi | `PARAMETERS`, üç tablolu JOIN |
| `S5_SELECT_5` | Birden fazla telefonu olan hastalar | `GROUP BY` + `HAVING` |
| `S5_SELECT_6` | Hiç muayene olmamış hastalar | İlişkili `NOT EXISTS` alt sorgusu |
| `S5_UPDATE_1` | Hastanın medeni durumu ve adresi | Çok sütunlu `UPDATE` |
| `S5_UPDATE_2` | Bir muayeneyi bir hafta erteleme | `DateAdd` |
| `S5_UPDATE_3` | Kardiyoloji doktorlarının uzmanlık adı | Alt sorgulu, çok satırlı `UPDATE` |
| `S5_DELETE_1` | Hastanın bir telefonunu silme | Bileşik anahtarla silme |
| `S5_DELETE_2` | Belirli tarihten eski muayeneleri silme | Tarih karşılaştırması (dizinden yararlanır) |
| `S5_DELETE_3` | Muayenesi olmayan hastaları silme | `NOT EXISTS`. Telefonlar CASCADE ile otomatik silinir |

Yaş hesabındaki ifade, bu yıl doğum günü henüz gelmemişse yıl farkından 1 çıkarır (Access'te `True = -1`):

```sql
DateDiff('yyyy', dogum_tarihi, Date()) + (Format(dogum_tarihi, 'mmdd') > Format(Date(), 'mmdd')) AS yas
```

> ⚠️ UPDATE/DELETE sorguları veriyi kalıcı olarak değiştirir. Çalıştırmadan önce `hastane.accdb` dosyasının bir kopyasını alın ya da sonrasında veritabanını [§9](#9-veritabanını-sıfırdan-oluşturma)'daki betikle özgün hâline döndürün.

## 8. Gereksinimler

| Bileşen | Gereken |
|---|---|
| İşletim sistemi | Windows 10 / 11 |
| Veritabanı motoru | Microsoft Access 2016+ **veya** ücretsiz [Microsoft Access Database Engine 2016 Redistributable](https://www.microsoft.com/download/details.aspx?id=54920) (**64 bit**) |
| Arayüz çalıştırma / derleme | .NET Framework 4.x (Windows'ta hazır gelir; ek kurulum gerekmez) |
| Kurulum betiği | Windows PowerShell 5.1 (hazır gelir) |

> Uygulama `AnyCPU` derlenir ve 64 bit sistemde 64 bit çalışır. Bu yüzden ACE motorunun da **64 bit** olması gerekir. 32 bit Office kuruluysa motor uyuşmazlığı nedeniyle bağlantı hatası alınabilir.

## 9. Veritabanını sıfırdan oluşturma

```bat
araclar\veritabanini_olustur.bat
```

ya da doğrudan:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File araclar\veritabanini_olustur.ps1 [-Hedef C:\yol\hastane.accdb]
```

Betik, var olan `hastane.accdb` dosyasının **üzerine yazar**. Arka planda şu adımları izler:

```mermaid
flowchart LR
    A[Geçici .accdb<br/>Türkçe sıralama] --> B[01_create<br/>tablolar + dizin]
    B --> C[İlişkileri yeniden kur<br/>CASCADE / RESTRICT]
    C --> D[Alan özellikleri<br/>geçerlilik kuralları,<br/>biçimler, açılan kutular]
    D --> E[02_insert<br/>55 kayıt]
    E --> F[03–05<br/>kayıtlı sorgular]
    F --> G[Sayım raporu]
    G --> H[Sıkıştır ve<br/>hedefe taşı]
```

1. `DAO.DBEngine.120` ile geçici klasörde **Türkçe sıralama düzenli** (`LANGID=0x041F`, `CP=1254`) Access 2007–2016 biçiminde boş bir veritabanı oluşturur.
2. `01_create_tablolar.sql` içindeki her ifadeyi `dbFailOnError` ile çalıştırır ve kayıtlı sorgu olarak saklar.
3. ANSI-89 modunda `ON UPDATE/ON DELETE CASCADE` yazılamadığı için ilişkileri DAO `Relation` nesneleriyle *art arda güncelle/sil* bayraklarıyla yeniden tanımlar.
4. Alanlara resim yazısı, geçerlilik kuralı/metni, tarih biçimi ve değer listesi açılan kutularını ekler.
5. INSERT'leri çalıştırır (`@kurulumda_calistirma` işaretliler hariç), Soru 5 sorgularını yalnızca kaydeder.
6. Her tablonun kayıt sayısını yazdırır, veritabanını sıkıştırır (`CompactDatabase`) ve hedefe taşır.

Betik ayrıştırıcısı `--` yorumlarını atlar, ifadeleri `;` ile böler ve `PARAMETERS …;` satırını sonraki `SELECT` ile tek ifade olarak birleştirir.

## 10. Masaüstü arayüzü (bonus)

`arayuz/HastaneYonetim.exe` dosyasına çift tıklamak yeterlidir. Uygulama `hastane.accdb` dosyasını kendi klasöründe ve dört üst klasöre kadar arar, bulamazsa dosya seçme penceresi açar.

| Özet | Poliklinikler | Doktorlar |
|---|---|---|
| ![](arayuz/ekran_goruntuleri/1_ozet.png) | ![](arayuz/ekran_goruntuleri/2_poliklinikler.png) | ![](arayuz/ekran_goruntuleri/3_doktorlar.png) |
| **Hastalar** | **Muayeneler** | **Sorgular** |
| ![](arayuz/ekran_goruntuleri/4_hastalar.png) | ![](arayuz/ekran_goruntuleri/5_muayeneler.png) | ![](arayuz/ekran_goruntuleri/6_sorgular.png) |

### 10.1 Özellikler

- **Özet paneli:** Tablo başına kayıt sayısı kartları, poliklinik bazında doktor/muayene sayıları, son 10 muayene.
- **CRUD ekranları:** Poliklinik, doktor, hasta ve muayene için listeleme, anlık arama, ekleme, güncelleme ve silme. İlişkili alanlar (ör. doktorun polikliniği) açılan kutudan seçilir.
- **Telefon yönetimi:** Hasta ekranında seçili hastaya birden çok telefon ekleme/silme.
- **Sorgu çalıştırıcı:** `.accdb` içindeki kayıtlı sorguları OLE DB şema bilgisinden (`Views`, `Procedures`) okur, SQL metnini gösterir. Parametreli sorgularda parametre ister. UPDATE/DELETE için önce onay alır.
- **İstemci tarafı doğrulama:** TC deseni, uzunluk sınırları ve zorunlu alanlar veritabanına gitmeden denetlenir. Veritabanı kuralları ikinci savunma hattıdır.
- **Türkçe hata iletileri:** FK ihlali, yinelenen anahtar gibi motor hataları anlaşılır Türkçe açıklamalara çevrilir (hem İngilizce hem Türkçe Office iletileri yakalanır).

### 10.2 Mimari

```mermaid
flowchart TB
    P[Program.cs<br/>giriş, DB bulma, CLI modları] --> F[AnaForm.cs<br/>sekmeler, durum çubuğu]
    F --> O[OzetSayfasi]
    F --> V[VarlikSayfasi<br/>genel CRUD bileşeni]
    F --> H[HastaSayfasi<br/>VarlikSayfasi + telefonlar]
    F --> S[SorguSayfasi]
    O & V & H & S --> D[(Veritabani.cs<br/>OLE DB / ACE)]
    D --> A[(hastane.accdb)]
```

| Dosya | Sorumluluk |
|---|---|
| `Program.cs` | Giriş noktası, genel hata yakalayıcı, `--test` ve `--ekran-goruntusu` modları |
| `Veritabani.cs` | Bağlantı (önce `ACE.OLEDB.16.0`, olmazsa `12.0`), parametreli `Sorgula / Deger / Calistir`, kayıtlı sorgu keşfi, hata çevirisi |
| `AnaForm.cs` | Ana pencere; her tablonun alan tanımlarını (`Alan` listesi) ve liste sorgusunu bildirir |
| `VarlikSayfasi.cs` | Alan tanımlarından formu otomatik üreten **veri güdümlü** CRUD bileşeni (metin, sayı, tarih, saat, seçim, ilişki türleri) |
| `HastaSayfasi.cs` | `VarlikSayfasi` üzerine çok değerli telefon niteliği paneli |
| `SorguSayfasi.cs` | Kayıtlı sorgu listesi, SQL önizleme, sonuç tablosu |
| `OzetSayfasi.cs` | Özet kartları ve istatistik tabloları |
| `Tema.cs` | Renk paleti, yazı tipleri, sütun başlığı çevirileri, tablo biçimlendirme |
| `Bildirim.cs` | İleti kutusu sarmalayıcısı. Test modunda pencere açmadan günlüğe yazar |
| `OtomatikTest.cs` | Arayüz üzerinden uçtan uca test senaryosu |

**Güvenlik:** Kullanıcı girdisi içeren tüm komutlar `OleDbParameter` ile parametrelidir. Türler açıkça belirlenir (`Date`, `Integer`, `VarWChar`), SQL metnine string birleştirmeyle değer eklenmez. Bu sayede SQL enjeksiyonu ve tarih biçimi sorunları önlenir.

### 10.3 Derleme

```bat
arayuz\derle.bat
```

Visual Studio gerekmez. Betik, Windows ile gelen `.NET Framework 4` derleyicisini (`csc.exe`, önce `Framework64`) kullanır:

```
csc /target:winexe /platform:anycpu /optimize+ /codepage:65001 /win32icon:hastane.ico
    /r:System.dll /r:System.Core.dll /r:System.Data.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll
    /out:HastaneYonetim.exe src\*.cs
```

Kaynak C# 5 ile uyumludur. `/codepage:65001`, Türkçe karakterli kaynak dosyaların doğru okunmasını sağlar.

### 10.4 Komut satırı modları

| Komut | Amaç |
|---|---|
| `HastaneYonetim.exe` | Normal çalıştırma |
| `HastaneYonetim.exe --test <kopya.accdb> <gunluk.txt>` | Otomatik testleri çalıştırır, sonucu günlüğe yazar |
| `HastaneYonetim.exe --ekran-goruntusu <klasör>` | 6 sekmenin ekran görüntüsünü PNG olarak kaydeder |

## 11. Otomatik testler

> ⚠️ Testler verilen veritabanını **değiştirir** (Soru 5'in UPDATE/DELETE sorgularını da çalıştırır). Yalnızca bir **kopya** üzerinde çalıştırın.

```bat
copy hastane.accdb %TEMP%\test.accdb
arayuz\HastaneYonetim.exe --test %TEMP%\test.accdb %TEMP%\test_sonuc.txt
type %TEMP%\test_sonuc.txt
```

Testler doğrudan SQL çalıştırmaz. Formdaki denetimleri doldurup *Ekle / Güncelle / Sil* düğmelerinin arkasındaki yöntemleri çağırır, sonra veritabanını sorgulayarak sonucu doğrular. Yani arayüz katmanı da test edilmiş olur.

| Grup | Kontrol | Sayı |
|---|---|---:|
| Poliklinik | Ekleme, güncelleme, yinelenen ad reddi | 3 |
| Doktor | İlişkili poliklinikle ekleme, hatalı TC reddi, doktoru olan polikliniği silme reddi (RESTRICT) | 3 |
| Hasta | Ekleme, iki telefon ekleme, telefon silme, güncelleme | 4 |
| Muayene | Reçetesiz ekleme (NULL), aynı doktor+saat çakışma reddi, güncelleme, muayenesi olan doktoru silme reddi, silme, hasta silinince telefonların CASCADE ile silinmesi | 6 |
| Temizlik | Doktor ve poliklinik silme | 1 |
| Kayıtlı sorgular | 6 SELECT satır döndürüyor mu, 6 UPDATE/DELETE satır etkiliyor mu | 12 |
| **Toplam** | | **29 / 29 ✅** |

## 12. Tasarım kararları

**TC ve telefon neden `TEXT(11)`?** Bunlar üzerinde aritmetik yapılmaz. Sayı türü baştaki sıfırı (telefonlarda `0…`) kaybeder. `LONG` 11 haneyi taşımaz. Metin + desen kuralı hem doğru hem güvenlidir.

**Muayenede neden vekil anahtar?** Doğal anahtar `(doktor_tc, hasta_tc, tarih, saat)` dört sütunluk bileşik bir anahtar olurdu ve arayüzde güncelleme/silme işlemlerini zorlaştırırdı. `AUTOINCREMENT muayene_no` PK yapıldı. Bunun yanında iki gerçek iş kuralı ("bir doktor aynı anda tek muayene yapar", "bir hasta aynı anda tek muayenede olur") ayrı `UNIQUE` aday anahtarlarla korundu. Bu iki kısıt, doğal anahtardan daha güçlü bir garanti verir.

**Tarih ve saat neden ayrı sütun?** Senaryo ikisini ayrı nitelik olarak tanımlar. Ayrıca tarih üzerindeki dizin, "şu tarihten önceki muayeneler" gibi sorguları saat bileşeninden bağımsız hâle getirir.

**`Like` kalıplarında neden yalnızca `[0-9]`?** Access arayüzü ANSI-89 (`*`, `?`, `#`), OLE DB bağlantısı ise ANSI-92 (`%`, `_`) joker karakterleri kullanır. `[..]` karakter sınıfı iki modda da aynı anlama gelir. Böylece aynı kural hem Access'ten hem C# arayüzünden girilen verilerde aynı şekilde çalışır.

**CHECK yerine neden geçerlilik kuralı?** Access'te `CHECK` kısıtları yalnızca ANSI-92 modunda ve sınırlı biçimde desteklenir, Access arayüzünde de görünmez. Alan düzeyindeki *Geçerlilik Kuralı* Access'in yerel karşılığıdır: hem tablo görünümünde hem de OLE DB üzerinden zorlanır ve Türkçe hata metni gösterebilir.

**Neden Türkçe sıralama düzeni?** Varsayılan düzende `Ç, Ğ, İ, Ö, Ş, Ü` alfabenin sonuna düşer. `LANGID=0x041F` ile `ORDER BY soyad` doğru Türkçe sırayı verir.

**Kaynak neden SQL betikleri?** `.accdb` ikili bir dosyadır. Git'te fark (diff) gösterilemez ve kolayca bozulabilir. Şemayı ve veriyi düz metin betiklerde tutup veritabanını bunlardan üretmek, değişikliklerin izlenebilmesini ve veritabanının her an temiz hâline döndürülebilmesini sağlar.

## 13. Bilinen sınırlamalar

- Access tek dosyalı, masaüstü odaklı bir VTYS'dir. Eş zamanlı çok kullanıcılı yoğun kullanım ve büyük veri hacmi için uygun değildir. Gerçek bir hastane sistemi için SQL Server veya PostgreSQL gibi istemci-sunucu bir motor gerekir.
- TC kimlik numaraları yalnızca biçim olarak denetlenir. Resmi sağlama algoritması (10. ve 11. hane kontrolü) uygulanmamıştır.
- Muayene saatleri için yalnızca tam eşitlik çakışması engellenir. Süre tabanlı randevu çakışması (ör. 10:00–10:15 ile 10:10) modellenmemiştir.
- Uygulama ve kurulum betiği Windows'a özgüdür (COM/DAO, ACE OLE DB, WinForms).
- Kimlik doğrulama ve kullanıcı rolleri ders kapsamı dışındadır.

---

<sub>Bu depo, Bursa Uludağ Üniversitesi Bilgisayar Mühendisliği Bölümü *Veri Tabanı Yönetim Sistemleri* dersi dönem projesi olarak hazırlanmıştır. Tüm kişisel veriler kurgusaldır.</sub>
