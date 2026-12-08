using System;
using System.Collections.Generic;
using System.Linq;

namespace VeriKoleksiyonu
{
    public class Calisan
    {
        public int Id { get; private set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Departman { get; set; }
        public decimal Maas { get; set; }

        public Calisan(int id, string ad, string soyad, string departman, decimal maas)
        {
            this.Id = id;
            this.Ad = ad;
            this.Soyad = soyad;
            this.Departman = departman;
            this.Maas = maas; // Alt satıra alınarak aktif hale getirildi
        }

        public override string ToString()
        {
            return $"ID: {Id} | Ad: {Ad,-10} | Soyad: {Soyad,-10} | Dep: {Departman,-10} | Maaş: {Maas:C}";
        }
    }
}
