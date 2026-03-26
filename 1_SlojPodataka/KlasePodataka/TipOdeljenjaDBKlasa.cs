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
     // Klasa koja upravlja podacima o Tipovima Odeljenja
     public class TipOdeljenjaDBKlasa : TabelaKlasa
     {
          public TipOdeljenjaDBKlasa(KonekcijaKlasa konekcija, string nazivTabele)
              : base(konekcija, nazivTabele) { }

          // Vraća sve tipove odeljenja iz baze
          public DataSet DajSveTipoveOdeljenja()
          {
               return this.DajPodatke("SELECT * FROM TipoviOdeljenja");
          }

          // Dodaje novi tip odeljenja u tabelu "TipoviOdeljenja"
          public bool DodajTipOdeljenja(TipOdeljenjaKlasa t)
          {
               string upit = $"INSERT INTO TipoviOdeljenja (Naziv, Skracenica) " +
                             $"VALUES ('{t.Naziv}', '{t.Skracenica}')";

               return this.IzvrsiAzuriranje(upit);
          }

          // Brisanje tipa odeljenja
          public bool ObrisiTipOdeljenja(int tipOdeljenjaId)
          {
               string upit = $"DELETE FROM TipoviOdeljenja WHERE TipOdeljenjaID = {tipOdeljenjaId}";
               return this.IzvrsiAzuriranje(upit);
          }

          // Izmena tipa odeljenja
          public bool IzmeniTipOdeljenja(TipOdeljenjaKlasa t)
          {
               string upit = $"UPDATE TipoviOdeljenja SET " +
                             $"Naziv = '{t.Naziv}', " +
                             $"Skracenica = '{t.Skracenica}' " +
                             $"WHERE TipOdeljenjaID = {t.TipOdeljenjaID}";

               return this.IzvrsiAzuriranje(upit);
          }
     }
}
