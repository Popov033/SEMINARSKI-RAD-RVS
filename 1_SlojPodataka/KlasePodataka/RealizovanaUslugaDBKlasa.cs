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
     // Klasa koja upravlja podacima o Realizovanim Uslugama
     public class RealizovanaUslugaDBKlasa : TabelaKlasa
     {
          public RealizovanaUslugaDBKlasa(KonekcijaKlasa konekcija, string nazivTabele)
              : base(konekcija, nazivTabele) { }

          // Vraća sve realizovane usluge iz baze
          public DataSet DajSveRealizovaneUsluge()
          {
               return this.DajPodatke("SELECT * FROM RealizovaneUsluge");
          }

          // Dodaje novu realizovanu uslugu u tabelu "RealizovaneUsluge"
          public bool DodajRealizovanuUslugu(RealizovanaUslugaKlasa r)
          {
               string upit = $"INSERT INTO RealizovaneUsluge (HospitalizacijaID, PacijentID, RedniBroj, Cena, Otkazana, Komentar, DatumUnosa) " +
                             $"VALUES ({r.HospitalizacijaID}, {r.PacijentID}, {r.RedniBroj}, {r.Cena.ToString(System.Globalization.CultureInfo.InvariantCulture)}, {(r.Otkazana ? 1 : 0)}, '{r.Komentar}', '{r.DatumUnosa:yyyy-MM-dd}')";

               return this.IzvrsiAzuriranje(upit);
          }

          // Brisanje realizovane usluge
          public bool ObrisiRealizovanuUslugu(int realizovanaUslugaId)
          {
               string upit = $"DELETE FROM RealizovaneUsluge WHERE RealizovanaUslugaID = {realizovanaUslugaId}";
               return this.IzvrsiAzuriranje(upit);
          }

          // Izmena realizovane usluge
          public bool IzmeniRealizovanuUslugu(RealizovanaUslugaKlasa r)
          {
               string upit = $"UPDATE RealizovaneUsluge SET " +
                             $"HospitalizacijaID = {r.HospitalizacijaID}, " +
                             $"PacijentID = {r.PacijentID}, " +
                             $"RedniBroj = {r.RedniBroj}, " +
                             $"Cena = {r.Cena.ToString(System.Globalization.CultureInfo.InvariantCulture)}, " +
                             $"Otkazana = {(r.Otkazana ? 1 : 0)}, " +
                             $"Komentar = '{r.Komentar}', " +
                             $"DatumUnosa = '{r.DatumUnosa:yyyy-MM-dd}' " +
                             $"WHERE RealizovanaUslugaID = {r.RealizovanaUslugaID}";

               return this.IzvrsiAzuriranje(upit);
          }
     }
}
