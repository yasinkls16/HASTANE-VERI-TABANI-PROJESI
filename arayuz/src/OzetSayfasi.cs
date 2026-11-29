// Özet (gösterge) ekranı: kayıt sayıları, poliklinik istatistikleri, son muayeneler
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace HastaneYonetim
{
    public class OzetSayfasi : UserControl
    {
        private readonly Veritabani db;
        private readonly Label[] sayilar = new Label[4];
        private readonly DataGridView poliklinikIzgara;
        private readonly DataGridView muayeneIzgara;

        private static readonly string[] kartBasliklari = { "Poliklinik", "Doktor", "Hasta", "Muayene" };
        private static readonly string[] kartTablolari = { "poliklinik", "doktor", "hasta", "muayene" };
        private static readonly Color[] kartRenkleri = { Color.FromArgb(37, 99, 235), Color.FromArgb(22, 163, 74), Color.FromArgb(217, 119, 6), Color.FromArgb(147, 51, 234) };

        public OzetSayfasi(Veritabani db)
        {
            this.db = db;
            Dock = DockStyle.Fill;
            BackColor = Tema.ZeminAcik;
            Padding = new Padding(14);

            TableLayoutPanel kartlar = new TableLayoutPanel { Dock = DockStyle.Top, Height = 120, ColumnCount = 4, RowCount = 1 };
            for (int i = 0; i < 4; i++)
            {
                kartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
                Panel kart = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(i == 0 ? 0 : 7, 0, i == 3 ? 0 : 7, 0) };
                Panel serit = new Panel { Dock = DockStyle.Left, Width = 6, BackColor = kartRenkleri[i] };
                Label b = new Label { Text = kartBasliklari[i] + " sayısı", Location = new Point(22, 14), AutoSize = true, ForeColor = Tema.Gri, Font = Tema.YaziKalin };
                sayilar[i] = new Label { Text = "-", Location = new Point(18, 40), AutoSize = true, Font = Tema.BuyukSayi, ForeColor = kartRenkleri[i] };
                kart.Controls.AddRange(new Control[] { serit, b, sayilar[i] });
                kartlar.Controls.Add(kart, i, 0);
            }

            TableLayoutPanel alt = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(0, 14, 0, 0) };
            alt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
            alt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
            poliklinikIzgara = Tema.Tablo();
            muayeneIzgara = Tema.Tablo();
            alt.Controls.Add(Kutu("Poliklinik bazında doktor ve muayene sayıları", poliklinikIzgara, new Padding(0, 0, 7, 0)), 0, 0);
            alt.Controls.Add(Kutu("Son muayeneler", muayeneIzgara, new Padding(7, 0, 0, 0)), 1, 0);

            Controls.Add(alt);
            Controls.Add(kartlar);
        }

        private static Control Kutu(string baslik, Control icerik, Padding kenar)
        {
            Panel p = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(12), Margin = kenar };
            Label l = new Label { Text = baslik, Dock = DockStyle.Top, Height = 32, Font = Tema.Baslik, ForeColor = Tema.Lacivert };
            p.Controls.Add(icerik);
            p.Controls.Add(l);
            return p;
        }

        public void Yenile()
        {
            for (int i = 0; i < 4; i++)
                sayilar[i].Text = Convert.ToString(db.Deger("SELECT Count(*) FROM [" + kartTablolari[i] + "]"));

            poliklinikIzgara.DataSource = db.Sorgula(
                "SELECT p.poliklinik_adi, IIf(IsNull(a.doktor_sayisi), 0, a.doktor_sayisi) AS doktor_sayisi, " +
                "IIf(IsNull(b.muayene_sayisi), 0, b.muayene_sayisi) AS muayene_sayisi " +
                "FROM (poliklinik AS p LEFT JOIN (SELECT poliklinik_no, Count(*) AS doktor_sayisi FROM doktor GROUP BY poliklinik_no) AS a " +
                "ON p.poliklinik_no = a.poliklinik_no) " +
                "LEFT JOIN (SELECT d.poliklinik_no, Count(*) AS muayene_sayisi FROM muayene AS m INNER JOIN doktor AS d ON m.doktor_tc = d.doktor_tc GROUP BY d.poliklinik_no) AS b " +
                "ON p.poliklinik_no = b.poliklinik_no " +
                "ORDER BY p.poliklinik_no");

            muayeneIzgara.DataSource = db.Sorgula(
                "SELECT TOP 10 m.muayene_tarihi, m.muayene_saati, h.ad & ' ' & h.soyad AS hasta, d.ad & ' ' & d.soyad AS doktor, m.tani " +
                "FROM (muayene AS m INNER JOIN hasta AS h ON m.hasta_tc = h.hasta_tc) INNER JOIN doktor AS d ON m.doktor_tc = d.doktor_tc " +
                "ORDER BY m.muayene_tarihi DESC, m.muayene_saati DESC, m.muayene_no DESC");
        }
    }
}
