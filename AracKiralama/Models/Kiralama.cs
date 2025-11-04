using System;

namespace AracKiralama.Models
{
    public class Kiralama
    {
        public Arac Arac { get; private set; }
        public Musteri Musteri { get; private set; }
        public DateTime BaslangicTarihi { get; private set; }
        public DateTime BitisTarihi { get; private set; }

        public Kiralama(Arac arac, Musteri musteri, DateTime baslangic, DateTime bitis)
        {
            Arac = arac;
            Musteri = musteri;
            BaslangicTarihi = baslangic;
            BitisTarihi = bitis;
        }

        public decimal KiralamaUcretiHesapla()
        {
            var days = (BitisTarihi.Date - BaslangicTarihi.Date).TotalDays;
            var gunSayisi = (int)Math.Ceiling(Math.Max(days, 1));
            return gunSayisi * Arac.GunlukUcret;
        }

        public void BilgiGoster()
        {
            Console.WriteLine("=== Kiralama Bilgisi ===");
            Musteri.BilgiGoster();
            Arac.BilgiGoster();
            Console.WriteLine($"Başlangıç: {BaslangicTarihi:yyyy-MM-dd} | Bitiş: {BitisTarihi:yyyy-MM-dd}");
            Console.WriteLine($"Toplam Ücret: {KiralamaUcretiHesapla()}"+"TL");
        }
    }
}
