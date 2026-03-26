using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KlasePodataka.Entiteti;

namespace KlasePodataka
{
     public class RealizovanaUslugaListaKlasa
     {
          private List<RealizovanaUslugaKlasa> _listaRealizovanihUsluga;

          public List<RealizovanaUslugaKlasa> ListaRealizovanihUsluga
          {
               get { return _listaRealizovanihUsluga; }
               set
               {
                    if (_listaRealizovanihUsluga != value)
                         _listaRealizovanihUsluga = value;
               }
          }

          public RealizovanaUslugaListaKlasa()
          {
               _listaRealizovanihUsluga = new List<RealizovanaUslugaKlasa>();
          }

          public void DodajRealizovanuUslugu(RealizovanaUslugaKlasa r)
          {
               _listaRealizovanihUsluga.Add(r);
          }

          public void ObrisiRealizovanuUslugu(RealizovanaUslugaKlasa r)
          {
               _listaRealizovanihUsluga.Remove(r);
          }

          public void ObrisiNaPoziciji(int index)
          {
               _listaRealizovanihUsluga.RemoveAt(index);
          }

          public void IzmeniRealizovanuUslugu(RealizovanaUslugaKlasa stara, RealizovanaUslugaKlasa nova)
          {
               int i = _listaRealizovanihUsluga.IndexOf(stara);
               if (i >= 0)
               {
                    _listaRealizovanihUsluga.RemoveAt(i);
                    _listaRealizovanihUsluga.Insert(i, nova);
               }
          }
     }
}
