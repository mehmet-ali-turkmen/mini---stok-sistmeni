using System;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniStokSistemi
{
    internal class Program
    {
        static string connectionString = "Server=.\\SQLEXPRESS;Database=MiniStokDb;Trusted_Connection=True;";


        static List<Urun> Urunlist = new List<Urun>();
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("1 - Ürün Ekle");
                Console.WriteLine("2 - Ürün Listele");
                Console.WriteLine("3 - Ürün Sil");
                Console.WriteLine("4 - Ürün Güncelle");
                Console.WriteLine("5 - Çıkış");
                string secim = Console.ReadLine();

                switch (secim)
                {
                    case "1":
                        UrunEkle();
                        break;

                    case "2":
                        UrunListele();
                        break;
                    case "3":
                        UrunSil();
                        break;
                    case "4":
                        UrunGuncelle();
                        break;

                    case "5": return;

                    default:
                        Console.WriteLine("Geçersiz Seçim Yeniden deneyiniz");
                        break;




                }



            }




        }
        static void UrunEkle()
        {
            Console.WriteLine("Ürün Ad: ");
            string UrunAdi = Console.ReadLine();


            decimal Fiyat;
            while (true)
            {
                Console.WriteLine("Ürün Fiyatı: ");
                string deger = Console.ReadLine();
                if (decimal.TryParse(deger, out Fiyat) && Fiyat > 0)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Hatalı giriş! Lütfen geçerli bir fiyat giriniz.");
                }
            }




            int stok;

            while (true)
            {
                Console.WriteLine("Ürün Stok: ");
                string sayi = Console.ReadLine();
                if (int.TryParse(sayi, out stok) && stok >= 0)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Hatalı giriş! Lütfen geçerli bir stok giriniz.");
                }
            }


            Urun yeniUrun = new Urun();
            yeniUrun.UrunAdi = UrunAdi;
            yeniUrun.Fiyat = Fiyat;
            yeniUrun.Stok = stok;
            yeniUrun.ID = siradakiId;
            siradakiId++;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "INSERT INTO Urunler (UrunAdi, Fiyat, Stok) VALUES (@ad, @fiyat, @stok)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ad", UrunAdi);
                cmd.Parameters.AddWithValue("@fiyat", Fiyat);
                cmd.Parameters.AddWithValue("@stok", stok);

                cmd.ExecuteNonQuery();
            }
            Console.WriteLine("\nÜrün başarıyla eklendi");

        }

        static void UrunListele()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT * FROM Urunler";

                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                Console.WriteLine("\n--- Ürün Listesi ---");

                while (reader.Read())
                {
                    Console.WriteLine(
                        $"ID:{reader["Id"]} | " +
                        $"Ad:{reader["UrunAdi"]} | " +
                        $"Fiyat:{reader["Fiyat"]} | " +
                        $"Stok:{reader["Stok"]}"
                    );
                }

                Console.WriteLine("---------------------\n");
            }

        }

        static void UrunSil()
        {
            Console.WriteLine("Silmek istediğiniz ürün ID'sini giriniz:");

            int id;
            if (!int.TryParse(Console.ReadLine(), out id))
            {
                Console.WriteLine("Geçersiz ID");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "DELETE FROM Urunler WHERE Id = @id";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);

                int etkilenenSatir = cmd.ExecuteNonQuery();

                if (etkilenenSatir > 0)
                {
                    Console.WriteLine("Ürün başarıyla silindi.");
                }
                else
                {
                    Console.WriteLine("Ürün bulunamadı.");
                }
            }
        }




        static int siradakiId = 1;
        static void UrunGuncelle()
        {
            Console.WriteLine("Güncellemek istediğiniz ürün ID'sini giriniz:");

            int id;
            if (!int.TryParse(Console.ReadLine(), out id))
            {
                Console.WriteLine("Geçersiz ID");
                return;
            }

            Console.WriteLine("Yeni ürün adını giriniz:");
            string yeniAd = Console.ReadLine();

            decimal yeniFiyat;
            while (true)
            {
                Console.WriteLine("Yeni fiyat:");
                string deger = Console.ReadLine();

                if (decimal.TryParse(deger, out yeniFiyat) && yeniFiyat > 0)
                    break;

                Console.WriteLine("Geçersiz fiyat");
            }

            int yeniStok;
            while (true)
            {
                Console.WriteLine("Yeni stok:");
                string sayi = Console.ReadLine();

                if (int.TryParse(sayi, out yeniStok) && yeniStok >= 0)
                    break;

                Console.WriteLine("Geçersiz stok");
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "UPDATE Urunler SET UrunAdi=@ad, Fiyat=@fiyat, Stok=@stok WHERE Id=@id";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ad", yeniAd);
                cmd.Parameters.AddWithValue("@fiyat", yeniFiyat);
                cmd.Parameters.AddWithValue("@stok", yeniStok);
                cmd.Parameters.AddWithValue("@id", id);

                int sonuc = cmd.ExecuteNonQuery();

                if (sonuc > 0)
                    Console.WriteLine("Ürün güncellendi");
                else
                    Console.WriteLine("Ürün bulunamadı");
            }
        }

    }
    
}
