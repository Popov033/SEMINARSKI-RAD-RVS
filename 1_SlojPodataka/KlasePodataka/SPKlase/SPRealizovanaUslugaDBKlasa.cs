using System;
using System.Data;
using System.Data.SqlClient;
using KlasePodataka.Entiteti;

namespace KlasePodataka.SPKlase
{
    public class SPRealizovanaUslugaDBKlasa
    {
        private string _connectionString;

        public SPRealizovanaUslugaDBKlasa(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Daj sve realizovane usluge sa JOIN podacima
        public DataTable DajSveRealizovaneUsluge()
        {
            DataTable dt = new DataTable();
            string upit = @"
                SELECT ru.RealizovanaUslugaID, ru.RedniBroj, ru.Cena, ru.Otkazana,
                       ru.Komentar, ru.DatumUnosa,
                       h.Naziv AS HospitalizacijaNaziv,
                       p.Ime + ' ' + p.Prezime AS PacijentImePrezime,
                       o.Naziv AS OdeljenjeNaziv
                FROM RealizovanaUsluga ru
                INNER JOIN Hospitalizacija h ON ru.HospitalizacijaID = h.HospitalizacijaID
                INNER JOIN Pacijent p        ON ru.PacijentID        = p.PacijentID
                INNER JOIN Odeljenje o       ON p.OdeljenjeID        = o.OdeljenjeID
                ORDER BY ru.DatumUnosa DESC";
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(upit, con))
            {
                con.Open();
                new SqlDataAdapter(cmd).Fill(dt);
            }
            return dt;
        }

        // Daj realizovane usluge za jednu hospitalizaciju
        public DataTable DajUslugeZaHospitalizaciju(int hospitalizacijaId)
        {
            DataTable dt = new DataTable();
            string upit = @"
                SELECT ru.RealizovanaUslugaID, ru.RedniBroj, ru.Cena, ru.Otkazana,
                       ru.Komentar,
                       p.Ime + ' ' + p.Prezime AS PacijentImePrezime,
                       o.Naziv AS OdeljenjeNaziv
                FROM RealizovanaUsluga ru
                INNER JOIN Pacijent p  ON ru.PacijentID  = p.PacijentID
                INNER JOIN Odeljenje o ON p.OdeljenjeID  = o.OdeljenjeID
                WHERE ru.HospitalizacijaID = @hospId
                ORDER BY ru.RedniBroj ASC";
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(upit, con))
            {
                cmd.Parameters.AddWithValue("@hospId", hospitalizacijaId);
                con.Open();
                new SqlDataAdapter(cmd).Fill(dt);
            }
            return dt;
        }

        public RealizovanaUslugaKlasa UcitajPoId(int uslugaId)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT * FROM RealizovanaUsluga WHERE RealizovanaUslugaID=@id", con))
            {
                cmd.Parameters.AddWithValue("@id", uslugaId);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    return new RealizovanaUslugaKlasa
                    {
                        RealizovanaUslugaID = (int)dr["RealizovanaUslugaID"],
                        HospitalizacijaID   = (int)dr["HospitalizacijaID"],
                        PacijentID          = (int)dr["PacijentID"],
                        RedniBroj           = (int)dr["RedniBroj"],
                        Cena                = (decimal)dr["Cena"],
                        Otkazana            = (bool)dr["Otkazana"],
                        Komentar            = dr["Komentar"] == DBNull.Value ? null : dr["Komentar"].ToString(),
                        DatumUnosa          = (DateTime)dr["DatumUnosa"]
                    };
                }
            }
            return null;
        }

        public bool DodajRealizovanuUslugu(RealizovanaUslugaKlasa ru)
        {
            string upit = @"
                INSERT INTO RealizovanaUsluga (HospitalizacijaID, PacijentID, RedniBroj, Cena, Otkazana, Komentar)
                VALUES (@hospId, @pacId, @redBr, @cena, @otk, @kom)";
            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand(upit, con))
                {
                    cmd.Parameters.AddWithValue("@hospId", ru.HospitalizacijaID);
                    cmd.Parameters.AddWithValue("@pacId",  ru.PacijentID);
                    cmd.Parameters.AddWithValue("@redBr",  ru.RedniBroj);
                    cmd.Parameters.AddWithValue("@cena",   ru.Cena);
                    cmd.Parameters.AddWithValue("@otk",    ru.Otkazana);
                    cmd.Parameters.AddWithValue("@kom",    (object)ru.Komentar ?? DBNull.Value);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch { return false; }
        }

        public bool IzmeniRealizovanuUslugu(RealizovanaUslugaKlasa ru)
        {
            string upit = @"
                UPDATE RealizovanaUsluga SET
                    HospitalizacijaID=@hospId, PacijentID=@pacId,
                    RedniBroj=@redBr, Cena=@cena,
                    Otkazana=@otk, Komentar=@kom
                WHERE RealizovanaUslugaID=@id";
            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand(upit, con))
                {
                    cmd.Parameters.AddWithValue("@hospId", ru.HospitalizacijaID);
                    cmd.Parameters.AddWithValue("@pacId",  ru.PacijentID);
                    cmd.Parameters.AddWithValue("@redBr",  ru.RedniBroj);
                    cmd.Parameters.AddWithValue("@cena",   ru.Cena);
                    cmd.Parameters.AddWithValue("@otk",    ru.Otkazana);
                    cmd.Parameters.AddWithValue("@kom",    (object)ru.Komentar ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@id",     ru.RealizovanaUslugaID);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch { return false; }
        }

        public bool ObrisiRealizovanuUslugu(int id)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand(
                    "DELETE FROM RealizovanaUsluga WHERE RealizovanaUslugaID=@id", con))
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
