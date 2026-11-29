// Sorgular ekranı: .accdb içindeki kayıtlı Soru 5 sorgularını listeler ve çalıştırır
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HastaneYonetim
{
    public class SorguSayfasi : UserControl
    {
        private readonly Veritabani db;
        internal readonly ListBox liste;
        private readonly TextBox sqlKutusu;
        internal readonly DataGridView sonuc;
        private readonly Label bilgi;
        private readonly Button calistir;
        public event EventHandler VeriDegisti;

        public SorguSayfasi(Veritabani db)
        {
            this.db = db;
            Dock = DockStyle.Fill;
            BackColor = Tema.ZeminAcik;
            Padding = new Padding(14);

            Panel sol = new Panel { Dock = DockStyle.Left, Width = 360, BackColor = Color.White, Padding = new Padding(12) };
            Label lb = new Label { Text = "Kayıtlı Sorgular (Soru 5)", Dock = DockStyle.Top, Height = 32, Font = Tema.Baslik, ForeColor = Tema.Lacivert };
            liste = new ListBox { Dock = DockStyle.Fill, Font = Tema.Yazi, IntegralHeight = false, BorderStyle = BorderStyle.None, DrawMode = DrawMode.OwnerDrawFixed, ItemHeight = 30 };
            liste.DrawItem += ListeCiz;
            Label aciklama = new Label
            {
                Dock = DockStyle.Bottom, Height = 70, ForeColor = Tema.Gri,
                Text = "SELECT sorguları doğrudan çalışır. UPDATE ve DELETE sorguları verileri kalıcı olarak değiştirir; çalıştırmadan önce onay istenir."
            };
            sol.Controls.Add(liste);
            sol.Controls.Add(aciklama);
            sol.Controls.Add(lb);

            Panel ayirac = new Panel { Dock = DockStyle.Left, Width = 14 };

            Panel sag = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(12) };
            Panel ust = new Panel { Dock = DockStyle.Top, Height = 190 };
            Label ls = new Label { Text = "SQL", Dock = DockStyle.Top, Height = 28, Font = Tema.Baslik, ForeColor = Tema.Lacivert };
            sqlKutusu = new TextBox { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Font = Tema.Kod, BackColor = Color.FromArgb(241, 245, 249) };
            FlowLayoutPanel dugmeler = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 48, Padding = new Padding(0, 8, 0, 0) };
            calistir = Tema.Dugme("Çalıştır", Tema.Yesil);
            bilgi = new Label { AutoSize = true, ForeColor = Tema.Gri, Margin = new Padding(8, 9, 0, 0) };
            dugmeler.Controls.Add(calistir);
            dugmeler.Controls.Add(bilgi);
            ust.Controls.Add(sqlKutusu);
            ust.Controls.Add(dugmeler);
            ust.Controls.Add(ls);
            sonuc = Tema.Tablo();
            Label lr = new Label { Text = "Sonuç", Dock = DockStyle.Top, Height = 32, Font = Tema.Baslik, ForeColor = Tema.Lacivert, Padding = new Padding(0, 6, 0, 0) };
            sag.Controls.Add(sonuc);
            sag.Controls.Add(lr);
            sag.Controls.Add(ust);

            Controls.Add(sag);
            Controls.Add(ayirac);
            Controls.Add(sol);

            liste.SelectedIndexChanged += delegate { Secildi(); };
            liste.DoubleClick += delegate { Calistir(); };
            calistir.Click += delegate { Calistir(); };
        }

        private void ListeCiz(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            Veritabani.KayitliSorgu k = (Veritabani.KayitliSorgu)liste.Items[e.Index];
            bool secili = (e.State & DrawItemState.Selected) != 0;
            e.Graphics.FillRectangle(new SolidBrush(secili ? Color.FromArgb(191, 219, 254) : Color.White), e.Bounds);
            Color renk = k.Ad.Contains("_SELECT_") ? Tema.Mavi : k.Ad.Contains("_UPDATE_") ? Tema.Turuncu : Tema.Kirmizi;
            string tur = k.Ad.Contains("_SELECT_") ? "SELECT" : k.Ad.Contains("_UPDATE_") ? "UPDATE" : "DELETE";
            Rectangle etiket = new Rectangle(e.Bounds.X + 4, e.Bounds.Y + 6, 62, e.Bounds.Height - 12);
            e.Graphics.FillRectangle(new SolidBrush(renk), etiket);
            TextRenderer.DrawText(e.Graphics, tur, new Font("Segoe UI", 8f, FontStyle.Bold), etiket, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            string ad = GorunenAd(k.Ad);
            TextRenderer.DrawText(e.Graphics, ad, Tema.Yazi, new Rectangle(e.Bounds.X + 74, e.Bounds.Y, e.Bounds.Width - 76, e.Bounds.Height), Color.Black, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        private static readonly Dictionary<string, string> adlar = new Dictionary<string, string>
        {
            { "S5_SELECT_1", "1. Doktorlar ve poliklinikleri" }, { "S5_SELECT_2", "2. Poliklinik başına doktor sayısı" },
            { "S5_SELECT_3", "3. Hastaların yaşları" }, { "S5_SELECT_4", "4. Hastanın muayene geçmişi" },
            { "S5_SELECT_5", "5. Birden fazla telefonu olanlar" }, { "S5_SELECT_6", "6. Hiç muayene olmamış hastalar" },
            { "S5_UPDATE_1", "1. Hasta adres / medeni durum" }, { "S5_UPDATE_2", "2. Muayeneyi bir hafta ertele" },
            { "S5_UPDATE_3", "3. Kardiyoloji uzmanlık adı" }, { "S5_DELETE_1", "1. Hastanın telefonunu sil" },
            { "S5_DELETE_2", "2. Eski muayeneleri sil" }, { "S5_DELETE_3", "3. Muayenesi olmayan hastaları sil" }
        };

        private static string GorunenAd(string ad)
        {
            string k = ad.Length >= 11 ? ad.Substring(0, 11) : ad;
            string g;
            return adlar.TryGetValue(k, out g) ? g : ad;
        }

        public void Yenile()
        {
            object secili = liste.SelectedItem == null ? null : ((Veritabani.KayitliSorgu)liste.SelectedItem).Ad;
            liste.Items.Clear();
            List<Veritabani.KayitliSorgu> sorgular = db.KayitliSorgular().Where(k => k.Ad.StartsWith("S5_")).ToList();
            string[] sira = { "_SELECT_", "_UPDATE_", "_DELETE_" };
            foreach (string s in sira)
                foreach (Veritabani.KayitliSorgu k in sorgular.Where(x => x.Ad.Contains(s))) liste.Items.Add(k);
            for (int i = 0; i < liste.Items.Count; i++)
                if (((Veritabani.KayitliSorgu)liste.Items[i]).Ad.Equals(secili)) liste.SelectedIndex = i;
        }

        public void Sec(int indeks) { if (indeks < liste.Items.Count) liste.SelectedIndex = indeks; }

        private void Secildi()
        {
            Veritabani.KayitliSorgu k = liste.SelectedItem as Veritabani.KayitliSorgu;
            if (k == null) return;
            sqlKutusu.Text = k.Sql.Replace("\r\n", "\n").Replace("\n", "\r\n").Trim();
            calistir.BackColor = k.Secim ? Tema.Yesil : Tema.Kirmizi;
            calistir.Text = k.Secim ? "Çalıştır" : "Çalıştır (veriyi değiştirir)";
            bilgi.Text = k.Ad;
            sonuc.DataSource = null;
        }

        public void Calistir()
        {
            Veritabani.KayitliSorgu k = liste.SelectedItem as Veritabani.KayitliSorgu;
            if (k == null) return;
            try
            {
                if (k.Secim)
                {
                    List<object> p = new List<object>();
                    foreach (string ad in k.Parametreler)
                    {
                        string v = GirdiKutusu.Sor(FindForm(), "Parametre", ad, "12345678950");
                        if (v == null) return;
                        p.Add(v);
                    }
                    DataTable dt = db.KayitliSecimCalistir(k, p.ToArray());
                    sonuc.DataSource = dt;
                    bilgi.Text = dt.Rows.Count + " satır döndü.";
                }
                else
                {
                    if (Bildirim.Goster(FindForm(), "Bu sorgu veritabanındaki verileri kalıcı olarak değiştirecek.\n\n" + k.Ad + "\n\nDevam edilsin mi?",
                        "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
                    int n = db.KayitliEylemCalistir(k);
                    bilgi.Text = n + " satır etkilendi.";
                    Bildirim.Goster(FindForm(), n + " satır etkilendi.", "Sorgu çalıştırıldı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    if (VeriDegisti != null) VeriDegisti(this, EventArgs.Empty);
                }
            }
            catch (Exception ex)
            {
                Bildirim.Goster(FindForm(), Veritabani.HataMetni(ex), "Sorgu çalıştırılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }

    // Basit metin girişi penceresi
    public static class GirdiKutusu
    {
        public static string Sor(IWin32Window sahip, string baslik, string soru, string varsayilan)
        {
            using (Form f = new Form())
            {
                f.Text = baslik; f.FormBorderStyle = FormBorderStyle.FixedDialog; f.MinimizeBox = false; f.MaximizeBox = false;
                f.StartPosition = FormStartPosition.CenterParent; f.ClientSize = new Size(380, 140); f.Font = Tema.Yazi;
                Label l = new Label { Text = soru, Location = new Point(16, 16), AutoSize = true };
                TextBox t = new TextBox { Text = varsayilan, Location = new Point(16, 44), Width = 346 };
                Button tamam = Tema.Dugme("Tamam", Tema.Yesil); tamam.Location = new Point(176, 88); tamam.DialogResult = DialogResult.OK;
                Button iptal = Tema.Dugme("İptal", Tema.Gri); iptal.Location = new Point(276, 88); iptal.DialogResult = DialogResult.Cancel;
                f.Controls.AddRange(new Control[] { l, t, tamam, iptal });
                f.AcceptButton = tamam; f.CancelButton = iptal;
                return f.ShowDialog(sahip) == DialogResult.OK ? t.Text.Trim() : null;
            }
        }
    }
}
