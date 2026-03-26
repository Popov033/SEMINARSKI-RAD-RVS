using KlasePodataka.Entiteti;
using PoslovnaLogika.WSOgranicenja;

namespace PoslovnaLogika
{
    public class RealizovanaUslugaPoslovnaLogika
    {
        private OgranicenjaServis _servis;

        public RealizovanaUslugaPoslovnaLogika()
        {
            _servis = new OgranicenjaServis();
        }

        public bool ValidirajRealizovanuUslugu(RealizovanaUslugaKlasa ru, out string poruka)
        {
            poruka = string.Empty;

            // 1. Redni broj - opseg
            if (ru.RedniBroj < _servis.MinRedniBroj() || ru.RedniBroj > _servis.MaxRedniBroj())
            {
                poruka = _servis.PorukaRedniBrojOpseg();
                return false;
            }

            // 2. Cena - nenegativna i u opsegu
            if (ru.Cena < 0 || ru.Cena > _servis.MaxCena())
            {
                poruka = _servis.PorukaCena();
                return false;
            }

            // 3. Komentar obavezan za otkazanu uslugu
            if (_servis.KomentarObavezanZaOtkazanu()
                && ru.Otkazana
                && string.IsNullOrWhiteSpace(ru.Komentar))
            {
                poruka = _servis.PorukaKomentarOtk();
                return false;
            }

            return true;
        }
    }
}
