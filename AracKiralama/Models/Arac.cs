using System;

namespace AracKiralama.Models
{
    public enum AracDurumu
    {
        Musait,
        Kirada
    }

    public abstract class Arac
    {
        public int Id { get; set; }
        public string Marka { get; set; }
        public string Model { get; set; }
        public decimal GunlukUcret { get; set; }
        public AracDurumu Durum { get; set; } = AracDurumu.Musait;

        protected Arac(int id, string marka, string model, decimal gunlukUcret)
        {
            Id = id;
            Marka = marka;
            Model = model;
            GunlukUcret = gunlukUcret;
        }

        public virtual void BilgiGoster()
        {
            Console.WriteLine($"[{Id}] {Marka} {Model} - Günlük: {GunlukUcret} TL - Durum: {Durum}");
        }
    }
}
