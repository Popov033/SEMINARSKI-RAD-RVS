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
     // Klasa koja upravlja podacima o Odeljenjima
     public class OdeljenjeDBKlasa : TabelaKlasa
     {
          public OdeljenjeDBKlasa(KonekcijaKlasa konekcija, string nazivTabele)
              : base(konekcija, nazivTabele) { }

          // Vraća sva odeljenja iz baze
          public DataSet DajSvaOdeljenja()
          {
               return this.DajPodatke("SELECT * FROM Odeljenja");
          }

          // Dodaje novo odeljenje u tabelu "Odeljenja"
          public bool DodajOdeljenje(OdeljenjeKlasa o)
          {
               string upit = $"INSERT INTO Odeljenja (Naziv, Sprat, BrojKreveta, Telefon, Email, TipOdeljenjaID) " +
                             $"VALUES ('{o.Naziv}', {o.Sprat}, {o.BrojKreveta}, '{o.Telefon}', '{o.Email}', {o.TipOdeljenjaID})";

               return this.IzvrsiAzuriranje(upit);
          }

          // Brisanje odeljenja
          public bool ObrisiOdeljenje(int odeljenjeId)
          {
               string upit = $"DELETE FROM Odeljenja WHERE OdeljenjeID = {odeljenjeId}";
               return this.IzvrsiAzuriranje(upit);
          }

          // Izmena odeljenja
          public bool IzmeniOdeljenje(OdeljenjeKlasa o)
          {
               string upit = $"UPDATE Odeljenja SET " +
                             $"Naziv = '{o.Naziv}', " +
                             $"Sprat = {o.Sprat}, " +
                             $"BrojKreveta = {o.BrojKreveta}, " +
                             $"Telefon = '{o.Telefon}', " +
                             $"Email = '{o.Email}', " +
                             $"TipOdeljenjaID = {o.TipOdeljenjaID} " +
                             $"WHERE OdeljenjeID = {o.OdeljenjeID}";

               return this.IzvrsiAzuriranje(upit);
          }
     }
}
