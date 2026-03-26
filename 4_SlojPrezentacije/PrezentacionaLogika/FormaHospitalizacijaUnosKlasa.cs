using System;
using System.Data;
using KlasePodataka.Entiteti;
using KlasePodataka.SPKlase;
using PoslovnaLogika;

namespace PrezentacionaLogika
{
    public class FormaHospitalizacijaUnosKlasa
    {
        private string _connectionString;
        private SPHospitalizacijaDBKlasa _db;
        private HospitalizacijaPoslovnaLogika _logika;

        public FormaHospitalizacijaUnosKlasa(string connectionString)
        {
            _connectionString = connectionString;
            _db    = new SPHospitalizacijaDBKlasa(connectionString);
            _logika = new HospitalizacijaPoslovnaLogika();
        }

        public DataTable DajTipoveOdeljenja() => _db.DajSveTipoveOdeljenja();

        public bool SacuvajHospitalizaciju(
            string naziv, string lokacija, string tipUsluge,
            string datPrijemaStr, string datOtpustaStr,
            string brojPacijenataStr, string tipOdeljenjaIdStr,
            bool hitno, string napomena,
            out string poruka)
        {
            poruka = string.Empty;

            if (!DateTime.TryParse(datPrijemaStr, out DateTime datPrijema))
            { poruka = "Datum prijema nije u ispravnom formatu."; return false; }
            if (!DateTime.TryParse(datOtpustaStr, out DateTime datOtpusta))
            { poruka = "Datum otpusta nije u ispravnom formatu."; return false; }
            if (!int.TryParse(brojPacijenataStr, out int brojPacijenata))
            { poruka = "Broj pacijenata mora biti cijeli broj."; return false; }
            if (!int.TryParse(tipOdeljenjaIdStr, out int tipOdeljenjaId) || tipOdeljenjaId <= 0)
            { poruka = "Unesite ispravan ID tipa odeljenja (1–5)."; return false; }

            var h = new HospitalizacijaKlasa
            {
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
            return _db.DodajHospitalizaciju(h);
        }

        public string DajKategorizacijuCene(decimal cena) =>
            _logika.OdrediKategorizacijuCene(cena);
    }
}
