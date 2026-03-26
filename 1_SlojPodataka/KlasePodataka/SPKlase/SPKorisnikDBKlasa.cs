using System.Data;
using System.Data.SqlClient;

namespace KlasePodataka.SPKlase
{
    /// <summary>
    /// Klasa za rad sa tabelom Korisnik putem Stored Procedure.
    /// </summary>
    public class SPKorisnikDBKlasa
    {
        private string _connectionString;

        public SPKorisnikDBKlasa(string connectionString)
        {
            _connectionString = connectionString;
        }

        public DataTable DajKorisnikaPoKorisnickomImenuISifri(string email, string lozinka)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("spDajKorisnikaPoKredencijalima", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Email",   email);
                cmd.Parameters.AddWithValue("@Lozinka", lozinka);
                con.Open();
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }
    }
}
