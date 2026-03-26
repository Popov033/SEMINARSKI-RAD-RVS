using System.Data;
using KlasePodataka.SPKlase;

namespace PrezentacionaLogika
{
    public class FormaLoginKlasa
    {
        private string _connectionString;

        public FormaLoginKlasa(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Provera korisnika po emailu i lozinki
        public DataTable ProveraKorisnika(string email, string lozinka)
        {
            SPKorisnikDBKlasa db = new SPKorisnikDBKlasa(_connectionString);
            return db.DajKorisnikaPoKorisnickomImenuISifri(email, lozinka);
        }
    }
}
