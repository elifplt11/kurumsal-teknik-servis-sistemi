using System;
using System.Data;
using KurumsalTeknikServis.DataAccess;
using KurumsalTeknikServis.Entities;

namespace KurumsalTeknikServis.Business
{
    public class ServisManager
    {
        private readonly ServisDal _servisDal = new ServisDal();

        public DataTable CihazListesiGetir()
        {
            return _servisDal.TumCihazlariGetir();
        }

        public void YeniArizaKaydiOlustur(int cihazId, string arizaAciklamasi)
        {
            if (cihazId <= 0)
                throw new ArgumentException("Geçerli bir cihaz seçilmelidir.");

            if (string.IsNullOrWhiteSpace(arizaAciklamasi) || arizaAciklamasi.Length < 10)
                throw new ArgumentException("Arıza açıklaması en az 10 karakter olmalıdır.");

            ServisKaydi yeniKayit = new ServisKaydi
            {
                CihazID = cihazId,
                ArizaAciklamasi = arizaAciklamasi.Trim()
            };

            _servisDal.ArizaKaydiAc(yeniKayit);
        }

        public void PersonelZimmetle(int cihazId, int personelId)
        {
            if (cihazId <= 0 || personelId <= 0)
                throw new ArgumentException("Cihaz ve personel seçimi zorunludur.");

            _servisDal.ZimmetAta(cihazId, personelId);
        }
    }
}
