using System;

namespace AracKiralama.Models
{
    public class Otomobil : Arac
    {
        public int KapiSayisi { get; set; }
        public string YakitTuru { get; set; }

        public Otomobil(int id, string marka, string model, decimal gunlukUcret, int kapiSayisi, string yakitTuru)
            : base(id, marka, model, gunlukUcret)
        {
            KapiSayisi = kapiSayisi;
            YakitTuru = yakitTuru;
        }

        public override void BilgiGoster()
        {
            base.BilgiGoster();
            Console.WriteLine($"   Tip: Otomobil | Kapı: {KapiSayisi} | Yakıt: {YakitTuru}");
        }
    }
}
