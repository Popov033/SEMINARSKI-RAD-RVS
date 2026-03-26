using System;
using System.Data;
using KlasePodataka.Entiteti;
using KlasePodataka.SPKlase;
using PoslovnaLogika;

namespace PrezentacionaLogika
{
    public class FormaHospitalizacijaEditKlasa
    {
        private string _connectionString;
        private SPHospitalizacijaDBKlasa _db;
        private HospitalizacijaPoslovnaLogika _logika;

        public FormaHospitalizacijaEditKlasa(string connectionString)
        {
            _connectionString = connectionString;
            _db    = new SPHospitalizacijaDBKlasa(connectionString);
            _logika = new HospitalizacijaPoslovnaLogika();
        }

        public HospitalizacijaKlasa UcitajHospitalizaciju(int id) => _db.UcitajPoId(id);
        public DataTable DajTipoveOdeljenja() => _db.DajSveTipoveOdeljenja();

        public bool IzmeniHospitalizaciju(
            int id, string naziv, string lokacija, string tipUsluge,
            string datPrijemaStr, string datOtpustaStr,
            string brojPacijenataStr, string tipOdeljenjaIdStr,
            bool hitno, string napomena,
            out string poruka)
        {
            poruka = string.Empty;

            if (!DateTime.TryParse(datPrijemaStr, out DateTime datPrijema))
            { poruka = "Datum prijema nije ispravan."; return false; }
            if (!DateTime.TryParse(datOtpustaStr, out DateTime datOtpusta))
            { poruka = "Datum otpusta nije ispravan."; return false; }
            if (!int.TryParse(brojPacijenataStr, out int brojPacijenata))
            { poruka = "Broj pacijenata mora biti cijeli broj."; return false; }
            if (!int.TryParse(tipOdeljenjaIdStr, out int tipOdeljenjaId) || tipOdeljenjaId <= 0)
            { poruka = "Unesite ispravan ID tipa odeljenja (1–5)."; return false; }

            var h = new HospitalizacijaKlasa
            {
                HospitalizacijaID = id,
                Naziv          = naziv?.Trim(),
                Lokacija       = lokacija?.Trim(),
                TipUsluge      = string.IsNullOrWhiteSpace(tipUsluge) ? "Opsta" : tipUsluge,
                DatumPrijema   = datPrijema,
                DatumOtpusta   = datOtpusta,
                BrojPacijenata = brojPacijenata,
                TipOdeljenjaID = tipOdeljenjaId,
                Hitno          = hitno,
                Napomena       = string.IsNullOrWhiteSpace(napomena) ? null : napomena.Trim()
            };

            if (!_logika.ValidirajHospitalizaciju(h, out poruka)) return false;
            return _db.IzmeniHospitalizaciju(h);
        }

        public bool ObrisiHospitalizaciju(int id, out string poruka)
        {
            poruka = string.Empty;
            bool ok = _db.ObrisiHospitalizaciju(id);
            if (!ok) poruka = "Greška pri brisanju. Hospitalizacija vjerovatno ima unešene realizovane usluge.";
            return ok;
        }

        public DataTable PripremiZaStampuSve()
        {
            return _db.DajHospitalizacijeZaStampu(null, null, null);
        }

        public DataTable PripremiZaStampuParametarski(string datumOdStr, string datumDoStr, string tipOdeljenjaIdStr, out string poruka)
        {
            poruka = string.Empty;
            DateTime? datumOd = null;
            DateTime? datumDo = null;
            int? tipOdeljenjaId = null;

            if (!string.IsNullOrWhiteSpace(datumOdStr))
            {
                if (DateTime.TryParse(datumOdStr, out DateTime dOd))
                    datumOd = dOd;
                else
                { poruka = "Neispravan format za 'Datum Od'."; return null; }
            }

            if (!string.IsNullOrWhiteSpace(datumDoStr))
            {
                if (DateTime.TryParse(datumDoStr, out DateTime dDo))
                    datumDo = dDo;
                else
                { poruka = "Neispravan format za 'Datum Do'."; return null; }
            }

            if (!string.IsNullOrWhiteSpace(tipOdeljenjaIdStr))
            {
                if (int.TryParse(tipOdeljenjaIdStr, out int tId))
                    tipOdeljenjaId = tId;
                else
                { poruka = "Neispravan format za ID tipa odeljenja."; return null; }
            }

            return _db.DajHospitalizacijeZaStampu(datumOd, datumDo, tipOdeljenjaId);
        }
    }
}
