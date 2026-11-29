# =====================================================================
#  HASTANE VERİTABANI – hastane.accdb dosyasını sql\ klasöründeki
#  betiklerden sıfırdan oluşturur (Microsoft Access / ACE motoru).
#
#  Kullanım:  veritabanini_olustur.bat dosyasına çift tıklayın
#             (veya) powershell -ExecutionPolicy Bypass -File veritabanini_olustur.ps1
#
#  Gereksinim: Microsoft Access ya da "Microsoft Access Database Engine
#  2016 Redistributable" (64 bit) kurulu olmalıdır.
# =====================================================================
param(
    [string]$Hedef = (Join-Path (Split-Path $PSScriptRoot -Parent) 'hastane.accdb')
)
$ErrorActionPreference = 'Stop'
$kok    = Split-Path $PSScriptRoot -Parent
$sqlDir = Join-Path $kok 'sql'

# ---------------------------------------------------------------- yardımcılar
function Get-Komutlar([string]$dosya) {
    # Betiği ifadelere ayırır. '-- @ad: X' satırı ifadeye kayıtlı sorgu adı verir,
    # '-- @kurulumda_calistirma' satırı ifadenin kurulumda çalıştırılmayıp yalnızca kaydedileceğini belirtir.
    $satirlar = [IO.File]::ReadAllLines($dosya, [Text.Encoding]::UTF8)
    $liste = @(); $ad = $null; $calistir = $true; $buf = New-Object System.Text.StringBuilder
    foreach ($s in $satirlar) {
        $k = $s.Trim()
        if ($k.StartsWith('-- @ad:')) { $ad = $k.Substring(7).Trim(); continue }
        if ($k -eq '-- @kurulumda_calistirma') { $calistir = $false; continue }
        if ($k.StartsWith('--') -or ($k -eq '' -and $buf.Length -eq 0)) { continue }
        [void]$buf.AppendLine($s.TrimEnd())
        if ($k.EndsWith(';') -and -not $k.StartsWith('PARAMETERS')) {
            $liste += [pscustomobject]@{ Ad = $ad; Sql = $buf.ToString().Trim(); Calistir = $calistir }
            $ad = $null; $calistir = $true; [void]$buf.Clear()
        }
    }
    return $liste
}

function Set-Ozellik($nesne, [string]$ad, [int]$tur, $deger) {
    try { $nesne.Properties.Item($ad).Value = $deger }
    catch { $p = $nesne.CreateProperty($ad, $tur, $deger); $nesne.Properties.Append($p) }
}

$dbText = 10; $dbInteger = 3; $dbFailOnError = 128

# ---------------------------------------------------------------- veritabanı
$gecici = Join-Path $env:TEMP ("hastane_{0}.accdb" -f [guid]::NewGuid().ToString('N'))
$dbe = New-Object -ComObject DAO.DBEngine.120
# Türkçe sıralama düzeni (LANGID 0x041F) ve Access 2007-2016 (.accdb) biçimi (dbVersion120 = 128)
$db  = $dbe.CreateDatabase($gecici, ';LANGID=0x041F;CP=1254;COUNTRY=0', 128)
Write-Host 'Veritabanı oluşturuldu.'

# ---- SORU 4: CREATE komutları (DAO ile, Access sorgu penceresiyle aynı ANSI-89 modunda)
foreach ($k in Get-Komutlar (Join-Path $sqlDir '01_create_tablolar.sql')) {
    $db.Execute($k.Sql, $dbFailOnError)
    if ($k.Ad) { [void]$db.CreateQueryDef($k.Ad, $k.Sql) }
    Write-Host ('  CREATE  ' + $k.Ad)
}

