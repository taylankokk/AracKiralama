using System;
using System.Linq;
using AracKiralama.Models;
using System.Collections.Generic;


namespace AracKiralama
{

    class Program
    {
        static RentalService servis = new RentalService();

        static void Main(string[] args)
        {
            VeriHazirla();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== ARAÇ KİRALAMA SİSTEMİ ===");
                Console.WriteLine("1) Araçları Listele");
                Console.WriteLine("2) Müşteri Ekle");
                Console.WriteLine("3) Araç Kirala");
                Console.WriteLine("4) Araç İade Et");
                Console.WriteLine("5) Kiralamaları Listele");
                Console.WriteLine("0) Çıkış");
                Console.Write("Seçiminiz: ");
                var secim = Console.ReadLine();

                switch (secim)
                {
                    case "1": AraclariListele(); break;
                    case "2": MusteriEkle(); break;
                    case "3": AracKirala(); break;
                    case "4": AracIadeEt(); break;
                    case "5": KiralamalariListele(); break;
                    case "0":
                        Console.WriteLine("Program sonlandırılıyor...");
                        return;
                    default:
                        Console.WriteLine("Geçersiz seçim!");
                        break;
                }

                Console.WriteLine("\nDevam etmek için bir tuşa basın...");
                Console.ReadKey();
            }
        }

        static void VeriHazirla()
        {
            servis.AracEkle(new Otomobil(1,"Mercedes BEnz", "CLA180", 3000m, 4, "Benzin"));
            servis.AracEkle(new Otomobil(2, "Audi", "A3", 2500m, 4, "Benzin"));
            servis.AracEkle(new Otomobil(3, "Ford", "Focus", 1400m, 4, "Benzin"));
            servis.AracEkle(new Otomobil(4, "Fiat", "Egea", 1000m, 4, "Dizel"));
            servis.AracEkle(new Otomobil(5, "Fiat", "Egea", 1000m, 4, "Dizel"));
            servis.AracEkle(new Otomobil(6, "Fiat", "Egea", 1000m, 4, "Benzin"));
            servis.AracEkle(new Motosiklet(7, "Yamaha", "MT-07", 700m, 689));
            servis.AracEkle(new Motosiklet(8, "Yamaha", "MT-09", 1100m, 890));

            servis.MusteriEkle(new Musteri(1, "Taylan KÖK", "05551112233"));
            servis.MusteriEkle(new Musteri(2, "Kuzay KÖK", "05324445566"));
        }

        static void AraclariListele()
        {
            Console.Clear();
            Console.WriteLine("=== Araç Listesi ===");
            foreach (var a in servis.AracListele())
                a.BilgiGoster();
        }

        static void MusteriEkle()
        {
            Console.Clear();
            Console.WriteLine("=== Yeni Müşteri Ekle ===");
            Console.Write("ID: ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Ad Soyad: ");
            string adsoyad = Console.ReadLine();
            Console.Write("Telefon: ");
            string tel = Console.ReadLine();

            var musteri = new Musteri(id, adsoyad, tel);
            servis.MusteriEkle(musteri);
            Console.WriteLine("Müşteri başarıyla eklendi!");
        }

        static void AracKirala()
        {
            Console.Clear();
            Console.WriteLine("=== Araç Kiralama ===");

            var araclar = servis.AracListele().ToList();
            foreach (var a in araclar)
                a.BilgiGoster();

            Console.Write("Kiralanacak araç ID: ");
            int aracId = int.Parse(Console.ReadLine());
            var arac = araclar.FirstOrDefault(a => a.Id == aracId);
            if (arac == null)
            {
                Console.WriteLine("Araç bulunamadı!");
                return;
            }

            Console.WriteLine("\nMüşteriler:");
            var musteriler = new List<Musteri>(GetMusteriler());
            foreach (var m in musteriler)
                m.BilgiGoster();

            Console.Write("Müşteri ID: ");
            int musteriId = int.Parse(Console.ReadLine());
            var musteri = musteriler.FirstOrDefault(m => m.Id == musteriId);
            if (musteri == null)
            {
                Console.WriteLine("Müşteri bulunamadı!");
                return;
            }

            Console.Write("Başlangıç tarihi (yyyy-aa-gg): ");
            DateTime baslangic = DateTime.Parse(Console.ReadLine());
            Console.Write("Bitiş tarihi (yyyy-aa-gg): ");
            DateTime bitis = DateTime.Parse(Console.ReadLine());

            if (servis.AracKirala(musteri, arac, baslangic, bitis, out var mesaj))
                Console.WriteLine(mesaj);
            else
                Console.WriteLine("Hata: " + mesaj);
        }

        static void AracIadeEt()
        {
            Console.Clear();
            Console.WriteLine("=== Araç İade ===");
            var araclar = servis.AracListele().ToList();
            foreach (var a in araclar)
                a.BilgiGoster();

            Console.Write("İade edilecek araç ID: ");
            int id = int.Parse(Console.ReadLine());
            var arac = araclar.FirstOrDefault(a => a.Id == id);
            if (arac == null)
            {
                Console.WriteLine("Araç bulunamadı!");
                return;
            }

            if (servis.AracIadeEt(arac, out var mesaj))
                Console.WriteLine(mesaj);
            else
                Console.WriteLine("Hata: " + mesaj);
        }

        static void KiralamalariListele()
        {
            Console.Clear();
            Console.WriteLine("=== Kiralama Listesi ===");
            foreach (var k in servis.KiralamalariListele())
            {
                k.BilgiGoster();
                Console.WriteLine("-----------------------------");
            }
        }

        static IEnumerable<Musteri> GetMusteriler()
        {
                       var musteriField = typeof(RentalService)
                .GetField("_musteriler", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            return (IEnumerable<Musteri>)musteriField.GetValue(servis);
        }
    }
}
