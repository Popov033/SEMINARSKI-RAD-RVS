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
     // Klasa koja upravlja podacima o Pacijentima
     public class PacijentDBKlasa : TabelaKlasa
     {
          public PacijentDBKlasa(KonekcijaKlasa konekcija, string nazivTabele)
              : base(konekcija, nazivTabele) { }

          // Vraća sve pacijente iz baze
          public DataSet DajSvePacijente()
          {
               return this.DajPodatke("SELECT * FROM Pacijenti");
          }

          // Dodaje novog pacijenta u tabelu "Pacijenti"
          public bool DodajPacijenta(PacijentKlasa p)
          {
               string upit = $"INSERT INTO Pacijenti (Ime, Prezime, JMBG, DatumRodjenja, OdeljenjeID, TipOdeljenjaID, Aktivan) " +
                             $"VALUES ('{p.Ime}', '{p.Prezime}', '{p.JMBG}', '{p.DatumRodjenja:yyyy-MM-dd}', {p.OdeljenjeID}, {p.TipOdeljenjaID}, {(p.Aktivan ? 1 : 0)})";

               return this.IzvrsiAzuriranje(upit);
          }

          // Brisanje pacijenta
          public bool ObrisiPacijenta(int pacijentId)
          {
               string upit = $"DELETE FROM Pacijenti WHERE PacijentID = {pacijentId}";
               return this.IzvrsiAzuriranje(upit);
          }

          // Izmena pacijenta
          public bool IzmeniPacijenta(PacijentKlasa p)
          {
               string upit = $"UPDATE Pacijenti SET " +
                             $"Ime = '{p.Ime}', " +
                             $"Prezime = '{p.Prezime}', " +
                             $"JMBG = '{p.JMBG}', " +
                             $"DatumRodjenja = '{p.DatumRodjenja:yyyy-MM-dd}', " +
                             $"OdeljenjeID = {p.OdeljenjeID}, " +
                             $"TipOdeljenjaID = {p.TipOdeljenjaID}, " +
                             $"Aktivan = {(p.Aktivan ? 1 : 0)} " +
                             $"WHERE PacijentID = {p.PacijentID}";

               return this.IzvrsiAzuriranje(upit);
          }
     }
}
