// Bir tablo için genel Listele / Ekle / Güncelle / Sil ekranı
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HastaneYonetim
{
    public enum AlanTuru { Metin, CokSatir, Sayi, Secim, Iliski, Tarih, Saat }

    public class Alan
    {
        public string Kolon;
        public string Etiket;
        public AlanTuru Tur = AlanTuru.Metin;
        public int UzunlukSiniri;
        public bool Zorunlu = true;
        public bool Anahtar;
        public bool OtoSayi;
        public string[] Secenekler;          // AlanTuru.Secim için sabit liste
        public string KaynakSorgu;           // AlanTuru.Iliski için: "deger" ve "metin" sütunlarını döndüren SELECT
        public string Desen;                 // Regex doğrulaması (isteğe bağlı)
        public string DesenIletisi;
        public string Ipucu;
        internal Control Denetim;
    }

    public class VarlikSayfasi : UserControl
    {
        protected readonly Veritabani Db;
        protected readonly string Tablo;
        protected readonly string ListeSorgusu;
        protected internal readonly List<Alan> Alanlar;
        protected readonly DataGridView Izgara;
        protected readonly Panel EkPanel;
        private readonly string[] gizliKolonlar;
        private readonly TextBox aramaKutusu;
        private readonly Label sayacEtiketi;
        private readonly Label durumEtiketi;
        private DataTable veri;
        protected internal DataRow SeciliSatir;
        private bool doldurma;
        private string sonIleti;

        public event EventHandler VeriDegisti;
        internal DataGridView IzgaraNesnesi { get { return Izgara; } }

        public VarlikSayfasi(Veritabani db, string baslik, string tablo, string listeSorgusu, List<Alan> alanlar, params string[] gizliKolonlar)
        {
            Db = db; Tablo = tablo; ListeSorgusu = listeSorgusu; Alanlar = alanlar; this.gizliKolonlar = gizliKolonlar;
            Dock = DockStyle.Fill;
            BackColor = Tema.ZeminAcik;
            Padding = new Padding(14);
            Font = Tema.Yazi;

            // ---- sağ: düzenleme paneli
            Panel sag = new Panel { Dock = DockStyle.Right, Width = 420, BackColor = Color.White, Padding = new Padding(18, 14, 18, 14) };
            Panel ayirac = new Panel { Dock = DockStyle.Right, Width = 14, BackColor = Tema.ZeminAcik };
            Label formBaslik = new Label { Text = baslik + " Bilgileri", Dock = DockStyle.Top, Height = 34, Font = Tema.Baslik, ForeColor = Tema.Lacivert };
            TableLayoutPanel form = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 2, Padding = new Padding(0, 6, 0, 6) };
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            foreach (Alan a in alanlar)
            {
                Label l = new Label { Text = a.Etiket + (a.Zorunlu && !a.OtoSayi ? " *" : ""), AutoSize = false, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Tema.Gri };
                Control c = DenetimOlustur(a);
                a.Denetim = c;
                form.RowStyles.Add(new RowStyle(SizeType.Absolute, a.Tur == AlanTuru.CokSatir ? 76 : 38));
                form.Controls.Add(l);
                form.Controls.Add(c);
            }

            FlowLayoutPanel dugmeler = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 56, Padding = new Padding(0, 12, 0, 0), WrapContents = true };
            Button yeni = Tema.Dugme("Yeni", Tema.Gri);
            Button ekle = Tema.Dugme("Ekle", Tema.Yesil);
            Button guncelle = Tema.Dugme("Güncelle", Tema.Mavi);
            Button sil = Tema.Dugme("Sil", Tema.Kirmizi);
            dugmeler.Controls.AddRange(new Control[] { yeni, ekle, guncelle, sil });
            yeni.Click += delegate { Temizle(); };
            ekle.Click += delegate { Ekle(); };
            guncelle.Click += delegate { Guncelle(); };
            sil.Click += delegate { Sil(); };

            durumEtiketi = new Label { Dock = DockStyle.Top, Height = 40, ForeColor = Tema.Gri, Text = "" };
            EkPanel = new Panel { Dock = DockStyle.Fill };

            sag.Controls.Add(EkPanel);
            sag.Controls.Add(durumEtiketi);
            sag.Controls.Add(dugmeler);
            sag.Controls.Add(form);
            sag.Controls.Add(formBaslik);

            // ---- sol: arama + tablo
            Panel sol = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(12) };
            Panel ust = new Panel { Dock = DockStyle.Top, Height = 44 };
            Label ara = new Label { Text = "Ara:", AutoSize = true, Location = new Point(0, 11), ForeColor = Tema.Gri };
            aramaKutusu = new TextBox { Location = new Point(44, 7), Width = 300 };
            sayacEtiketi = new Label { AutoSize = true, Location = new Point(360, 11), ForeColor = Tema.Gri };
            ust.Controls.AddRange(new Control[] { ara, aramaKutusu, sayacEtiketi });
            Izgara = Tema.Tablo();
            sol.Controls.Add(Izgara);
            sol.Controls.Add(ust);
            aramaKutusu.TextChanged += delegate { FiltreUygula(); };
            Izgara.SelectionChanged += delegate { SecimDegisti(); };
            Izgara.DataBindingComplete += delegate
            {
                foreach (string k in this.gizliKolonlar)
                    if (Izgara.Columns.Contains(k)) Izgara.Columns[k].Visible = false;
            };

            Controls.Add(sol);
            Controls.Add(ayirac);
            Controls.Add(sag);
        }

        private Control DenetimOlustur(Alan a)
        {
            Control c;
            switch (a.Tur)
            {
                case AlanTuru.Secim:
                    ComboBox cb = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
                    cb.Items.AddRange(a.Secenekler);
                    c = cb; break;
                case AlanTuru.Iliski:
                    c = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DisplayMember = "metin", ValueMember = "deger" }; break;
                case AlanTuru.Tarih:
                    c = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd.MM.yyyy" }; break;
                case AlanTuru.Saat:
                    c = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "HH:mm", ShowUpDown = true }; break;
                case AlanTuru.CokSatir:
                    c = new TextBox { Multiline = true, ScrollBars = ScrollBars.Vertical }; break;
                default:
                    TextBox t = new TextBox();
                    if (a.UzunlukSiniri > 0) t.MaxLength = a.UzunlukSiniri;
                    if (a.OtoSayi) { t.ReadOnly = true; t.Text = "(otomatik)"; }
                    c = t; break;
            }
            c.Dock = DockStyle.Fill;
            c.Margin = new Padding(0, 4, 0, 4);
            c.Font = Tema.Yazi;
            return c;
        }

        // ------------------------------------------------------------ veri
        public virtual void Yenile()
        {
            string seciliAnahtar = SeciliAnahtarMetni();
            foreach (Alan a in Alanlar.Where(x => x.Tur == AlanTuru.Iliski))
            {
                ComboBox cb = (ComboBox)a.Denetim;
                object onceki = cb.SelectedValue;
                cb.DataSource = Db.Sorgula(a.KaynakSorgu);
                if (onceki != null) cb.SelectedValue = onceki;
            }
            veri = Db.Sorgula(ListeSorgusu);
            Izgara.DataSource = veri.DefaultView;
            FiltreUygula();
            if (seciliAnahtar != null) SatiriSec(seciliAnahtar);
        }

        private void FiltreUygula()
        {
            if (veri == null) return;
            try { veri.DefaultView.RowFilter = Tema.FiltreIfadesi(veri, aramaKutusu.Text); }
            catch { veri.DefaultView.RowFilter = ""; }
            sayacEtiketi.Text = veri.DefaultView.Count + " / " + veri.Rows.Count + " kayıt";
        }

        private string SeciliAnahtarMetni()
        {
            if (SeciliSatir == null || SeciliSatir.RowState == DataRowState.Detached) return null;
            return string.Join("|", Alanlar.Where(a => a.Anahtar).Select(a => Convert.ToString(SeciliSatir[a.Kolon])).ToArray());
        }

        protected void SatiriSec(string anahtar)
        {
            foreach (DataGridViewRow r in Izgara.Rows)
            {
                DataRowView drv = r.DataBoundItem as DataRowView;
                if (drv == null) continue;
                string k = string.Join("|", Alanlar.Where(a => a.Anahtar).Select(a => Convert.ToString(drv.Row[a.Kolon])).ToArray());
                if (k == anahtar)
                {
                    Izgara.ClearSelection();
                    r.Selected = true;
                    Izgara.CurrentCell = r.Cells.Cast<DataGridViewCell>().First(c => c.Visible);
                    return;
                }
            }
        }

        public void IlkSatiriSec()
        {
            if (Izgara.Rows.Count > 0) { Izgara.ClearSelection(); Izgara.Rows[0].Selected = true; SecimDegisti(); }
        }

        private void SecimDegisti()
        {
            if (doldurma) return;
            DataRowView drv = Izgara.SelectedRows.Count > 0 ? Izgara.SelectedRows[0].DataBoundItem as DataRowView : null;
            SeciliSatir = drv == null ? null : drv.Row;
            if (SeciliSatir == null) return;
            doldurma = true;
            foreach (Alan a in Alanlar)
            {
                object v = SeciliSatir.Table.Columns.Contains(a.Kolon) ? SeciliSatir[a.Kolon] : null;
                DegerYaz(a, v);
            }
            doldurma = false;
            durumEtiketi.ForeColor = Tema.Gri;
            durumEtiketi.Text = "Seçili kaydı güncelleyebilir veya silebilirsiniz.";
            SatirSecildi(SeciliSatir);
        }

        protected virtual void SatirSecildi(DataRow satir) { }
        protected virtual void Temizlendi() { }

        private void DegerYaz(Alan a, object v)
        {
            bool bos = v == null || v is DBNull;
            switch (a.Tur)
            {
                case AlanTuru.Secim: ((ComboBox)a.Denetim).SelectedItem = bos ? null : Convert.ToString(v); break;
                case AlanTuru.Iliski:
                    ComboBox ic = (ComboBox)a.Denetim;
                    if (bos || ic.DataSource == null) ic.SelectedIndex = -1; else ic.SelectedValue = v;
                    break;
                case AlanTuru.Tarih: ((DateTimePicker)a.Denetim).Value = bos ? DateTime.Today : (DateTime)v; break;
                case AlanTuru.Saat:
                    DateTime s = bos ? DateTime.Today.AddHours(9) : DateTime.Today.Add(((DateTime)v).TimeOfDay);
                    ((DateTimePicker)a.Denetim).Value = s; break;
                default: a.Denetim.Text = bos ? (a.OtoSayi ? "(otomatik)" : "") : Convert.ToString(v); break;
            }
        }

        public void Temizle()
        {
            doldurma = true;
            Izgara.ClearSelection();
            SeciliSatir = null;
            foreach (Alan a in Alanlar) DegerYaz(a, null);
            foreach (Alan a in Alanlar.Where(x => x.Tur == AlanTuru.Secim || x.Tur == AlanTuru.Iliski)) ((ComboBox)a.Denetim).SelectedIndex = -1;
            doldurma = false;
            durumEtiketi.ForeColor = Tema.Gri;
            durumEtiketi.Text = "Yeni kayıt için alanları doldurup \"Ekle\"ye basın.";
            Temizlendi();
            Control ilk = Alanlar.Where(x => !x.OtoSayi).Select(x => x.Denetim).FirstOrDefault();
            if (ilk != null) ilk.Focus();
        }

        // Denetimden veritabanına yazılacak değeri okur; hata varsa iletiyi döndürür
        private string DegerOku(Alan a, out object deger)
        {
            deger = null;
            switch (a.Tur)
            {
                case AlanTuru.Secim:
                    deger = ((ComboBox)a.Denetim).SelectedItem as string; break;
                case AlanTuru.Iliski:
                    deger = ((ComboBox)a.Denetim).SelectedValue; break;
                case AlanTuru.Tarih:
                    deger = ((DateTimePicker)a.Denetim).Value.Date; break;
                case AlanTuru.Saat:
                    TimeSpan ts = ((DateTimePicker)a.Denetim).Value.TimeOfDay;
                    deger = new DateTime(1899, 12, 30).Add(new TimeSpan(ts.Hours, ts.Minutes, 0)); break;
                case AlanTuru.Sayi:
                    int n;
                    string ms = a.Denetim.Text.Trim();
                    if (ms.Length == 0) deger = null;
                    else if (int.TryParse(ms, out n)) deger = n;
                    else return a.Etiket + " bir tam sayı olmalıdır.";
                    break;
                default:
                    string m = a.Denetim.Text.Trim();
                    deger = m.Length == 0 ? null : m;
                    if (m.Length > 0 && a.Desen != null && !System.Text.RegularExpressions.Regex.IsMatch(m, a.Desen))
                        return a.DesenIletisi;
                    break;
            }
            if (a.Zorunlu && (deger == null || deger is DBNull))
                return a.Etiket + " alanı boş bırakılamaz.";
            return null;
        }

        private bool Topla(bool anahtarlarDahil, out List<Alan> alanlar, out List<object> degerler)
        {
            alanlar = new List<Alan>(); degerler = new List<object>();
            foreach (Alan a in Alanlar)
            {
                if (a.OtoSayi) continue;
                object v;
                string hata = DegerOku(a, out v);
                if (hata != null) { Uyari(hata); a.Denetim.Focus(); return false; }
                alanlar.Add(a); degerler.Add(v);
            }
            return true;
        }

        internal void Ekle()
        {
            List<Alan> al; List<object> dg;
            if (!Topla(true, out al, out dg)) return;
            string sql = "INSERT INTO [" + Tablo + "] (" + string.Join(", ", al.Select(a => "[" + a.Kolon + "]").ToArray()) +
                         ") VALUES (" + string.Join(", ", al.Select(a => "?").ToArray()) + ")";
            if (Yurut(sql, dg.ToArray(), "Kayıt eklendi."))
            {
                string anahtar = string.Join("|", Alanlar.Where(a => a.Anahtar).Select(a => a.OtoSayi ? "" : Convert.ToString(dg[al.IndexOf(a)])).ToArray());
                if (!Alanlar.Any(a => a.Anahtar && a.OtoSayi)) SatiriSec(anahtar);
                Bildir(sonIleti, Tema.Yesil);
            }
        }

        internal void Guncelle()
        {
            if (SeciliSatir == null) { Uyari("Önce tablodan güncellenecek kaydı seçin."); return; }
            List<Alan> al; List<object> dg;
            if (!Topla(true, out al, out dg)) return;
            List<Alan> anahtarlar = Alanlar.Where(a => a.Anahtar).ToList();
            string sql = "UPDATE [" + Tablo + "] SET " + string.Join(", ", al.Select(a => "[" + a.Kolon + "] = ?").ToArray()) +
                         " WHERE " + string.Join(" AND ", anahtarlar.Select(a => "[" + a.Kolon + "] = ?").ToArray());
            List<object> p = new List<object>(dg);
            foreach (Alan a in anahtarlar) p.Add(SeciliSatir[a.Kolon]);
            string yeniAnahtar = string.Join("|", anahtarlar.Select(a => a.OtoSayi ? Convert.ToString(SeciliSatir[a.Kolon]) : Convert.ToString(dg[al.IndexOf(a)])).ToArray());
            if (Yurut(sql, p.ToArray(), "Kayıt güncellendi.")) { SatiriSec(yeniAnahtar); Bildir(sonIleti, Tema.Yesil); }
        }

        internal void Sil()
        {
            if (SeciliSatir == null) { Uyari("Önce tablodan silinecek kaydı seçin."); return; }
            string ozet = string.Join(" ", Alanlar.Where(a => !a.OtoSayi).Take(3).Select(a => SeciliSatir[a.Kolon] is DateTime ? ((DateTime)SeciliSatir[a.Kolon]).ToString("dd.MM.yyyy") : Convert.ToString(SeciliSatir[a.Kolon])).ToArray());
            if (Bildirim.Goster(this, "Seçili kayıt silinsin mi?\n\n" + ozet, "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            List<Alan> anahtarlar = Alanlar.Where(a => a.Anahtar).ToList();
            string sql = "DELETE FROM [" + Tablo + "] WHERE " + string.Join(" AND ", anahtarlar.Select(a => "[" + a.Kolon + "] = ?").ToArray());
            if (Yurut(sql, anahtarlar.Select(a => SeciliSatir[a.Kolon]).ToArray(), "Kayıt silindi.")) { Temizle(); Bildir(sonIleti, Tema.Yesil); }
        }

        protected bool Yurut(string sql, object[] p, string basariIletisi)
        {
            try
            {
                int n = Db.Calistir(sql, p);
                Yenile();
                sonIleti = basariIletisi + " (" + n + " satır etkilendi)";
                Bildir(sonIleti, Tema.Yesil);
                if (VeriDegisti != null) VeriDegisti(this, EventArgs.Empty);
                return true;
            }
            catch (Exception ex)
            {
                Bildirim.Goster(this, Veritabani.HataMetni(ex), "İşlem yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        protected void Bildir(string metin, Color renk) { durumEtiketi.ForeColor = renk; durumEtiketi.Text = metin; }
        protected void Uyari(string metin) { Bildirim.Goster(this, metin, "Eksik veya hatalı bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information); }
        protected void DigerleriniBilgilendir() { if (VeriDegisti != null) VeriDegisti(this, EventArgs.Empty); }
    }
}
