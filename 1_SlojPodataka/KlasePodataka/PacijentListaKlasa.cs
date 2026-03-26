using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KlasePodataka.Entiteti;

namespace KlasePodataka
{
     public class PacijentListaKlasa
     {
          private List<PacijentKlasa> _listaPacijenata;

          public List<PacijentKlasa> ListaPacijenata
          {
               get { return _listaPacijenata; }
               set
               {
                    if (_listaPacijenata != value)
                         _listaPacijenata = value;
               }
          }

          public PacijentListaKlasa()
          {
               _listaPacijenata = new List<PacijentKlasa>();
          }

          public void DodajPacijenta(PacijentKlasa p)
          {
               _listaPacijenata.Add(p);
          }

          public void ObrisiPacijenta(PacijentKlasa p)
          {
               _listaPacijenata.Remove(p);
          }

          public void ObrisiNaPoziciji(int index)
          {
               _listaPacijenata.RemoveAt(index);
          }

          public void IzmeniPacijenta(PacijentKlasa stari, PacijentKlasa novi)
          {
               int i = _listaPacijenata.IndexOf(stari);
               if (i >= 0)
               {
                    _listaPacijenata.RemoveAt(i);
                    _listaPacijenata.Insert(i, novi);
               }
          }
     }
}
