using System;
using System.Data;
using System.Data.SqlClient;
using KlasePodataka.Entiteti;

namespace KlasePodataka.SPKlase
{
    public class SPOdeljenjeDBKlasa
    {
        private string _connectionString;

        public SPOdeljenjeDBKlasa(string connectionString)
        {
            _connectionString = connectionString;
        }

        public DataTable DajSvaOdeljenja()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT OdeljenjeID, Naziv, Sprat, BrojKreveta, Telefon, Email, TipOdeljenjaID FROM Odeljenje ORDER BY Naziv", con))
            {
                con.Open();
                new SqlDataAdapter(cmd).Fill(dt);
            }
            return dt;
        }

        public OdeljenjeKlasa UcitajPoId(int odeljenjeId)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM Odeljenje WHERE OdeljenjeID=@id", con))
            {
                cmd.Parameters.AddWithValue("@id", odeljenjeId);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                    return new OdeljenjeKlasa
                    {
                        OdeljenjeID    = (int)dr["OdeljenjeID"],
                        Naziv          = dr["Naziv"].ToString(),
                        Sprat          = (int)dr["Sprat"],
                        BrojKreveta    = (int)dr["BrojKreveta"],
                        Telefon        = dr["Telefon"] == DBNull.Value ? null : dr["Telefon"].ToString(),
                        Email          = dr["Email"]   == DBNull.Value ? null : dr["Email"].ToString(),
                        TipOdeljenjaID = (int)dr["TipOdeljenjaID"]
                    };
            }
            return null;
        }

        public bool DodajOdeljenje(OdeljenjeKlasa o)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Odeljenje (Naziv,Sprat,BrojKreveta,Telefon,Email,TipOdeljenjaID) VALUES (@n,@s,@bk,@t,@e,@tipId)", con))
                {
                    cmd.Parameters.AddWithValue("@n",     o.Naziv);
                    cmd.Parameters.AddWithValue("@s",     o.Sprat);
                    cmd.Parameters.AddWithValue("@bk",    o.BrojKreveta);
                    cmd.Parameters.AddWithValue("@t",     (object)o.Telefon ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@e",     (object)o.Email   ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@tipId", o.TipOdeljenjaID);
                    con.Open(); cmd.ExecuteNonQuery(); return true;
                }
            }
            catch { return false; }
        }

        public bool IzmeniOdeljenje(OdeljenjeKlasa o)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE Odeljenje SET Naziv=@n,Sprat=@s,BrojKreveta=@bk,Telefon=@t,Email=@e,TipOdeljenjaID=@tipId WHERE OdeljenjeID=@id", con))
                {
                    cmd.Parameters.AddWithValue("@n",     o.Naziv);
                    cmd.Parameters.AddWithValue("@s",     o.Sprat);
                    cmd.Parameters.AddWithValue("@bk",    o.BrojKreveta);
                    cmd.Parameters.AddWithValue("@t",     (object)o.Telefon ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@e",     (object)o.Email   ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@tipId", o.TipOdeljenjaID);
                    cmd.Parameters.AddWithValue("@id",    o.OdeljenjeID);
                    con.Open(); cmd.ExecuteNonQuery(); return true;
                }
            }
            catch { return false; }
        }

        public bool ObrisiOdeljenje(int id)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand("DELETE FROM Odeljenje WHERE OdeljenjeID=@id", con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    con.Open(); cmd.ExecuteNonQuery(); return true;
                }
            }
            catch { return false; }
        }
    }
}
