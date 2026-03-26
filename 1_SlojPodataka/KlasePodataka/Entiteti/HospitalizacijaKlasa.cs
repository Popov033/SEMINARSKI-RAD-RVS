using System;

namespace KlasePodataka.Entiteti
{
    public class HospitalizacijaKlasa
    {
        public int HospitalizacijaID { get; set; }
        public string Naziv { get; set; }
        public string Lokacija { get; set; }
        public DateTime DatumPrijema { get; set; }
        public DateTime DatumOtpusta { get; set; }
        public int BrojPacijenata { get; set; }
        public int TipOdeljenjaID { get; set; }
        public bool Hitno { get; set; }
        public string TipUsluge { get; set; }
        public string Napomena { get; set; }

        // Computed property: broj dana hospitalizacije
        public int TrajanjeDana => (DatumOtpusta - DatumPrijema).Days + 1;
    }
}
