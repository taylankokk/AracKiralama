using System;

namespace AracKiralama.Models
{
    public class Motosiklet : Arac
    {
        public int SilindirHacmi { get; set; }

        public Motosiklet(int id, string marka, string model, decimal gunlukUcret, int silindirHacmi)
            : base(id, marka, model, gunlukUcret)
        {
            SilindirHacmi = silindirHacmi;
        }

        public override void BilgiGoster()
        {
            base.BilgiGoster();
            Console.WriteLine($"   Tip: Motosiklet | Silindir Hacmi: {SilindirHacmi} cc");
        }
    }
}
