using System;
using System.Collections.Generic;
using System.Linq; // LINQ metotları (Where, OrderByDescending, Max, Min, Average) için eklendi

namespace VeriKoleksiyonu // Calisan sınıfıyla aynı ad alanına alındı
{
    public class CalisanYoneticisi
    {
        private List<Calisan> calisanListesi;

        public CalisanYoneticisi()
        {
            calisanListesi = new List<Calisan>();
        }

        public void CalisanEkle(Calisan c)
        {
            if (c != null)
            {
                calisanListesi.Add(c);
                Console.WriteLine($"\n[EKLENDİ] Çalışan {c.Id} - {c.Ad} {c.Soyad} listeye eklendi.");
            }
        }

        public void TumCalisanlariYazdir(string baslik = "Tüm Çalışanlar Listesi")
        {
            if (calisanListesi.Count == 0)
            {
                Console.WriteLine("\nListede hiç çalışan bulunmamaktadır.");
                return;
            }

            Console.WriteLine($"\n--- {baslik} ({calisanListesi.Count} Kişi) ---");
            foreach (var calisan in calisanListesi)
            {
                Console.WriteLine(calisan);
            }
            Console.WriteLine("----------------------------------");
        }

        public void DepartmanaGoreFiltrele(string departmanAdi)
        {
            var filtrelenmisListe = calisanListesi
                .Where(k => k.Departman.Equals(departmanAdi, StringComparison.OrdinalIgnoreCase))
                .ToList();

            Console.WriteLine($"\n--- '{departmanAdi}' Departmanı Çalışanları ({filtrelenmisListe.Count} Kişi) ---");

            if (filtrelenmisListe.Count == 0)
            {
                Console.WriteLine($"'{departmanAdi}' departmanında çalışan bulunamadı.");
                return;
            }

            foreach (var calisan in filtrelenmisListe)
            {
                Console.WriteLine(calisan);
            }
            Console.WriteLine("----------------------------------");
        }

        public void MaasaGoreSirala()
        {
            var siraliListe = calisanListesi.OrderByDescending(k => k.Maas);

            Console.WriteLine("\n--- Maaşa Göre Azalan Sıralı Çalışanlar ---");

            foreach (var calisan in siraliListe)
            {
                Console.WriteLine(calisan);
            }
            Console.WriteLine("------------------------------------------");
        }

        public void MaasIstatistikleri()
        {
            // Liste boşsa hata vermemesi için güvenlik kontrolü
            if (calisanListesi.Count == 0)
            {
                Console.WriteLine("\nİstatistik hesaplamak için listede çalışan bulunmalıdır.");
                return;
            }

            decimal maxMaas = calisanListesi.Max(k => k.Maas);
            decimal minMaas = calisanListesi.Min(k => k.Maas);
            decimal ortalamaMaas = calisanListesi.Average(k => k.Maas);

            Console.WriteLine("\n--- Maaş İstatistikleri ---");
            Console.WriteLine($"En Yüksek Maaş: {maxMaas:C}");
            Console.WriteLine($"En Düşük Maaş: {minMaas:C}");
            Console.WriteLine($"Ortalama Maaş: {ortalamaMaas:C}");
            Console.WriteLine("---------------------------");
        }
    }
}
