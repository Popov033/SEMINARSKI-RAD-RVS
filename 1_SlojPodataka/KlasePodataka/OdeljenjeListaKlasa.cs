using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KlasePodataka.Entiteti;

namespace KlasePodataka
{
     public class OdeljenjeListaKlasa
     {
          private List<OdeljenjeKlasa> _listaOdeljenja;

          public List<OdeljenjeKlasa> ListaOdeljenja
          {
               get { return _listaOdeljenja; }
               set
               {
                    if (_listaOdeljenja != value)
                         _listaOdeljenja = value;
               }
          }

          public OdeljenjeListaKlasa()
          {
               _listaOdeljenja = new List<OdeljenjeKlasa>();
          }

          public void DodajOdeljenje(OdeljenjeKlasa o)
          {
               _listaOdeljenja.Add(o);
          }

          public void ObrisiOdeljenje(OdeljenjeKlasa o)
          {
               _listaOdeljenja.Remove(o);
          }

          public void ObrisiNaPoziciji(int index)
          {
               _listaOdeljenja.RemoveAt(index);
          }

          public void IzmeniOdeljenje(OdeljenjeKlasa staro, OdeljenjeKlasa novo)
          {
               int i = _listaOdeljenja.IndexOf(staro);
               if (i >= 0)
               {
                    _listaOdeljenja.RemoveAt(i);
                    _listaOdeljenja.Insert(i, novo);
               }
          }
     }
}