# ---- İlişkiler: Access'in varsayılan ANSI-89 modunda ON UPDATE/ON DELETE CASCADE yazılamadığı için
#      CREATE ile kurulan yabancı anahtar ilişkileri, İlişkiler penceresindeki
#      "Bilgi tutarlılığına zorla + Art arda güncelle (/sil)" seçenekleriyle yeniden tanımlanır.
$dbRelationUpdateCascade = 256; $dbRelationDeleteCascade = 4096
$iliskiler = @(
    @{ Ad = 'fk_doktor_poliklinik';   Ana = 'poliklinik'; Cocuk = 'doktor';        Alan = 'poliklinik_no'; Ozn = $dbRelationUpdateCascade },
    @{ Ad = 'fk_muayene_doktor';      Ana = 'doktor';     Cocuk = 'muayene';       Alan = 'doktor_tc';     Ozn = $dbRelationUpdateCascade },
    @{ Ad = 'fk_muayene_hasta';       Ana = 'hasta';      Cocuk = 'muayene';       Alan = 'hasta_tc';      Ozn = $dbRelationUpdateCascade },
    @{ Ad = 'fk_hasta_telefon_hasta'; Ana = 'hasta';      Cocuk = 'hasta_telefon'; Alan = 'hasta_tc';      Ozn = $dbRelationUpdateCascade + $dbRelationDeleteCascade }
)
foreach ($r in $iliskiler) {
    try { $db.Relations.Delete($r.Ad) } catch { }
    $rel = $db.CreateRelation($r.Ad, $r.Ana, $r.Cocuk, $r.Ozn)
    $f = $rel.CreateField($r.Alan); $f.ForeignName = $r.Alan
    $rel.Fields.Append($f)
    $db.Relations.Append($rel)
}
Write-Host '  İlişkiler (bilgi tutarlılığı + art arda güncelle/sil) tanımlandı.'

# ---- Alan özellikleri: CHECK kısıtlarının Access karşılığı olan Geçerlilik Kuralları, resim yazıları
#      (Like kalıplarında yalnızca [..] karakter sınıfı kullanılır; böylece kural hem Access (ANSI-89)
#      hem OLE DB/ODBC (ANSI-92) bağlantılarında aynı şekilde çalışır.)
$alanlar = @(
  @('poliklinik','poliklinik_no','Poliklinik No','>0','Poliklinik numarası pozitif bir tam sayı olmalıdır.'),
  @('poliklinik','poliklinik_adi','Poliklinik Adı',$null,$null),
  @('doktor','doktor_tc','TC Kimlik No','Like "[1-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]"','TC kimlik numarası 0 ile başlamayan 11 haneli bir sayı olmalıdır.'),
  @('doktor','ad','Ad',$null,$null),
  @('doktor','soyad','Soyad',$null,$null),
  @('doktor','uzmanlik_alani','Uzmanlık Alanı',$null,$null),
  @('doktor','poliklinik_no','Poliklinik No',$null,$null),
  @('hasta','hasta_tc','TC Kimlik No','Like "[1-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]"','TC kimlik numarası 0 ile başlamayan 11 haneli bir sayı olmalıdır.'),
  @('hasta','ad','Ad',$null,$null),
  @('hasta','soyad','Soyad',$null,$null),
  @('hasta','cinsiyet','Cinsiyet','In ("E","K")','Cinsiyet E (erkek) veya K (kadın) olmalıdır.'),
  @('hasta','dogum_tarihi','Doğum Tarihi','<=Date()','Doğum tarihi bugünden ileri bir tarih olamaz.'),
  @('hasta','medeni_durum','Medeni Durum','In ("Bekar","Evli","Dul","Boşanmış")','Medeni durum Bekar, Evli, Dul veya Boşanmış olmalıdır.'),
  @('hasta','kan_grubu','Kan Grubu','In ("A Rh+","A Rh-","B Rh+","B Rh-","AB Rh+","AB Rh-","0 Rh+","0 Rh-")','Geçerli bir kan grubu giriniz (ör. A Rh+, 0 Rh-).'),
  @('hasta','adres','Adres',$null,$null),
  @('hasta_telefon','hasta_tc','Hasta TC Kimlik No',$null,$null),
  @('hasta_telefon','telefon_no','Telefon No','Like "0[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]"','Telefon numarası 0 ile başlayan 11 haneli bir sayı olmalıdır.'),
  @('muayene','muayene_no','Muayene No',$null,$null),
  @('muayene','doktor_tc','Doktor TC Kimlik No',$null,$null),
  @('muayene','hasta_tc','Hasta TC Kimlik No',$null,$null),
  @('muayene','muayene_tarihi','Muayene Tarihi',$null,$null),
  @('muayene','muayene_saati','Muayene Saati',$null,$null),
  @('muayene','tani','Tanı',$null,$null),
  @('muayene','recete','Reçete',$null,$null)
)
foreach ($a in $alanlar) {
    $fld = $db.TableDefs.Item($a[0]).Fields.Item($a[1])
    Set-Ozellik $fld 'Caption' $dbText $a[2]
    if ($a[3]) { $fld.ValidationRule = $a[3]; $fld.ValidationText = $a[4] }
}
# Tarih/saat görüntüleme biçimleri
Set-Ozellik $db.TableDefs.Item('hasta').Fields.Item('dogum_tarihi')     'Format' $dbText 'Short Date'
Set-Ozellik $db.TableDefs.Item('muayene').Fields.Item('muayene_tarihi') 'Format' $dbText 'Short Date'
Set-Ozellik $db.TableDefs.Item('muayene').Fields.Item('muayene_saati')  'Format' $dbText 'Short Time'
# Sabit değer listeleri için açılan kutu (Arama sihirbazı karşılığı)
foreach ($v in @(@('cinsiyet','"E";"K"'),
                 @('medeni_durum','"Bekar";"Evli";"Dul";"Boşanmış"'),
                 @('kan_grubu','"A Rh+";"A Rh-";"B Rh+";"B Rh-";"AB Rh+";"AB Rh-";"0 Rh+";"0 Rh-"'))) {
    $fld = $db.TableDefs.Item('hasta').Fields.Item($v[0])
    Set-Ozellik $fld 'DisplayControl' $dbInteger 111   # acComboBox
    Set-Ozellik $fld 'RowSourceType'  $dbText 'Value List'
    Set-Ozellik $fld 'RowSource'      $dbText $v[1]
    Set-Ozellik $fld 'LimitToList'    1 $true
}
Write-Host '  Geçerlilik kuralları ve alan özellikleri ayarlandı.'

