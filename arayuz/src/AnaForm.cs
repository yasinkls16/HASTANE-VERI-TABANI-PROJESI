// Ana pencere: üst başlık, sekmeler ve durum çubuğu
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace HastaneYonetim
{
    public class AnaForm : Form
    {
        private readonly Veritabani db;
        private readonly TabControl sekmeler;
        internal readonly OzetSayfasi ozet;
        internal readonly VarlikSayfasi poliklinik, doktor, muayene;
        internal readonly HastaSayfasi hasta;
        internal readonly SorguSayfasi sorgular;
        private readonly ToolStripStatusLabel durum;

        private const string TcDeseni = "^[1-9][0-9]{10}$";
        private const string TcIletisi = "TC kimlik numarası 0 ile başlamayan 11 haneli bir sayı olmalıdır.";

        public AnaForm(Veritabani db)
        {
            this.db = db;
            Text = "Hastane Yönetim Sistemi – VTYS Projesi";
            Font = Tema.Yazi;
            Size = new Size(1400, 880);
            MinimumSize = new Size(1150, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Tema.ZeminAcik;
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            // ---- üst başlık
            Panel baslik = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Tema.Lacivert };
            Label b1 = new Label { Text = "Hastane Yönetim Sistemi", Font = new Font("Segoe UI Semibold", 17f), ForeColor = Color.White, AutoSize = true, Location = new Point(18, 8) };
            Label b2 = new Label { Text = "Poliklinik • Doktor • Hasta • Muayene  |  Microsoft Access (.accdb) veritabanı", ForeColor = Color.FromArgb(191, 219, 254), AutoSize = true, Location = new Point(22, 40), Font = new Font("Segoe UI", 9f) };
            baslik.Controls.AddRange(new Control[] { b1, b2 });

            // ---- sayfalar
            ozet = new OzetSayfasi(db);

            poliklinik = new VarlikSayfasi(db, "Poliklinik", "poliklinik",
                "SELECT p.poliklinik_no, p.poliklinik_adi, (SELECT Count(*) FROM doktor AS d WHERE d.poliklinik_no = p.poliklinik_no) AS doktor_sayisi " +
                "FROM poliklinik AS p ORDER BY p.poliklinik_no",
                new List<Alan>
                {
                    new Alan { Kolon = "poliklinik_no", Etiket = "Poliklinik No", Tur = AlanTuru.Sayi, Anahtar = true },
                    new Alan { Kolon = "poliklinik_adi", Etiket = "Poliklinik Adı", UzunlukSiniri = 60 }
                });

            doktor = new VarlikSayfasi(db, "Doktor", "doktor",
                "SELECT d.doktor_tc, d.ad, d.soyad, d.uzmanlik_alani, d.poliklinik_no, p.poliklinik_adi " +
                "FROM doktor AS d INNER JOIN poliklinik AS p ON d.poliklinik_no = p.poliklinik_no ORDER BY d.ad, d.soyad",
                new List<Alan>
                {
                    new Alan { Kolon = "doktor_tc", Etiket = "TC Kimlik No", Anahtar = true, UzunlukSiniri = 11, Desen = TcDeseni, DesenIletisi = TcIletisi },
                    new Alan { Kolon = "ad", Etiket = "Ad", UzunlukSiniri = 40 },
                    new Alan { Kolon = "soyad", Etiket = "Soyad", UzunlukSiniri = 40 },
                    new Alan { Kolon = "uzmanlik_alani", Etiket = "Uzmanlık Alanı", UzunlukSiniri = 60 },
                    new Alan { Kolon = "poliklinik_no", Etiket = "Poliklinik", Tur = AlanTuru.Iliski,
                               KaynakSorgu = "SELECT poliklinik_no AS deger, poliklinik_adi AS metin FROM poliklinik ORDER BY poliklinik_adi" }
                }, "poliklinik_no");

            hasta = new HastaSayfasi(db,
                "SELECT h.hasta_tc, h.ad, h.soyad, h.cinsiyet, h.dogum_tarihi, " +
                "DateDiff('yyyy', h.dogum_tarihi, Date()) + (Format(h.dogum_tarihi, 'mmdd') > Format(Date(), 'mmdd')) AS yas, " +
                "h.medeni_durum, h.kan_grubu, h.adres, (SELECT Count(*) FROM hasta_telefon AS t WHERE t.hasta_tc = h.hasta_tc) AS telefon_sayisi " +
                "FROM hasta AS h ORDER BY h.ad, h.soyad",
                new List<Alan>
                {
                    new Alan { Kolon = "hasta_tc", Etiket = "TC Kimlik No", Anahtar = true, UzunlukSiniri = 11, Desen = TcDeseni, DesenIletisi = TcIletisi },
                    new Alan { Kolon = "ad", Etiket = "Ad", UzunlukSiniri = 40 },
                    new Alan { Kolon = "soyad", Etiket = "Soyad", UzunlukSiniri = 40 },
                    new Alan { Kolon = "cinsiyet", Etiket = "Cinsiyet", Tur = AlanTuru.Secim, Secenekler = new[] { "E", "K" } },
                    new Alan { Kolon = "dogum_tarihi", Etiket = "Doğum Tarihi", Tur = AlanTuru.Tarih },
                    new Alan { Kolon = "medeni_durum", Etiket = "Medeni Durum", Tur = AlanTuru.Secim, Secenekler = new[] { "Bekar", "Evli", "Dul", "Boşanmış" } },
                    new Alan { Kolon = "kan_grubu", Etiket = "Kan Grubu", Tur = AlanTuru.Secim, Secenekler = new[] { "A Rh+", "A Rh-", "B Rh+", "B Rh-", "AB Rh+", "AB Rh-", "0 Rh+", "0 Rh-" } },
                    new Alan { Kolon = "adres", Etiket = "Adres", Tur = AlanTuru.CokSatir, UzunlukSiniri = 250 }
                });

            muayene = new VarlikSayfasi(db, "Muayene", "muayene",
                "SELECT m.muayene_no, m.muayene_tarihi, m.muayene_saati, m.hasta_tc, h.ad & ' ' & h.soyad AS hasta, " +
                "m.doktor_tc, d.ad & ' ' & d.soyad AS doktor, p.poliklinik_adi, m.tani, m.recete " +
                "FROM ((muayene AS m INNER JOIN hasta AS h ON m.hasta_tc = h.hasta_tc) " +
                "INNER JOIN doktor AS d ON m.doktor_tc = d.doktor_tc) INNER JOIN poliklinik AS p ON d.poliklinik_no = p.poliklinik_no " +
                "ORDER BY m.muayene_tarihi DESC, m.muayene_saati DESC",
                new List<Alan>
                {
                    new Alan { Kolon = "muayene_no", Etiket = "Muayene No", Anahtar = true, OtoSayi = true, Zorunlu = false },
                    new Alan { Kolon = "hasta_tc", Etiket = "Hasta", Tur = AlanTuru.Iliski,
                               KaynakSorgu = "SELECT hasta_tc AS deger, ad & ' ' & soyad & ' (' & hasta_tc & ')' AS metin FROM hasta ORDER BY ad, soyad" },
                    new Alan { Kolon = "doktor_tc", Etiket = "Doktor", Tur = AlanTuru.Iliski,
                               KaynakSorgu = "SELECT d.doktor_tc AS deger, d.ad & ' ' & d.soyad & ' – ' & p.poliklinik_adi AS metin FROM doktor AS d INNER JOIN poliklinik AS p ON d.poliklinik_no = p.poliklinik_no ORDER BY d.ad, d.soyad" },
                    new Alan { Kolon = "muayene_tarihi", Etiket = "Tarih", Tur = AlanTuru.Tarih },
                    new Alan { Kolon = "muayene_saati", Etiket = "Saat", Tur = AlanTuru.Saat },
                    new Alan { Kolon = "tani", Etiket = "Tanı", UzunlukSiniri = 250 },
                    new Alan { Kolon = "recete", Etiket = "Reçete", Tur = AlanTuru.CokSatir, Zorunlu = false }
                }, "hasta_tc", "doktor_tc");

            sorgular = new SorguSayfasi(db);

            sekmeler = new TabControl { Dock = DockStyle.Fill, Font = Tema.YaziKalin, Padding = new Point(18, 6) };
            Ekle("Özet", ozet);
            Ekle("Poliklinikler", poliklinik);
            Ekle("Doktorlar", doktor);
            Ekle("Hastalar", hasta);
            Ekle("Muayeneler", muayene);
            Ekle("Sorgular", sorgular);

            StatusStrip ss = new StatusStrip { BackColor = Color.White };
            durum = new ToolStripStatusLabel { Spring = true, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Tema.Gri };
            ss.Items.Add(durum);

            Controls.Add(sekmeler);
            Controls.Add(baslik);
            Controls.Add(ss);

            foreach (VarlikSayfasi s in new VarlikSayfasi[] { poliklinik, doktor, hasta, muayene }) s.VeriDegisti += delegate(object o, EventArgs e) { TumunuYenile(o); };
            sorgular.VeriDegisti += delegate(object o, EventArgs e) { TumunuYenile(o); };
            Load += delegate { TumunuYenile(null); };
        }

        private void Ekle(string baslik, Control icerik)
        {
            TabPage p = new TabPage(baslik) { BackColor = Tema.ZeminAcik };
            icerik.Font = Tema.Yazi;
            p.Controls.Add(icerik);
            sekmeler.TabPages.Add(p);
        }

        private void TumunuYenile(object kaynak)
        {
            List<string> hatalar = new List<string>();
            Action<Action> dene = delegate(Action is_) { try { is_(); } catch (Exception ex) { hatalar.Add(Veritabani.HataMetni(ex)); } };
            dene(delegate { ozet.Yenile(); });
            foreach (VarlikSayfasi s in new VarlikSayfasi[] { poliklinik, doktor, hasta, muayene })
                if (s != kaynak) { VarlikSayfasi sayfa = s; dene(delegate { sayfa.Yenile(); }); }
            if (kaynak == null || kaynak == sorgular) dene(delegate { sorgular.Yenile(); });
            durum.Text = "Veritabanı: " + db.Yol + "     •     Son güncelleme: " + DateTime.Now.ToString("HH:mm:ss");
            if (hatalar.Count > 0)
                Bildirim.Goster(this, string.Join("\n\n", hatalar.ToArray()), "Bazı veriler yüklenemedi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // ---- Rapor için ekran görüntüleri: HastaneYonetim.exe --ekran-goruntusu <klasör>
        public void EkranGoruntuleriniKaydet(string klasor)
        {
            Directory.CreateDirectory(klasor);
            string[] adlar = { "1_ozet", "2_poliklinikler", "3_doktorlar", "4_hastalar", "5_muayeneler", "6_sorgular" };
            for (int i = 0; i < sekmeler.TabPages.Count; i++)
            {
                sekmeler.SelectedIndex = i;
                if (i == 3) hasta.IlkSatiriSec();
                if (i == 4) muayene.IlkSatiriSec();
                if (i == 2) doktor.IlkSatiriSec();
                if (i == 1) poliklinik.IlkSatiriSec();
                if (i == 5) { sorgular.Sec(1); sorgular.Calistir(); }
                Application.DoEvents();
                System.Threading.Thread.Sleep(300);
                Application.DoEvents();
                using (Bitmap bmp = new Bitmap(Width, Height))
                {
                    DrawToBitmap(bmp, new Rectangle(0, 0, Width, Height));
                    bmp.Save(Path.Combine(klasor, adlar[i] + ".png"), ImageFormat.Png);
                }
            }
        }
    }
}
