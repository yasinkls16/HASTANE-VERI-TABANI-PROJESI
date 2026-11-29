// Ortak renkler, yazı tipleri ve denetim biçimlendirme yardımcıları
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace HastaneYonetim
{
    public static class Tema
    {
        public static readonly Color Lacivert = Color.FromArgb(30, 58, 138);
        public static readonly Color Mavi = Color.FromArgb(37, 99, 235);
        public static readonly Color Yesil = Color.FromArgb(22, 163, 74);
        public static readonly Color Kirmizi = Color.FromArgb(220, 38, 38);
        public static readonly Color Turuncu = Color.FromArgb(217, 119, 6);
        public static readonly Color Gri = Color.FromArgb(100, 116, 139);
        public static readonly Color ZeminAcik = Color.FromArgb(248, 250, 252);
        public static readonly Color Cizgi = Color.FromArgb(226, 232, 240);

        public static readonly Font Yazi = new Font("Segoe UI", 10f);
        public static readonly Font YaziKalin = new Font("Segoe UI Semibold", 10f);
        public static readonly Font Baslik = new Font("Segoe UI Semibold", 13f);
        public static readonly Font BuyukSayi = new Font("Segoe UI", 26f, FontStyle.Bold);
        public static readonly Font Kod = new Font("Consolas", 10f);

        // Sütun adlarının ekranda görünecek Türkçe karşılıkları
        public static readonly Dictionary<string, string> Basliklar = new Dictionary<string, string>
        {
            { "poliklinik_no", "Poliklinik No" }, { "poliklinik_adi", "Poliklinik" }, { "doktor_sayisi", "Doktor Sayısı" },
            { "muayene_sayisi", "Muayene Sayısı" }, { "doktor_tc", "Doktor TC" }, { "hasta_tc", "Hasta TC" },
            { "ad", "Ad" }, { "soyad", "Soyad" }, { "uzmanlik_alani", "Uzmanlık Alanı" }, { "cinsiyet", "Cinsiyet" },
            { "dogum_tarihi", "Doğum Tarihi" }, { "yas", "Yaş" }, { "medeni_durum", "Medeni Durum" }, { "kan_grubu", "Kan Grubu" },
            { "adres", "Adres" }, { "telefon_no", "Telefon" }, { "telefonlar", "Telefonlar" }, { "muayene_no", "No" },
            { "muayene_tarihi", "Tarih" }, { "muayene_saati", "Saat" }, { "saat", "Saat" }, { "tani", "Tanı" }, { "recete", "Reçete" },
            { "hasta", "Hasta" }, { "doktor", "Doktor" }, { "telefon_sayisi", "Tel. Sayısı" }
        };

        public static Button Dugme(string metin, Color renk)
        {
            Button b = new Button();
            b.Text = metin;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = renk;
            b.ForeColor = Color.White;
            b.Font = YaziKalin;
            b.Height = 36;
            b.Cursor = Cursors.Hand;
            b.Margin = new Padding(0, 0, 6, 0);
            b.AutoSize = true;
            b.AutoSizeMode = AutoSizeMode.GrowOnly;
            b.MinimumSize = new Size(84, 36);
            b.Padding = new Padding(10, 0, 10, 0);
            return b;
        }

        public static DataGridView Tablo()
        {
            DataGridView g = new DataGridView();
            g.Dock = DockStyle.Fill;
            g.ReadOnly = true;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;
            g.MultiSelect = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.RowHeadersVisible = false;
            g.BackgroundColor = Color.White;
            g.BorderStyle = BorderStyle.None;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.GridColor = Cizgi;
            g.Font = Yazi;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersDefaultCellStyle.BackColor = Lacivert;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = YaziKalin;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Lacivert;
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 0, 0, 0);
            g.ColumnHeadersHeight = 36;
            g.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.RowTemplate.Height = 30;
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(191, 219, 254);
            g.DefaultCellStyle.SelectionForeColor = Color.Black;
            g.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            g.AlternatingRowsDefaultCellStyle.BackColor = ZeminAcik;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.DataBindingComplete += delegate { Bicimle(g); };
            return g;
        }

        public static void Bicimle(DataGridView g)
        {
            foreach (DataGridViewColumn c in g.Columns)
            {
                string b;
                if (Basliklar.TryGetValue(c.DataPropertyName, out b)) c.HeaderText = b;
                string ad = c.DataPropertyName;
                if (ad == "muayene_saati") c.DefaultCellStyle.Format = "HH:mm";
                else if (c.ValueType == typeof(DateTime)) c.DefaultCellStyle.Format = "dd.MM.yyyy";
                if (ad == "adres" || ad == "recete" || ad == "tani" || ad == "telefonlar") c.FillWeight = 180;
                else if (ad.EndsWith("_no") || ad == "yas" || ad == "cinsiyet" || ad.EndsWith("_sayisi")) c.FillWeight = 60;
                else c.FillWeight = 100;
                if (ad.EndsWith("_tc")) c.MinimumWidth = 108;
                else if (ad == "cinsiyet" || ad == "telefon_sayisi") c.MinimumWidth = 84;
                else if (ad == "dogum_tarihi" || ad == "medeni_durum" || ad == "kan_grubu") c.MinimumWidth = 104;
                c.SortMode = DataGridViewColumnSortMode.Automatic;
            }
        }

        public static string FiltreIfadesi(DataTable dt, string metin)
        {
            if (string.IsNullOrWhiteSpace(metin)) return "";
            string m = metin.Replace("'", "''").Replace("[", "[[]").Replace("*", "[*]").Replace("%", "[%]");
            List<string> kosullar = new List<string>();
            foreach (DataColumn c in dt.Columns)
                kosullar.Add("Convert([" + c.ColumnName + "], 'System.String') LIKE '%" + m + "%'");
            return string.Join(" OR ", kosullar.ToArray());
        }
    }
}
