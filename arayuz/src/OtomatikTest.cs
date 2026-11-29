// Arayüzün ekle / güncelle / sil akışlarını bir veritabanı KOPYASI üzerinde otomatik olarak dener.
// Kullanım: HastaneYonetim.exe --test <kopya.accdb> <gunluk.txt>
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace HastaneYonetim
{
    internal static class OtomatikTest
    {
        private static int basarili, basarisiz;

        public static void Calistir(AnaForm f, Veritabani db, string gunlukYolu)
        {
            Bildirim.TestModu = true;
            Action<string, bool> kontrol = delegate(string ad, bool sonuc)
            {
                if (sonuc) basarili++; else basarisiz++;
                Bildirim.Gunluk.AppendLine((sonuc ? "[GEÇTİ]  " : "[KALDI]  ") + ad);
            };
            Func<string, int> say = delegate(string sql) { return Convert.ToInt32(db.Deger(sql)); };

            try
            {
                // ---------------- POLİKLİNİK
                VarlikSayfasi p = f.poliklinik;
                p.Temizle(); Yaz(p, "poliklinik_no", "8"); Yaz(p, "poliklinik_adi", "Üroloji"); p.Ekle();
                kontrol("Poliklinik ekleme", say("SELECT Count(*) FROM poliklinik WHERE poliklinik_no = 8") == 1);
                Yaz(p, "poliklinik_adi", "Üroloji Polikliniği"); p.Guncelle();
                kontrol("Poliklinik güncelleme", Convert.ToString(db.Deger("SELECT poliklinik_adi FROM poliklinik WHERE poliklinik_no = 8")) == "Üroloji Polikliniği");
                p.Temizle(); Yaz(p, "poliklinik_no", "9"); Yaz(p, "poliklinik_adi", "Dahiliye"); p.Ekle();
                kontrol("Tekrarlanan poliklinik adı reddedildi", say("SELECT Count(*) FROM poliklinik WHERE poliklinik_no = 9") == 0);

                // ---------------- DOKTOR
                VarlikSayfasi d = f.doktor;
                d.Temizle(); Yaz(d, "doktor_tc", "19283746501"); Yaz(d, "ad", "Burak"); Yaz(d, "soyad", "Aslan");
                Yaz(d, "uzmanlik_alani", "Üroloji"); Yaz(d, "poliklinik_no", 8); d.Ekle();
                kontrol("Doktor ekleme (ilişkili poliklinik seçimiyle)", say("SELECT Count(*) FROM doktor WHERE doktor_tc = '19283746501' AND poliklinik_no = 8") == 1);
                d.Temizle(); Yaz(d, "doktor_tc", "0123"); Yaz(d, "ad", "X"); Yaz(d, "soyad", "Y"); Yaz(d, "uzmanlik_alani", "Z"); Yaz(d, "poliklinik_no", 1); d.Ekle();
                kontrol("Hatalı TC numarası reddedildi", say("SELECT Count(*) FROM doktor WHERE doktor_tc = '0123'") == 0);
                p.Yenile(); Sec(p, "poliklinik_no", "8"); p.Sil();
                kontrol("Doktoru olan poliklinik silinemedi (RESTRICT)", say("SELECT Count(*) FROM poliklinik WHERE poliklinik_no = 8") == 1);

                // ---------------- HASTA + TELEFON
                HastaSayfasi h = f.hasta;
                h.Temizle(); Yaz(h, "hasta_tc", "11223344556"); Yaz(h, "ad", "Ceren"); Yaz(h, "soyad", "Tekin"); Yaz(h, "cinsiyet", "K");
                Yaz(h, "dogum_tarihi", new DateTime(1995, 6, 12)); Yaz(h, "medeni_durum", "Evli"); Yaz(h, "kan_grubu", "B Rh+");
                Yaz(h, "adres", "Mimar Sinan Mah. Nilüfer Cad. No:7, Nilüfer/Bursa"); h.Ekle();
                kontrol("Hasta ekleme", say("SELECT Count(*) FROM hasta WHERE hasta_tc = '11223344556' AND dogum_tarihi = #1995-06-12#") == 1);
                Sec(h, "hasta_tc", "11223344556");
                h.telefonKutusu.Text = "05301234567"; h.TelefonEkle();
                h.telefonKutusu.Text = "02241234567"; h.TelefonEkle();
                kontrol("Hastaya iki telefon ekleme (çok değerli nitelik)", say("SELECT Count(*) FROM hasta_telefon WHERE hasta_tc = '11223344556'") == 2);
                h.telefonListesi.SelectedItem = "02241234567"; h.TelefonSil();
                kontrol("Telefon silme", say("SELECT Count(*) FROM hasta_telefon WHERE hasta_tc = '11223344556'") == 1);
                Yaz(h, "medeni_durum", "Dul"); h.Guncelle();
                kontrol("Hasta güncelleme", Convert.ToString(db.Deger("SELECT medeni_durum FROM hasta WHERE hasta_tc = '11223344556'")) == "Dul");

                // ---------------- MUAYENE
                VarlikSayfasi m = f.muayene;
                m.Yenile();
                m.Temizle(); Yaz(m, "hasta_tc", "11223344556"); Yaz(m, "doktor_tc", "19283746501");
                Yaz(m, "muayene_tarihi", new DateTime(2026, 11, 24)); Yaz(m, "muayene_saati", DateTime.Today.AddHours(10).AddMinutes(30));
                Yaz(m, "tani", "Böbrek taşı şüphesi"); Yaz(m, "recete", ""); m.Ekle();
                kontrol("Muayene ekleme (tarih + saat, reçetesiz)",
                    say("SELECT Count(*) FROM muayene WHERE hasta_tc = '11223344556' AND muayene_tarihi = #2026-11-24# AND muayene_saati = #10:30:00# AND recete IS NULL") == 1);
                m.Temizle(); Yaz(m, "hasta_tc", "23456789012"); Yaz(m, "doktor_tc", "19283746501");
                Yaz(m, "muayene_tarihi", new DateTime(2026, 11, 24)); Yaz(m, "muayene_saati", DateTime.Today.AddHours(10).AddMinutes(30));
                Yaz(m, "tani", "Çakışma testi"); m.Ekle();
                kontrol("Aynı doktora aynı saatte ikinci muayene reddedildi", say("SELECT Count(*) FROM muayene WHERE tani = 'Çakışma testi'") == 0);
                int no = Convert.ToInt32(db.Deger("SELECT muayene_no FROM muayene WHERE hasta_tc = '11223344556'"));
                Sec(m, "muayene_no", no.ToString());
                Yaz(m, "recete", "Bol sıvı, ağrı kesici"); m.Guncelle();
                kontrol("Muayene güncelleme", Convert.ToString(db.Deger("SELECT recete FROM muayene WHERE muayene_no = " + no)) == "Bol sıvı, ağrı kesici");
                d.Yenile(); Sec(d, "doktor_tc", "19283746501"); d.Sil();
                kontrol("Muayenesi olan doktor silinemedi (RESTRICT)", say("SELECT Count(*) FROM doktor WHERE doktor_tc = '19283746501'") == 1);
                m.Yenile(); Sec(m, "muayene_no", no.ToString()); m.Sil();
                kontrol("Muayene silme", say("SELECT Count(*) FROM muayene WHERE muayene_no = " + no) == 0);
                h.Yenile(); Sec(h, "hasta_tc", "11223344556"); h.Sil();
                kontrol("Hasta silme + telefonlarının art arda silinmesi (CASCADE)",
                    say("SELECT Count(*) FROM hasta WHERE hasta_tc = '11223344556'") == 0 && say("SELECT Count(*) FROM hasta_telefon WHERE hasta_tc = '11223344556'") == 0);
                d.Yenile(); Sec(d, "doktor_tc", "19283746501"); d.Sil();
                p.Yenile(); Sec(p, "poliklinik_no", "8"); p.Sil();
                kontrol("Doktor ve poliklinik silme", say("SELECT Count(*) FROM doktor WHERE doktor_tc = '19283746501'") == 0 && say("SELECT Count(*) FROM poliklinik WHERE poliklinik_no = 8") == 0);

                // ---------------- KAYITLI SORGULAR
                foreach (Veritabani.KayitliSorgu k in db.KayitliSorgular().Where(x => x.Ad.StartsWith("S5_SELECT")))
                {
                    DataTable dt = db.KayitliSecimCalistir(k, k.Parametreler.Select(x => (object)"12345678950").ToArray());
                    kontrol("Kayıtlı sorgu " + k.Ad + " → " + dt.Rows.Count + " satır", dt.Rows.Count > 0);
                }
                foreach (Veritabani.KayitliSorgu k in db.KayitliSorgular().Where(x => x.Ad.StartsWith("S5_UPDATE") || x.Ad.StartsWith("S5_DELETE")))
                {
                    int n = db.KayitliEylemCalistir(k);
                    kontrol("Kayıtlı sorgu " + k.Ad + " → " + n + " satır etkilendi", n > 0);
                }
            }
            catch (Exception ex)
            {
                basarisiz++;
                Bildirim.Gunluk.AppendLine("[HATA] " + ex);
            }
            Bildirim.Gunluk.AppendLine();
            Bildirim.Gunluk.AppendLine("SONUÇ: " + basarili + " geçti, " + basarisiz + " kaldı.");
            File.WriteAllText(gunlukYolu, Bildirim.Gunluk.ToString());
        }

        private static Alan Bul(VarlikSayfasi s, string kolon) { return s.Alanlar.First(a => a.Kolon == kolon); }

        private static void Yaz(VarlikSayfasi s, string kolon, object deger)
        {
            Alan a = Bul(s, kolon);
            switch (a.Tur)
            {
                case AlanTuru.Secim: ((ComboBox)a.Denetim).SelectedItem = deger; break;
                case AlanTuru.Iliski: ((ComboBox)a.Denetim).SelectedValue = deger; break;
                case AlanTuru.Tarih:
                case AlanTuru.Saat: ((DateTimePicker)a.Denetim).Value = (DateTime)deger; break;
                default: a.Denetim.Text = Convert.ToString(deger); break;
            }
        }

        private static void Sec(VarlikSayfasi s, string kolon, string deger)
        {
            TabPage tp = s.Parent as TabPage;
            if (tp != null) { ((TabControl)tp.Parent).SelectedTab = tp; Application.DoEvents(); }
            DataGridView g = s.IzgaraNesnesi;
            foreach (DataGridViewRow r in g.Rows)
            {
                DataRowView drv = (DataRowView)r.DataBoundItem;
                if (Convert.ToString(drv.Row[kolon]) == deger)
                {
                    g.ClearSelection();
                    g.CurrentCell = r.Cells.Cast<DataGridViewCell>().First(c => c.Visible);
                    r.Selected = true;
                    Application.DoEvents();
                    return;
                }
            }
            throw new InvalidOperationException(kolon + " = " + deger + " satırı bulunamadı");
        }
    }
}
