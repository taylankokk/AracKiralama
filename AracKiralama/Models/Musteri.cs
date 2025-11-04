using System;

namespace AracKiralama.Models
{
    public class Musteri
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; }
        public string Telefon { get; set; }

        public Musteri(int id, string adSoyad, string telefon)
        {
            Id = id;
            AdSoyad = adSoyad;
            Telefon = telefon;
        }

        public void BilgiGoster()
        {
            Console.WriteLine($"Müşteri [{Id}] {AdSoyad} - Tel: {Telefon}");
        }
    }
}
