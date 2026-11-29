// Hasta ekranı: genel CRUD ekranına çok değerli "telefon" niteliği için alt bölüm ekler
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace HastaneYonetim
{
    public class HastaSayfasi : VarlikSayfasi
    {
        internal readonly ListBox telefonListesi;
        internal readonly TextBox telefonKutusu;
        private readonly GroupBox grup;

        public HastaSayfasi(Veritabani db, string listeSorgusu, List<Alan> alanlar)
            : base(db, "Hasta", "hasta", listeSorgusu, alanlar)
        {
            grup = new GroupBox { Text = "Telefon Numaraları (çok değerli nitelik)", Dock = DockStyle.Top, Height = 170, ForeColor = Tema.Lacivert, Font = Tema.YaziKalin, Padding = new Padding(10) };
            telefonListesi = new ListBox { Dock = DockStyle.Fill, Font = Tema.Yazi, IntegralHeight = false, ForeColor = Color.Black };
            Panel alt = new Panel { Dock = DockStyle.Bottom, Height = 44, Padding = new Padding(0, 6, 0, 0) };
            telefonKutusu = new TextBox { Width = 150, MaxLength = 11, Location = new Point(0, 10), Font = Tema.Yazi, ForeColor = Color.Black };
            Button ekle = Tema.Dugme("+ Ekle", Tema.Yesil); ekle.Location = new Point(160, 6); ekle.MinimumSize = new Size(80, 32); ekle.Height = 32;
            Button sil = Tema.Dugme("Sil", Tema.Kirmizi); sil.Location = new Point(250, 6); sil.MinimumSize = new Size(70, 32); sil.Height = 32;
            alt.Controls.AddRange(new Control[] { telefonKutusu, ekle, sil });
            grup.Controls.Add(telefonListesi);
            grup.Controls.Add(alt);
            EkPanel.Controls.Add(grup);
            grup.Enabled = false;

            ekle.Click += delegate { TelefonEkle(); };
            sil.Click += delegate { TelefonSil(); };
            telefonKutusu.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { TelefonEkle(); e.SuppressKeyPress = true; } };
        }

        private string SeciliTc { get { return SeciliSatir == null ? null : Convert.ToString(SeciliSatir["hasta_tc"]); } }

        protected override void SatirSecildi(DataRow satir)
        {
            grup.Enabled = true;
            TelefonlariYukle();
        }

        protected override void Temizlendi()
        {
            telefonListesi.Items.Clear();
            grup.Enabled = false;
        }

        private void TelefonlariYukle()
        {
            telefonListesi.Items.Clear();
            if (SeciliTc == null) return;
            foreach (DataRow r in Db.Sorgula("SELECT telefon_no FROM hasta_telefon WHERE hasta_tc = ? ORDER BY telefon_no", SeciliTc).Rows)
                telefonListesi.Items.Add(r[0]);
        }

        internal void TelefonEkle()
        {
            if (SeciliTc == null) { Uyari("Önce bir hasta seçin (yeni hastayı önce kaydedin)."); return; }
            string no = telefonKutusu.Text.Trim();
            if (!Regex.IsMatch(no, "^0[0-9]{10}$")) { Uyari("Telefon numarası 0 ile başlayan 11 haneli olmalıdır (ör. 05321234567)."); return; }
            try
            {
                Db.Calistir("INSERT INTO hasta_telefon (hasta_tc, telefon_no) VALUES (?, ?)", SeciliTc, no);
                telefonKutusu.Clear();
                TelefonlariYukle();
                Yenile();
                Bildir("Telefon eklendi.", Tema.Yesil);
                DigerleriniBilgilendir();
            }
            catch (Exception ex) { Bildirim.Goster(this, Veritabani.HataMetni(ex), "Telefon eklenemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        internal void TelefonSil()
        {
            if (SeciliTc == null || telefonListesi.SelectedItem == null) { Uyari("Silinecek telefon numarasını listeden seçin."); return; }
            string no = Convert.ToString(telefonListesi.SelectedItem);
            if (Bildirim.Goster(this, no + " numarası silinsin mi?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            Db.Calistir("DELETE FROM hasta_telefon WHERE hasta_tc = ? AND telefon_no = ?", SeciliTc, no);
            TelefonlariYukle();
            Yenile();
            Bildir("Telefon silindi.", Tema.Yesil);
            DigerleriniBilgilendir();
        }
    }
}
