using KlasePodataka.Entiteti;
using PoslovnaLogika.WSOgranicenja;

namespace PoslovnaLogika
{
    public class HospitalizacijaPoslovnaLogika
    {
        private OgranicenjaServis _servis;

        public HospitalizacijaPoslovnaLogika()
        {
            _servis = new OgranicenjaServis();
        }

        public bool ValidirajHospitalizaciju(HospitalizacijaKlasa h, out string poruka)
        {
            poruka = string.Empty;

            // 1. Naziv - obavezan, minimalna duzina
            if (string.IsNullOrWhiteSpace(h.Naziv) || h.Naziv.Trim().Length < _servis.MinNazivDuzina())
            {
                poruka = _servis.PorukaMinNaziv();
                return false;
            }

            // 2. Lokacija - obavezna
            if (string.IsNullOrWhiteSpace(h.Lokacija) || h.Lokacija.Trim().Length < _servis.MinLokacijaDuzina())
            {
                poruka = _servis.PorukaMinLokacija();
                return false;
            }

            // 3. Datum otpusta mora biti isti ili posle datuma prijema
            if (h.DatumOtpusta < h.DatumPrijema)
            {
                poruka = _servis.PorukaDatumRedosled();
                return false;
            }

            // 4. Broj pacijenata - opseg
            if (h.BrojPacijenata < _servis.MinBrojPacijenata() || h.BrojPacijenata > _servis.MaxBrojPacijenata())
            {
                poruka = _servis.PorukaUcesnici();
                return false;
            }

            // 5. Hitna hospitalizacija - minimalni broj pacijenata
            if (h.Hitno && h.BrojPacijenata < _servis.MinPacijenataHitno())
            {
                poruka = _servis.PorukaMinPacijenataHitno();
                return false;
            }

            return true;
        }

        public string OdrediKategorizacijuCene(decimal cena)
        {
            PraviloCenovnikaDto[] pravila = _servis.DajPravilaCenovnika();
            foreach (var p in pravila)
            {
                if (cena >= p.OdCena && cena <= p.DoCena)
                    return $"Cena {cena:N2} RSD: {p.Opis}";
            }
            return $"Cena {cena:N2} RSD: Nema definisanog pravila.";
        }
    }
}
