using System;

namespace KurumsalTeknikServis.Entities
{
    public class Cihaz
    {
        public int CihazID { get; set; }
        public string SeriNo { get; set; }
        public string MarkaModel { get; set; }
        public string Kategori { get; set; }
        public string Durum { get; set; }
    }

    public class ServisKaydi
    {
        public int KayitID { get; set; }
        public int CihazID { get; set; }
        public string ArizaAciklamasi { get; set; }
        public DateTime KayitTarihi { get; set; }
        public DateTime? TamamlanmaTarihi { get; set; }
        public string ServisDurumu { get; set; }
        public string YapilanIslem { get; set; }
    }
}