# ---- SORU 4: INSERT komutları
$sayac = 0
foreach ($k in Get-Komutlar (Join-Path $sqlDir '02_insert_veriler.sql')) {
    if ($k.Calistir) { $db.Execute($k.Sql, $dbFailOnError); $sayac++ }
    if ($k.Ad) { [void]$db.CreateQueryDef($k.Ad, $k.Sql) }
}
Write-Host "  $sayac INSERT komutu çalıştırıldı."

# ---- SORU 5: kayıtlı SELECT / UPDATE / DELETE sorguları (çalıştırılmaz, yalnızca kaydedilir)
foreach ($dosya in '03_select_sorgular.sql','04_update_sorgular.sql','05_delete_sorgular.sql') {
    foreach ($k in Get-Komutlar (Join-Path $sqlDir $dosya)) { [void]$db.CreateQueryDef($k.Ad, $k.Sql) }
}
Write-Host '  Soru 5 sorguları kaydedildi.'

foreach ($t in 'poliklinik','doktor','hasta','hasta_telefon','muayene') {
    $rs = $db.OpenRecordset("SELECT Count(*) FROM [$t]")
    Write-Host ('  {0,-14} {1,3} kayıt' -f $t, $rs.Fields.Item(0).Value); $rs.Close()
}
$db.Close()
[void][Runtime.InteropServices.Marshal]::ReleaseComObject($db)

# ---- Sıkıştır ve hedefe taşı
$sikisik = $gecici + '.c.accdb'
$dbe.CompactDatabase($gecici, $sikisik)
Remove-Item $gecici
if (Test-Path $Hedef) { Remove-Item $Hedef -Force }
Move-Item $sikisik $Hedef
[void][Runtime.InteropServices.Marshal]::ReleaseComObject($dbe)
Write-Host ''
Write-Host "Tamamlandı: $Hedef"
