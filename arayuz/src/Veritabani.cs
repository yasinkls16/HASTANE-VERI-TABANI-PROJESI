// Hastane Yönetim Sistemi – Access (.accdb) veritabanı erişim katmanı (OLE DB / ACE)
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;

namespace HastaneYonetim
{
    public class Veritabani
    {
        public string Yol { get; private set; }
        private readonly string baglantiMetni;

        public Veritabani(string yol)
        {
            Yol = yol;
            string hata = null;
            foreach (string saglayici in new[] { "Microsoft.ACE.OLEDB.16.0", "Microsoft.ACE.OLEDB.12.0" })
            {
                string metin = "Provider=" + saglayici + ";Data Source=" + yol + ";Persist Security Info=False;";
                try
                {
                    using (OleDbConnection c = new OleDbConnection(metin)) { c.Open(); }
                    baglantiMetni = metin;
                    return;
                }
                catch (Exception ex) { hata = ex.Message; }
            }
            throw new InvalidOperationException(
                "Veritabanına bağlanılamadı.\n\n" + hata +
                "\n\nBilgisayarda Microsoft Access veya 'Microsoft Access Database Engine 2016 Redistributable' " +
                "(uygulamayla aynı bit sürümünde: 64 bit) kurulu olmalıdır.");
        }

        public OleDbConnection Ac()
        {
            OleDbConnection c = new OleDbConnection(baglantiMetni);
            c.Open();
            return c;
        }

        private static void ParametreEkle(OleDbCommand cmd, object[] parametreler)
        {
            if (parametreler == null) return;
            for (int i = 0; i < parametreler.Length; i++)
            {
                object v = parametreler[i] ?? DBNull.Value;
                OleDbParameter p = new OleDbParameter("p" + i, v);
                if (v is DateTime) p.OleDbType = OleDbType.Date;
                else if (v is int) p.OleDbType = OleDbType.Integer;
                else if (v is string) p.OleDbType = OleDbType.VarWChar;
                cmd.Parameters.Add(p);
            }
        }

        public DataTable Sorgula(string sql, params object[] parametreler)
        {
            using (OleDbConnection c = Ac())
            using (OleDbCommand cmd = new OleDbCommand(sql, c))
            {
                ParametreEkle(cmd, parametreler);
                DataTable dt = new DataTable();
                using (OleDbDataAdapter da = new OleDbDataAdapter(cmd)) { da.Fill(dt); }
                return dt;
            }
        }

        public object Deger(string sql, params object[] parametreler)
        {
            using (OleDbConnection c = Ac())
            using (OleDbCommand cmd = new OleDbCommand(sql, c))
            {
                ParametreEkle(cmd, parametreler);
                return cmd.ExecuteScalar();
            }
        }

        public int Calistir(string sql, params object[] parametreler)
        {
            using (OleDbConnection c = Ac())
            using (OleDbCommand cmd = new OleDbCommand(sql, c))
            {
                ParametreEkle(cmd, parametreler);
                return cmd.ExecuteNonQuery();
            }
        }

        // ---------------------------------------------------------- kayıtlı sorgular
        public class KayitliSorgu
        {
            public string Ad;
            public string Sql;
            public bool Secim;          // SELECT sorgusu mu?
            public List<string> Parametreler = new List<string>();
            public override string ToString() { return Ad; }
        }

        public List<KayitliSorgu> KayitliSorgular()
        {
            List<KayitliSorgu> liste = new List<KayitliSorgu>();
            using (OleDbConnection c = Ac())
            {
                DataTable gorunumler = c.GetOleDbSchemaTable(OleDbSchemaGuid.Views, null);
                foreach (DataRow r in gorunumler.Rows)
                    liste.Add(new KayitliSorgu { Ad = (string)r["TABLE_NAME"], Sql = Convert.ToString(r["VIEW_DEFINITION"]), Secim = true });
                DataTable yordamlar = c.GetOleDbSchemaTable(OleDbSchemaGuid.Procedures, null);
                foreach (DataRow r in yordamlar.Rows)
                {
                    KayitliSorgu k = new KayitliSorgu { Ad = (string)r["PROCEDURE_NAME"], Sql = Convert.ToString(r["PROCEDURE_DEFINITION"]) };
                    string bas = k.Sql.TrimStart().ToUpperInvariant();
                    k.Secim = bas.StartsWith("SELECT") || (bas.StartsWith("PARAMETERS") && bas.Contains("SELECT") &&
                              !bas.Contains("UPDATE ") && !bas.Contains("DELETE ") && !bas.Contains("INSERT "));
                    if (bas.StartsWith("PARAMETERS"))
                    {
                        string bolum = k.Sql.Substring(0, k.Sql.IndexOf(';'));
                        int i = 0;
                        while ((i = bolum.IndexOf('[', i)) >= 0)
                        {
                            int j = bolum.IndexOf(']', i);
                            k.Parametreler.Add(bolum.Substring(i + 1, j - i - 1));
                            i = j + 1;
                        }
                    }
                    liste.Add(k);
                }
            }
            liste.Sort((a, b) => string.CompareOrdinal(a.Ad, b.Ad));
            return liste;
        }

        public DataTable KayitliSecimCalistir(KayitliSorgu s, object[] parametreler)
        {
            using (OleDbConnection c = Ac())
            using (OleDbCommand cmd = c.CreateCommand())
            {
                if (s.Parametreler.Count > 0)
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "[" + s.Ad + "]";
                    ParametreEkle(cmd, parametreler);
                }
                else cmd.CommandText = "SELECT * FROM [" + s.Ad + "]";
                DataTable dt = new DataTable();
                using (OleDbDataAdapter da = new OleDbDataAdapter(cmd)) { da.Fill(dt); }
                return dt;
            }
        }

        public int KayitliEylemCalistir(KayitliSorgu s)
        {
            using (OleDbConnection c = Ac())
            using (OleDbCommand cmd = c.CreateCommand())
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[" + s.Ad + "]";
                return cmd.ExecuteNonQuery();
            }
        }

        // ---------------------------------------------------------- hata iletileri
        public static string HataMetni(Exception ex)
        {
            string m = ex.Message;
            if (m.Contains("includes related records") || m.Contains("ilgili kayıtlar"))
                return "Bu kayıt başka tablolardaki kayıtlarla ilişkili olduğu için silinemez veya değiştirilemez.\n" +
                       "(Örneğin muayene kaydı olan bir doktor ya da doktoru olan bir poliklinik silinemez.)\n\nAyrıntı: " + m;
            if (m.Contains("related record is required") || m.Contains("ilgili bir kayıt gerekiyor"))
                return "Seçilen ilişkili kayıt (poliklinik, doktor veya hasta) bulunamadı.\n\nAyrıntı: " + m;
            if (m.Contains("duplicate values") || m.Contains("yinelenen değerler"))
                return "Bu kayıt zaten mevcut (birincil anahtar veya benzersiz alan tekrarı).\n" +
                       "Örneğin aynı doktorun ya da aynı hastanın aynı tarih ve saatte ikinci bir muayenesi olamaz.\n\nAyrıntı: " + m;
            return m;
        }

        public static string VeritabaniBul()
        {
            string dizin = AppDomain.CurrentDomain.BaseDirectory;
            for (int i = 0; i < 4 && dizin != null; i++)
            {
                string aday = Path.Combine(dizin, "hastane.accdb");
                if (File.Exists(aday)) return aday;
                DirectoryInfo ust = Directory.GetParent(dizin.TrimEnd(Path.DirectorySeparatorChar));
                dizin = ust == null ? null : ust.FullName;
            }
            return null;
        }
    }
}
