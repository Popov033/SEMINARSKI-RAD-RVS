using System;

namespace KlasePodataka.Entiteti
{
    public class OdeljenjeKlasa
    {
        public int OdeljenjeID { get; set; }
        public string Naziv { get; set; }
        public int Sprat { get; set; }
        public int BrojKreveta { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public int TipOdeljenjaID { get; set; }
    }
}
