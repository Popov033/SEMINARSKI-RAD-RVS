using System;

namespace KlasePodataka.Entiteti
{
    public class RealizovanaUslugaKlasa
    {
        public int RealizovanaUslugaID { get; set; }
        public int HospitalizacijaID { get; set; }
        public int PacijentID { get; set; }
        public int RedniBroj { get; set; }
        public decimal Cena { get; set; }
        public bool Otkazana { get; set; }
        public string Komentar { get; set; }
        public DateTime DatumUnosa { get; set; }
    }
}
