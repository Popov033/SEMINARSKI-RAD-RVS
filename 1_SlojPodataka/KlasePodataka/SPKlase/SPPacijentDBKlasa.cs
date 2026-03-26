using System;
using System.Data;
using System.Data.SqlClient;
using KlasePodataka.Entiteti;

namespace KlasePodataka.SPKlase
{
    public class SPPacijentDBKlasa
    {
        private string _connectionString;

        public SPPacijentDBKlasa(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Daj sve pacijente sa JOIN podacima
        public DataTable DajSvePacijente()
        {
            DataTable dt = new DataTable();
            string upit = @"
                SELECT p.PacijentID, p.Ime, p.Prezime,
                       p.Ime + ' ' + p.Prezime AS ImePrezime,
                       p.JMBG, p.DatumRodjenja, p.Aktivan,
                       o.Naziv AS OdeljenjeNaziv,
                       t.Naziv AS TipOdeljenjaNaziv,
                       DATEDIFF(YEAR, p.DatumRodjenja, GETDATE()) AS Starost
                FROM Pacijent p
                INNER JOIN Odeljenje o ON p.OdeljenjeID = o.OdeljenjeID
                INNER JOIN TipOdeljenja t ON p.TipOdeljenjaID = t.TipOdeljenjaID
                ORDER BY p.Prezime, p.Ime";
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(upit, con))
            {
                con.Open();
                new SqlDataAdapter(cmd).Fill(dt);
            }
            return dt;
        }

        // Daj sva odeljenja (za lookup u formi)
        public DataTable DajSvaOdeljenja()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT OdeljenjeID, Naziv FROM Odeljenje ORDER BY Naziv", con))
            {
                con.Open();
                new SqlDataAdapter(cmd).Fill(dt);
            }
            return dt;
        }

        public PacijentKlasa UcitajPoId(int pacijentId)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT * FROM Pacijent WHERE PacijentID=@id", con))
            {
                cmd.Parameters.AddWithValue("@id", pacijentId);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    return new PacijentKlasa
                    {
                        PacijentID     = (int)dr["PacijentID"],
                        Ime            = dr["Ime"].ToString(),
                        Prezime        = dr["Prezime"].ToString(),
                        JMBG           = dr["JMBG"].ToString(),
                        DatumRodjenja  = (DateTime)dr["DatumRodjenja"],
                        OdeljenjeID    = (int)dr["OdeljenjeID"],
                        TipOdeljenjaID = (int)dr["TipOdeljenjaID"],
                        Aktivan        = (bool)dr["Aktivan"]
                    };
                }
            }
            return null;
        }

        public bool DodajPacijenta(PacijentKlasa p)
        {
            string upit = @"
                INSERT INTO Pacijent (Ime, Prezime, JMBG, DatumRodjenja, OdeljenjeID, TipOdeljenjaID, Aktivan)
                VALUES (@ime, @prez, @jmbg, @datRodj, @odId, @tipId, @aktivan)";
            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand(upit, con))
                {
                    cmd.Parameters.AddWithValue("@ime",     p.Ime);
                    cmd.Parameters.AddWithValue("@prez",    p.Prezime);
                    cmd.Parameters.AddWithValue("@jmbg",    p.JMBG);
                    cmd.Parameters.AddWithValue("@datRodj", p.DatumRodjenja);
                    cmd.Parameters.AddWithValue("@odId",    p.OdeljenjeID);
                    cmd.Parameters.AddWithValue("@tipId",   p.TipOdeljenjaID);
                    cmd.Parameters.AddWithValue("@aktivan", p.Aktivan);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch { return false; }
        }

        public bool IzmeniPacijenta(PacijentKlasa p)
        {
            string upit = @"
                UPDATE Pacijent SET
                    Ime=@ime, Prezime=@prez, JMBG=@jmbg,
                    DatumRodjenja=@datRodj, OdeljenjeID=@odId,
                    TipOdeljenjaID=@tipId, Aktivan=@aktivan
                WHERE PacijentID=@id";
            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand(upit, con))
                {
                    cmd.Parameters.AddWithValue("@ime",     p.Ime);
                    cmd.Parameters.AddWithValue("@prez",    p.Prezime);
                    cmd.Parameters.AddWithValue("@jmbg",    p.JMBG);
                    cmd.Parameters.AddWithValue("@datRodj", p.DatumRodjenja);
                    cmd.Parameters.AddWithValue("@odId",    p.OdeljenjeID);
                    cmd.Parameters.AddWithValue("@tipId",   p.TipOdeljenjaID);
                    cmd.Parameters.AddWithValue("@aktivan", p.Aktivan);
                    cmd.Parameters.AddWithValue("@id",      p.PacijentID);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch { return false; }
        }

        public bool ObrisiPacijenta(int id)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Pacijent WHERE PacijentID=@id", con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch { return false; }
        }
    }
}
