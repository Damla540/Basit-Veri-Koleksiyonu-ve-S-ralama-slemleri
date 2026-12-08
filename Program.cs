using System;
using System.IO;
using VeriKoleksiyonu; // Calisan ve CalisanYoneticisi sınıflarına erişmek için eklendi

public class Program
{
    public static void Main(string[] args)
    {
        // Yönetici nesnesini oluşturuyoruz.
        CalisanYoneticisi yonetici = new CalisanYoneticisi();

        // Çalışanları oluşturup yöneticiye ekliyoruz.
        yonetici.CalisanEkle(new Calisan(1, "Emre", "Can", "IT", 95000.00m));
        yonetici.CalisanEkle(new Calisan(2, "Selen", "Kaya", "IK", 62000.50m));
        yonetici.CalisanEkle(new Calisan(3, "Mehmet", "Öz", "Muhasebe", 75000.00m));
        yonetici.CalisanEkle(new Calisan(4, "Zeynep", "Aydın", "IT", 110000.00m));
        yonetici.CalisanEkle(new Calisan(5, "Burak", "Kurt", "Muhasebe", 68000.00m));

        // Tüm çalışanları listeleyerek başlangıç durumunu görüyoruz.
        yonetici.TumCalisanlariYazdir();

        // Sadece IT departmanı çalışanlarını filtreliyoruz.
        yonetici.DepartmanaGoreFiltrele("IT");

        // Maaşa göre azalan sırada sıralanmış listeyi yazdırıyoruz.
        yonetici.MaasaGoreSirala();

        // Maaş istatistiklerini gösteriyoruz.
        yonetici.MaasIstatistikleri();

        Console.ReadKey(); // Konsol ekranının hemen kapanmaması için eklendi
    }
}
