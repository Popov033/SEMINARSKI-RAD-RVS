using System;
using System.Text.RegularExpressions;
using KlasePodataka.Entiteti;
using PoslovnaLogika.WSOgranicenja;

namespace PoslovnaLogika
{
    public class PacijentPoslovnaLogika
    {
        private OgranicenjaServis _servis;

        public PacijentPoslovnaLogika()
        {
            _servis = new OgranicenjaServis();
        }

        public bool ValidirajPacijenta(PacijentKlasa p, out string poruka)
        {
            poruka = string.Empty;

            // 1. Ime i prezime - obavezni
            if (string.IsNullOrWhiteSpace(p.Ime) || string.IsNullOrWhiteSpace(p.Prezime))
            {
                poruka = "Ime i prezime su obavezni.";
                return false;
            }

            // 2. JMBG - tacno 13 cifara
            if (string.IsNullOrWhiteSpace(p.JMBG)
                || p.JMBG.Length != _servis.JMBGDuzina()
                || !Regex.IsMatch(p.JMBG, @"^\d{13}$"))
            {
                poruka = _servis.PorukaJMBG();
                return false;
            }

            // 3. Starost - u opsegu
            int starost = DateTime.Today.Year - p.DatumRodjenja.Year;
            if (p.DatumRodjenja.Date > DateTime.Today.AddYears(-starost)) starost--;

            if (starost < _servis.MinStarostGodina())
            {
                poruka = _servis.PorukaMinStarost();
                return false;
            }
            if (starost > _servis.MaxStarostGodina())
            {
                poruka = _servis.PorukaMaxStarost();
                return false;
            }

            // 4. Datum rodjenja ne sme biti u buducnosti
            if (p.DatumRodjenja.Date > DateTime.Today)
            {
                poruka = "Datum rodjenja ne može biti u budućnosti.";
                return false;
            }

            return true;
        }

        public bool ValidirajOdeljenje(OdeljenjeKlasa o, out string poruka)
        {
            poruka = string.Empty;

            if (string.IsNullOrWhiteSpace(o.Naziv))
            {
                poruka = "Naziv odeljenja je obavezan.";
                return false;
            }

            // Telefon - regex validacija (opciono polje)
            if (!string.IsNullOrWhiteSpace(o.Telefon))
            {
                string telefonRegex = _servis.TelefonRegex();
                if (!Regex.IsMatch(o.Telefon, telefonRegex))
                {
                    poruka = _servis.PorukaOdeljenjeTelefon();
                    return false;
                }
            }

            // Email - regex validacija (opciono polje)
            if (!string.IsNullOrWhiteSpace(o.Email))
            {
                string emailRegex = _servis.EmailRegex();
                if (!Regex.IsMatch(o.Email, emailRegex))
                {
                    poruka = _servis.PorukaOdeljenjeEmail();
                    return false;
                }
            }

            return true;
        }
    }
}
