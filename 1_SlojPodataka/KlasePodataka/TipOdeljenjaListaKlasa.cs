using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KlasePodataka.Entiteti;

namespace KlasePodataka
{
     public class TipOdeljenjaListaKlasa
     {
          private List<TipOdeljenjaKlasa> _listaTipovaOdeljenja;

          public List<TipOdeljenjaKlasa> ListaTipovaOdeljenja
          {
               get { return _listaTipovaOdeljenja; }
               set
               {
                    if (_listaTipovaOdeljenja != value)
                         _listaTipovaOdeljenja = value;
               }
          }

          public TipOdeljenjaListaKlasa()
          {
               _listaTipovaOdeljenja = new List<TipOdeljenjaKlasa>();
          }

          public void DodajTipOdeljenja(TipOdeljenjaKlasa t)
          {
               _listaTipovaOdeljenja.Add(t);
          }

          public void ObrisiTipOdeljenja(TipOdeljenjaKlasa t)
          {
               _listaTipovaOdeljenja.Remove(t);
          }

          public void ObrisiNaPoziciji(int index)
          {
               _listaTipovaOdeljenja.RemoveAt(index);
          }

          public void IzmeniTipOdeljenja(TipOdeljenjaKlasa stari, TipOdeljenjaKlasa novi)
          {
               int i = _listaTipovaOdeljenja.IndexOf(stari);
               if (i >= 0)
               {
                    _listaTipovaOdeljenja.RemoveAt(i);
                    _listaTipovaOdeljenja.Insert(i, novi);
               }
          }
     }
}
