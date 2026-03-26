using System;

namespace KlasePodataka.Entiteti
{
    public class PacijentKlasa
    {
        public int PacijentID { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public string JMBG { get; set; }
        public DateTime DatumRodjenja { get; set; }
        public int OdeljenjeID { get; set; }
        public int TipOdeljenjaID { get; set; }
        public bool Aktivan { get; set; }

        public string ImePrezime => $"{Ime} {Prezime}";
    }
}
