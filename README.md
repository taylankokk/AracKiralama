 Araç Kiralama Sistemi

Amacı
Bu proje, nesne tabanlı programlama (OOP) ilkelerini kullanarak bir "araç kiralama sisteminin" temel yapısını modellemeyi amaçlar.  
Farklı araç türleri (otomobil, motosiklet) ve müşteri bilgileriyle kiralama-iade işlemleri yapılabilir.

---

Kullanılan OOP Kavramları
- Kalıtım (Inheritance):  
  `Otomobil` ve `Motosiklet` sınıfları `Arac` sınıfından türetilmiştir.

- Polimorfizm (Polymorphism):  
  Her araç tipi için `BilgiGoster()` metodu kendi türüne özel bilgileri gösterir.

- Encapsulation (Kapsülleme):  
  Özellikler (`Id`, `Marka`, `Model`, `Durum` vb.) korumalı biçimde tanımlanmıştır.

---

Sınıflar ve Özellikler

| Sınıf | Özellikler |
|-------|-------------|
| **Arac** | Id, Marka, Model, GunlukUcret, Durum |
| **Otomobil** | KapiSayisi, YakıtTuru |
| **Motosiklet** | SilindirHacmi |
| **Musteri** | Id, AdSoyad, Telefon |
| **Kiralama** | Arac, Musteri, BaslangicTarihi, BitisTarihi |

---

Metotlar

| Metot | Açıklama |
|-------|-----------|
| `KiralamaUcretiHesapla()` | Kiralama süresine göre toplam ücreti hesaplar |
| `AracKirala(Musteri, Arac)` | Müşteriye araç kiralar |
| `AracIadeEt(Musteri, Arac)` | Aracı iade eder |
| `BilgiGoster()` | Araç hakkında bilgileri konsola yazar |

---

Bonus Özellikler
- Kiralama süresine göre otomatik ücret hesaplama (gün bazlı).  
- Müsait olmayan araçların yeniden kiralanamaması.  
- Araç türüne göre farklı bilgi çıktısı.

---

## 🖥️ Ekran Görüntüleri

`AracKiralama SS/` klasöründe bulunur:

- `AracListesi.png` – Araç listesinin görüntüsü    
- 'Menü Görünümü.png'‎ - Menü Görüntüsü  
- 'Aracİade Listesi.png' - İade İşlemi Görüntüsü
- 'Program .cs Görüntüsü.png‎' Program.cs Görüntüsü

---

Test Örneği

Program.cs
```csharp
var servis = new RentalService();

 servis.AracEkle(new Otomobil(1,"Mercedes BEnz", "CLA180", 3000m, 4, "Benzin"));
 servis.AracEkle(new Otomobil(2, "Audi", "A3", 2500m, 4, "Benzin"));
 servis.AracEkle(new Otomobil(3, "Ford", "Focus", 1400m, 4, "Benzin"));
 servis.AracEkle(new Otomobil(4, "Fiat", "Egea", 1000m, 4, "Dizel"));
 servis.AracEkle(new Otomobil(5, "Fiat", "Egea", 1000m, 4, "Dizel"));
 servis.AracEkle(new Otomobil(6, "Fiat", "Egea", 1000m, 4, "Benzin"));
 servis.AracEkle(new Motosiklet(7, "Yamaha", "MT-07", 700m, 689));
 servis.AracEkle(new Motosiklet(8, "Yamaha", "MT-09", 1100m, 890));

servis.AraclariListele();

var musteri = new Musteri(1, "Taylan KÖK", "05551112233");
var musteri = new Musteri(2, "Kuzay KÖK", "05324445566");

servis.AracKirala(musteri, 1, DateTime.Now, DateTime.Now.AddDays(3));

servis.AraclariListele();

servis.AracIadeEt(musteri, 1);
servis.AraclariListele();
```

---

 Örnek Çıktı
```
=== Araç Listesi ===
[1] Mercedes BEnz - Günlük: 3000 TL - Durum: Müsait
[2] Yamaha MT-07 - Günlük: 700 TL - Durum: Müsait

Araç başarıyla kiralandı. Toplam ücret: 9000 TL

=== Araç Listesi ===
[1] Mercedes BEnz - Günlük: 3000 TL - Durum: Kirada
[2] Yamaha MT-07 - Günlük: 700 TL - Durum: Müsait

Araç iade edildi. Teşekkür ederiz!
```



📅 **Hazırlayan:** Mustafa Taylan Kök   
🏫 **Proje:** Araç Kiralama Sistemi
