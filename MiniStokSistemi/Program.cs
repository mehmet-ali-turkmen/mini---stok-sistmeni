using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniStokSistemi
{
    internal class Program
    {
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

            Urunlist.Add(yeniUrun);
            Console.WriteLine("\nÜrün başarıyla eklendi");

        }

        static void UrunListele()
        {
            Console.WriteLine("\n--- Ürün Listesi ---");
            if (Urunlist.Count == 0)
            { Console.WriteLine("Henüz Ürün yok"); }
            else
            {
                foreach (var u in Urunlist)
                { Console.WriteLine($"Ürün Adı:{u.UrunAdi} ,ID:{u.ID}, Fiyat:{u.Fiyat} , Stok:{u.Stok}"); }



            }


            Console.WriteLine("---------------------\n");

        }



        static void UrunSil()
        {
            Console.WriteLine("Silmek istediğiniz ürün adını giriniz:");
            string SilinecekUrunAdi = Console.ReadLine().Trim().ToLower();

            Urun silinecek = null;

            foreach (var u in Urunlist)
            {
                if (u.UrunAdi.Trim().ToLower() == SilinecekUrunAdi)
                {
                    silinecek = u;
                    break;
                }
            }

            if (silinecek != null)
            {
                Urunlist.Remove(silinecek);
                Console.WriteLine("Ürün başarıyla silindi.");
            }
            else
            {
                Console.WriteLine("Ürün bulunamadı.");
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

            Urun guncellenecek = null;

            foreach (var u in Urunlist)
            {
                if (u.ID == id)
                {
                    guncellenecek = u;
                    break;
                }
            }

            if (guncellenecek != null)
            {
                Console.WriteLine("Yeni ürün adını giriniz:");
                string yeniAd = Console.ReadLine();

                decimal YeniFiyat;

                while (true)
                {
                    Console.WriteLine("Ürünün Yeni Fiyatı: ");
                    string deger = Console.ReadLine();

                    if (decimal.TryParse(deger, out YeniFiyat) && YeniFiyat > 0)
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Hatalı giriş! Lütfen geçerli bir fiyat giriniz.");
                    }
                }

                int Yenistok;

                while (true)
                {
                    Console.WriteLine("Ürün Stok: ");
                    string sayi = Console.ReadLine();

                    if (int.TryParse(sayi, out Yenistok) && Yenistok >= 0)
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Hatalı giriş! Lütfen geçerli bir stok giriniz.");
                    }
                }

                guncellenecek.UrunAdi = yeniAd;
                guncellenecek.Fiyat = YeniFiyat;
                guncellenecek.Stok = Yenistok;

                Console.WriteLine("Ürün başarıyla güncellendi.");
            }
            else
            {
                Console.WriteLine("Ürün bulunamadı.");
            }
        }
    }
}

