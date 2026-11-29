// Hastane Yönetim Sistemi – VTYS dersi proje arayüzü (Soru 6, bonus)
// Dil/platform: C# 5, .NET Framework 4.x Windows Forms, veritabanı: Microsoft Access (.accdb) – OLE DB (ACE)
using System;
using System.Windows.Forms;

namespace HastaneYonetim
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.ThreadException += (s, e) =>
                Bildirim.Goster(Veritabani.HataMetni(e.Exception), "Beklenmeyen hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

            string yol = Veritabani.VeritabaniBul();
            if (yol == null)
            {
                using (OpenFileDialog d = new OpenFileDialog())
                {
                    d.Title = "hastane.accdb veritabanı dosyasını seçin";
                    d.Filter = "Access veritabanı (*.accdb)|*.accdb";
                    if (d.ShowDialog() != DialogResult.OK) return;
                    yol = d.FileName;
                }
            }

            Veritabani db;
            try { db = new Veritabani(yol); }
            catch (Exception ex)
            {
                Bildirim.Goster(ex.Message, "Hastane Yönetim Sistemi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            AnaForm form = new AnaForm(db);
            if (args.Length == 3 && args[0] == "--test")
            {
                // Uyarı: test, verilen veritabanını değiştirir; yalnızca bir kopya üzerinde çalıştırın.
                form.Dispose();
                db = new Veritabani(args[1]);
                form = new AnaForm(db);
                form.StartPosition = FormStartPosition.Manual;
                form.Location = new System.Drawing.Point(-4000, -4000);
                form.ShowInTaskbar = false;
                Bildirim.TestModu = true;
                form.Show();
                Application.DoEvents();
                OtomatikTest.Calistir(form, db, args[2]);
                form.Close();
                return;
            }
            if (args.Length == 2 && args[0] == "--ekran-goruntusu")
            {
                form.StartPosition = FormStartPosition.Manual;
                form.Location = new System.Drawing.Point(-4000, -4000);
                form.ShowInTaskbar = false;
                form.Show();
                Application.DoEvents();
                form.EkranGoruntuleriniKaydet(args[1]);
                form.Close();
                return;
            }
            Application.Run(form);
        }
    }
}
