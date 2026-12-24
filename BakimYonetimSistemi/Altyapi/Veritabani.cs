using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BakimYonetimSistemi.Altyapi
{
    /// <summary>
    /// Tüm veritabanı işlemleri bu sınıf üzerinden yapılır.
    /// Bağlantı dizesi Web.config içindeki "BakimBaglantisi" kaydından okunur.
    /// Sorgular her zaman parametreli çalıştırılır (SQL Injection koruması).
    /// </summary>
    public static class Veritabani
    {
        private static string BaglantiDizesi
        {
            get { return ConfigurationManager.ConnectionStrings["BakimBaglantisi"].ConnectionString; }
        }

        /// <summary>INSERT sonrasında aynı oturumda oluşan IDENTITY değerini döndürür.</summary>
        private const string KimlikSorgusu = "; SELECT CAST(SCOPE_IDENTITY() AS INT);";

        public static SqlConnection BaglantiAc()
        {
            var con = new SqlConnection(BaglantiDizesi);
            con.Open();
            return con;
        }

        // [GÜVENLİK - SQL INJECTION ÖNLEMİ] Tüm sorgular SqlCommand parametresiyle çalıştırılır; metin birleştirme yapılmaz
        /// <summary>Parametreleri "@ad", deger, "@ad2", deger2 ... sırasıyla alır.</summary>
        private static SqlCommand KomutOlustur(SqlConnection con, string sql, object[] parametreler, SqlTransaction tx = null)
        {
            var cmd = new SqlCommand(sql, con, tx);
            if (parametreler != null)
            {
                if (parametreler.Length % 2 != 0)
                    throw new ArgumentException("Parametreler ad/değer çiftleri halinde verilmelidir.");

                for (int i = 0; i < parametreler.Length; i += 2)
                {
                    object deger = parametreler[i + 1];
                    if (deger is string s && s.Length == 0) deger = DBNull.Value;
                    cmd.Parameters.AddWithValue(parametreler[i].ToString(), deger ?? DBNull.Value);
                }
            }
            return cmd;
        }

        public static DataTable Tablo(string sql, params object[] parametreler)
        {
            using (var con = BaglantiAc())
            using (var cmd = KomutOlustur(con, sql, parametreler))
            using (var da = new SqlDataAdapter(cmd))
            {
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataRow Satir(string sql, params object[] parametreler)
        {
            var dt = Tablo(sql, parametreler);
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        public static object Deger(string sql, params object[] parametreler)
        {
            using (var con = BaglantiAc())
            using (var cmd = KomutOlustur(con, sql, parametreler))
            {
                object sonuc = cmd.ExecuteScalar();
                return sonuc == DBNull.Value ? null : sonuc;
            }
        }

        public static int Calistir(string sql, params object[] parametreler)
        {
            using (var con = BaglantiAc())
            using (var cmd = KomutOlustur(con, sql, parametreler))
            {
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>INSERT çalıştırır ve oluşan kaydın otomatik artan ID'sini döner.</summary>
        public static int Ekle(string sql, params object[] parametreler)
        {
            using (var con = BaglantiAc())
            using (var cmd = KomutOlustur(con, sql + KimlikSorgusu, parametreler))
            {
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // [VERİ BÜTÜNLÜĞÜ - TRANSACTION] Çok adımlı sorguları tek işlemde çalıştırır; hata halinde Rollback yapar
        /// <summary>Birden fazla sorguyu tek işlem (transaction) içinde çalıştırmak için.</summary>
        public static void Islem(Action<IslemBaglami> islem)
        {
            using (var con = BaglantiAc())
            using (var tx = con.BeginTransaction())
            {
                try
                {
                    islem(new IslemBaglami(con, tx));
                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        public class IslemBaglami
        {
            private readonly SqlConnection _con;
            private readonly SqlTransaction _tx;

            internal IslemBaglami(SqlConnection con, SqlTransaction tx)
            {
                _con = con;
                _tx = tx;
            }

            public int Calistir(string sql, params object[] parametreler)
            {
                using (var cmd = KomutOlustur(_con, sql, parametreler, _tx))
                    return cmd.ExecuteNonQuery();
            }

            public int Ekle(string sql, params object[] parametreler)
            {
                using (var cmd = KomutOlustur(_con, sql + KimlikSorgusu, parametreler, _tx))
                {
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }

            public object Deger(string sql, params object[] parametreler)
            {
                using (var cmd = KomutOlustur(_con, sql, parametreler, _tx))
                {
                    object sonuc = cmd.ExecuteScalar();
                    return sonuc == DBNull.Value ? null : sonuc;
                }
            }
        }
    }
}
