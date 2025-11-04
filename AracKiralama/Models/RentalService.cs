using System;
using System.Collections.Generic;
using System.Linq;

namespace AracKiralama.Models
{
    public class RentalService
    {
        private readonly List<Arac> _araclar = new();
        private readonly List<Musteri> _musteriler = new();
        private readonly List<Kiralama> _kiralamalar = new();

        public void AracEkle(Arac arac) => _araclar.Add(arac);
        public void MusteriEkle(Musteri musteri) => _musteriler.Add(musteri);

        public IEnumerable<Arac> AracListele() => _araclar;
        public IEnumerable<Kiralama> KiralamalariListele() => _kiralamalar;

        public bool AracKirala(Musteri musteri, Arac arac, DateTime baslangic, DateTime bitis, out string mesaj)
        {
            if (arac == null) { mesaj = "Araç seçilmedi."; return false; }
            if (musteri == null) { mesaj = "Müşteri seçilmedi."; return false; }
            if (arac.Durum == AracDurumu.Kirada) { mesaj = "Araç şu anda kirada."; return false; }
            if (bitis.Date < baslangic.Date) { mesaj = "Bitiş tarihi başlangıçtan önce olamaz."; return false; }

            var kiralama = new Kiralama(arac, musteri, baslangic, bitis);
            _kiralamalar.Add(kiralama);
            arac.Durum = AracDurumu.Kirada;
            mesaj = $"Araç başarıyla kiralandı. Toplam ücret: {kiralama.KiralamaUcretiHesapla()}"+" TL";
            return true;
        }

        public bool AracIadeEt(Arac arac, out string mesaj)
        {
            if (arac == null) { mesaj = "Araç seçilmedi."; return false; }
            var kiralama = _kiralamalar.LastOrDefault(k => k.Arac.Id == arac.Id && arac.Durum == AracDurumu.Kirada);
            if (kiralama == null)
            {
                mesaj = "Bu araca ait aktif bir kiralama bulunamadı.";
                return false;
            }

            arac.Durum = AracDurumu.Musait;
            mesaj = $"Araç iade edildi. Ödenmesi gereken toplam tutar: {kiralama.KiralamaUcretiHesapla()}"+" TL";
            return true;
        }
    }
}
