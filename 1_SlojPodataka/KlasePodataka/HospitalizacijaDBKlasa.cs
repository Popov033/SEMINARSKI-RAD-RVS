using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using DBUtils;
using KlasePodataka.Entiteti;

namespace KlasePodataka
{
     // Klasa koja upravlja podacima o Hospitalizacijama
     public class HospitalizacijaDBKlasa : TabelaKlasa
     {
          public HospitalizacijaDBKlasa(KonekcijaKlasa konekcija, string nazivTabele)
              : base(konekcija, nazivTabele) { }

          // Vraća sve hospitalizacije iz baze
          public DataSet DajSveHospitalizacije()
          {
               return this.DajPodatke("SELECT * FROM Hospitalizacije");
          }

          // Dodaje novu hospitalizaciju u tabelu "Hospitalizacije"
          public bool DodajHospitalizaciju(HospitalizacijaKlasa h)
          {
               string upit = $"INSERT INTO Hospitalizacije (Naziv, Lokacija, DatumPrijema, DatumOtpusta, BrojPacijenata, TipOdeljenjaID, Hitno, TipUsluge, Napomena) " +
                             $"VALUES ('{h.Naziv}', '{h.Lokacija}', '{h.DatumPrijema:yyyy-MM-dd}', '{h.DatumOtpusta:yyyy-MM-dd}', {h.BrojPacijenata}, {h.TipOdeljenjaID}, {(h.Hitno ? 1 : 0)}, '{h.TipUsluge}', '{h.Napomena}')";

               return this.IzvrsiAzuriranje(upit);
          }

          // Brisanje hospitalizacije
          public bool ObrisiHospitalizaciju(int hospitalizacijaId)
          {
               string upit = $"DELETE FROM Hospitalizacije WHERE HospitalizacijaID = {hospitalizacijaId}";
               return this.IzvrsiAzuriranje(upit);
          }

          // Izmena hospitalizacije
          public bool IzmeniHospitalizaciju(HospitalizacijaKlasa h)
          {
               string upit = $"UPDATE Hospitalizacije SET " +
                             $"Naziv = '{h.Naziv}', " +
                             $"Lokacija = '{h.Lokacija}', " +
                             $"DatumPrijema = '{h.DatumPrijema:yyyy-MM-dd}', " +
                             $"DatumOtpusta = '{h.DatumOtpusta:yyyy-MM-dd}', " +
                             $"BrojPacijenata = {h.BrojPacijenata}, " +
                             $"TipOdeljenjaID = {h.TipOdeljenjaID}, " +
                             $"Hitno = {(h.Hitno ? 1 : 0)}, " +
                             $"TipUsluge = '{h.TipUsluge}', " +
                             $"Napomena = '{h.Napomena}' " +
                             $"WHERE HospitalizacijaID = {h.HospitalizacijaID}";

               return this.IzvrsiAzuriranje(upit);
          }
     }
}
