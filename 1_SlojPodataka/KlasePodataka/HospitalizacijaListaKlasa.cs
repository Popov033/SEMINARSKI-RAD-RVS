using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KlasePodataka.Entiteti;

namespace KlasePodataka
{
     public class HospitalizacijaListaKlasa
     {
          private List<HospitalizacijaKlasa> _listaHospitalizacija;

          public List<HospitalizacijaKlasa> ListaHospitalizacija
          {
               get { return _listaHospitalizacija; }
               set
               {
                    if (_listaHospitalizacija != value)
                         _listaHospitalizacija = value;
               }
          }

          public HospitalizacijaListaKlasa()
          {
               _listaHospitalizacija = new List<HospitalizacijaKlasa>();
          }

          public void DodajHospitalizaciju(HospitalizacijaKlasa h)
          {
               _listaHospitalizacija.Add(h);
          }

          public void ObrisiHospitalizaciju(HospitalizacijaKlasa h)
          {
               _listaHospitalizacija.Remove(h);
          }

          public void ObrisiNaPoziciji(int index)
          {
               _listaHospitalizacija.RemoveAt(index);
          }

          public void IzmeniHospitalizaciju(HospitalizacijaKlasa stara, HospitalizacijaKlasa nova)
          {
               int i = _listaHospitalizacija.IndexOf(stara);
               if (i >= 0)
               {
                    _listaHospitalizacija.RemoveAt(i);
                    _listaHospitalizacija.Insert(i, nova);
               }
          }
     }
}
