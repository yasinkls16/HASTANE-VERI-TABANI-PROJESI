// İleti kutuları için tek giriş noktası (otomatik testte iletiler günlüğe yazılır)
using System.Text;
using System.Windows.Forms;

namespace HastaneYonetim
{
    public static class Bildirim
    {
        public static bool TestModu;
        public static readonly StringBuilder Gunluk = new StringBuilder();

        public static DialogResult Goster(IWin32Window sahip, string metin, string baslik, MessageBoxButtons dugmeler, MessageBoxIcon simge)
        {
            if (TestModu)
            {
                Gunluk.AppendLine("    [ileti] " + baslik + ": " + metin.Replace("\n", " ").Replace("\r", ""));
                return dugmeler == MessageBoxButtons.YesNo ? DialogResult.Yes : DialogResult.OK;
            }
            return sahip == null ? MessageBox.Show(metin, baslik, dugmeler, simge) : MessageBox.Show(sahip, metin, baslik, dugmeler, simge);
        }

        public static DialogResult Goster(string metin, string baslik, MessageBoxButtons dugmeler, MessageBoxIcon simge)
        {
            return Goster(null, metin, baslik, dugmeler, simge);
        }
    }
}
