using System;
using System.Data;
using System.Data.SqlClient;
using KlasePodataka.Entiteti;

namespace KlasePodataka.SPKlase
{
    public class SPHospitalizacijaDBKlasa
    {
        private string _connectionString;

        public SPHospitalizacijaDBKlasa(string connectionString)
        {
            _connectionString = connectionString;
        }

        // -------------------------------------------------------
        // Daj sve tipove odeljenja (za prikaz u formi)
        // -------------------------------------------------------
        public DataTable DajSveTipoveOdeljenja()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT TipOdeljenjaID, Naziv, Skracenica FROM TipOdeljenja ORDER BY Naziv", con))
            {
                con.Open();
                new SqlDataAdapter(cmd).Fill(dt);
            }
            return dt;
        }

        // -------------------------------------------------------
        // Daj sve hospitalizacije (JOIN sa TipOdeljenja)
        // -------------------------------------------------------
        public DataTable DajSveHospitalizacije()
        {
            DataTable dt = new DataTable();
            string upit = @"
                SELECT h.HospitalizacijaID, h.Naziv, h.Lokacija, h.TipUsluge,
                       h.DatumPrijema, h.DatumOtpusta,
                       h.BrojPacijenata, h.Hitno, h.Napomena,
                       t.Naziv AS TipOdeljenjaJaz,
                       DATEDIFF(DAY, h.DatumPrijema, h.DatumOtpusta)+1 AS TrajanjeDana
                FROM Hospitalizacija h
                INNER JOIN TipOdeljenja t ON h.TipOdeljenjaID = t.TipOdeljenjaID
                ORDER BY h.DatumPrijema DESC";
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(upit, con))
            {
                con.Open();
                new SqlDataAdapter(cmd).Fill(dt);
            }
            return dt;
        }

        // -------------------------------------------------------
        // Ucitaj po ID
        // -------------------------------------------------------
        public HospitalizacijaKlasa UcitajPoId(int hospitalizacijaId)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT * FROM Hospitalizacija WHERE HospitalizacijaID = @id", con))
            {
                cmd.Parameters.AddWithValue("@id", hospitalizacijaId);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    return new HospitalizacijaKlasa
                    {
                        HospitalizacijaID = (int)dr["HospitalizacijaID"],
                        Naziv             = dr["Naziv"].ToString(),
                        Lokacija          = dr["Lokacija"].ToString(),
                        DatumPrijema      = (DateTime)dr["DatumPrijema"],
                        DatumOtpusta      = (DateTime)dr["DatumOtpusta"],
                        BrojPacijenata    = (int)dr["BrojPacijenata"],
                        TipOdeljenjaID    = (int)dr["TipOdeljenjaID"],
                        TipUsluge         = dr["TipUsluge"].ToString(),
                        Hitno             = (bool)dr["Hitno"],
                        Napomena          = dr["Napomena"] == DBNull.Value ? null : dr["Napomena"].ToString()
                    };
                }
            }
            return null;
        }

        // -------------------------------------------------------
        // Dodaj
        // -------------------------------------------------------
        public bool DodajHospitalizaciju(HospitalizacijaKlasa h)
        {
            string upit = @"
                INSERT INTO Hospitalizacija
                    (Naziv, Lokacija, TipUsluge, DatumPrijema, DatumOtpusta, BrojPacijenata, TipOdeljenjaID, Hitno, Napomena)
                VALUES
                    (@naziv, @lokacija, @tipUsluge, @datPrij, @datOtp, @brPac, @tipOdId, @hitno, @nap)";
            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand(upit, con))
                {
                    cmd.Parameters.AddWithValue("@naziv",     h.Naziv);
                    cmd.Parameters.AddWithValue("@lokacija",  h.Lokacija);
                    cmd.Parameters.AddWithValue("@tipUsluge", h.TipUsluge ?? "Opsta");
                    cmd.Parameters.AddWithValue("@datPrij",   h.DatumPrijema);
                    cmd.Parameters.AddWithValue("@datOtp",    h.DatumOtpusta);
                    cmd.Parameters.AddWithValue("@brPac",     h.BrojPacijenata);
                    cmd.Parameters.AddWithValue("@tipOdId",   h.TipOdeljenjaID);
                    cmd.Parameters.AddWithValue("@hitno",     h.Hitno);
                    cmd.Parameters.AddWithValue("@nap",       (object)h.Napomena ?? DBNull.Value);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch { return false; }
        }

        // -------------------------------------------------------
        // Izmeni
        // -------------------------------------------------------
        public bool IzmeniHospitalizaciju(HospitalizacijaKlasa h)
        {
            string upit = @"
                UPDATE Hospitalizacija SET
                    Naziv=@naziv, Lokacija=@lokacija, TipUsluge=@tipUsluge,
                    DatumPrijema=@datPrij, DatumOtpusta=@datOtp,
                    BrojPacijenata=@brPac, TipOdeljenjaID=@tipOdId,
                    Hitno=@hitno, Napomena=@nap
                WHERE HospitalizacijaID=@id";
            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand(upit, con))
                {
                    cmd.Parameters.AddWithValue("@naziv",     h.Naziv);
                    cmd.Parameters.AddWithValue("@lokacija",  h.Lokacija);
                    cmd.Parameters.AddWithValue("@tipUsluge", h.TipUsluge ?? "Opsta");
                    cmd.Parameters.AddWithValue("@datPrij",   h.DatumPrijema);
                    cmd.Parameters.AddWithValue("@datOtp",    h.DatumOtpusta);
                    cmd.Parameters.AddWithValue("@brPac",     h.BrojPacijenata);
                    cmd.Parameters.AddWithValue("@tipOdId",   h.TipOdeljenjaID);
                    cmd.Parameters.AddWithValue("@hitno",     h.Hitno);
                    cmd.Parameters.AddWithValue("@nap",       (object)h.Napomena ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@id",        h.HospitalizacijaID);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch { return false; }
        }

        // -------------------------------------------------------
        // Obrisi
        // -------------------------------------------------------
        public bool ObrisiHospitalizaciju(int id)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Hospitalizacija WHERE HospitalizacijaID=@id", con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch { return false; }
        }

        // -------------------------------------------------------
        // Za stampu (parametarska)
        // -------------------------------------------------------
        public DataTable DajHospitalizacijeZaStampu(DateTime? datumOd, DateTime? datumDo, int? tipOdeljenjaId)
        {
            DataTable dt = new DataTable();
            string upit = @"
                SELECT h.HospitalizacijaID AS [ID],
                       h.Naziv AS [Naziv Hospitalizacije],
                       h.Lokacija AS [Lokacija],
                       h.TipUsluge AS [Tip Usluge],
                       h.DatumPrijema AS [Datum Prijema],
                       h.DatumOtpusta AS [Datum Otpusta],
                       h.BrojPacijenata AS [Broj Pacijenata],
                       CASE WHEN h.Hitno = 1 THEN 'Da' ELSE 'Ne' END AS [Hitno],
                       t.Naziv AS [Tip Odeljenja],
                       DATEDIFF(DAY, h.DatumPrijema, h.DatumOtpusta) + 1 AS [Trajanje (Dani)]
                FROM Hospitalizacija h
                INNER JOIN TipOdeljenja t ON h.TipOdeljenjaID = t.TipOdeljenjaID
                WHERE 1=1 ";

            if (datumOd.HasValue)    upit += " AND h.DatumPrijema >= @datumOd ";
            if (datumDo.HasValue)    upit += " AND h.DatumPrijema <= @datumDo ";
            if (tipOdeljenjaId.HasValue && tipOdeljenjaId.Value > 0)
                                     upit += " AND h.TipOdeljenjaID = @tipOdeljenjaId ";

            upit += " ORDER BY h.DatumPrijema DESC";

            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(upit, con))
            {
                if (datumOd.HasValue)    cmd.Parameters.AddWithValue("@datumOd",     datumOd.Value);
                if (datumDo.HasValue)    cmd.Parameters.AddWithValue("@datumDo",     datumDo.Value);
                if (tipOdeljenjaId.HasValue && tipOdeljenjaId.Value > 0)
                    cmd.Parameters.AddWithValue("@tipOdeljenjaId", tipOdeljenjaId.Value);

                con.Open();
                new SqlDataAdapter(cmd).Fill(dt);
            }
            return dt;
        }
    }
}
