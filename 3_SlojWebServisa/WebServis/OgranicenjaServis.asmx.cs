using System;
using System.IO;
using System.Web.Services;
using System.Xml;

namespace WebServis
{
     // DTO za pravila cenovnika
     public class PraviloCenovnikaDto
     {
          public decimal OdCena { get; set; }
          public decimal DoCena { get; set; }
          public string Opis { get; set; }
     }

     [WebService(Namespace = "http://medicinski.rs/")]
     [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
     [System.ComponentModel.ToolboxItem(false)]
     public class OgranicenjaServis : WebService
     {
          private XmlDocument _xml;

          private XmlDocument DajXml()
          {
               if (_xml == null)
               {
                    _xml = new XmlDocument();
                    string putanja = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "XML", "Ogranicenja.xml");
                    _xml.Load(putanja);
               }
               return _xml;
          }

          private string CitajVrednost(string tag)
          {
               XmlNode node = DajXml().SelectSingleNode($"/Ogranicenja/{tag}");
               return node?.InnerText ?? string.Empty;
          }

          // ======= HOSPITALIZACIJA =======

          [WebMethod]
          public int MinBrojPacijenata() => int.Parse(CitajVrednost("MinBrojPacijenata"));

          [WebMethod]
          public int MaxBrojPacijenata() => int.Parse(CitajVrednost("MaxBrojPacijenata"));

          [WebMethod]
          public string PorukaUcesnici() => CitajVrednost("PorukaUcesnici");

          [WebMethod]
          public int MaxTrajanjeDana() => int.Parse(CitajVrednost("MaxTrajanjeDana"));

          [WebMethod]
          public string PorukaTrajanjeMax() => CitajVrednost("PorukaTrajanjeMax");

          [WebMethod]
          public string PorukaDatumRedosled() => CitajVrednost("PorukaDatumRedosled");

          [WebMethod]
          public string PorukaDatumProslost() => CitajVrednost("PorukaDatumProslost");

          [WebMethod]
          public bool DozvoliProslost() => bool.Parse(CitajVrednost("DozvoliProslost"));

          [WebMethod]
          public int MinNazivDuzina() => int.Parse(CitajVrednost("MinNazivDuzina"));

          [WebMethod]
          public string PorukaMinNaziv() => CitajVrednost("PorukaMinNaziv");

          [WebMethod]
          public int MinLokacijaDuzina() => int.Parse(CitajVrednost("MinLokacijaDuzina"));

          [WebMethod]
          public string PorukaMinLokacija() => CitajVrednost("PorukaMinLokacija");

          [WebMethod]
          public int MinPacijenataHitno() => int.Parse(CitajVrednost("MinPacijenataHitno"));

          [WebMethod]
          public string PorukaMinPacijenataHitno() => CitajVrednost("PorukaMinPacijenataHitno");

          // ======= REALIZOVANA USLUGA =======

          [WebMethod]
          public int MinRedniBroj() => int.Parse(CitajVrednost("MinRedniBroj"));

          [WebMethod]
          public int MaxRedniBroj() => int.Parse(CitajVrednost("MaxRedniBroj"));

          [WebMethod]
          public string PorukaRedniBrojOpseg() => CitajVrednost("PorukaRedniBrojOpseg");

          [WebMethod]
          public decimal MaxCena() => decimal.Parse(CitajVrednost("MaxCena"),
              System.Globalization.CultureInfo.InvariantCulture);

          [WebMethod]
          public string PorukaCena() => CitajVrednost("PorukaCena");

          [WebMethod]
          public bool KomentarObavezanZaOtkazanu() =>
              bool.Parse(CitajVrednost("KomentarObavezanZaOtkazanu"));

          [WebMethod]
          public string PorukaKomentarOtk() => CitajVrednost("PorukaKomentarOtk");

          [WebMethod]
          public PraviloCenovnikaDto[] DajPravilaCenovnika()
          {
               XmlNodeList cvorovi = DajXml().SelectNodes("/Ogranicenja/PravilaCenovnika/Pravilo");
               var lista = new System.Collections.Generic.List<PraviloCenovnikaDto>();
               foreach (XmlNode n in cvorovi)
               {
                    lista.Add(new PraviloCenovnikaDto
                    {
                         OdCena = decimal.Parse(n["OdCena"].InnerText),
                         DoCena = decimal.Parse(n["DoCena"].InnerText),
                         Opis = n["Opis"].InnerText
                    });
               }
               return lista.ToArray();
          }

          // ======= PACIJENT =======

          [WebMethod]
          public int JMBGDuzina() => int.Parse(CitajVrednost("JMBGDuzina"));

          [WebMethod]
          public string PorukaJMBG() => CitajVrednost("PorukaJMBG");

          [WebMethod]
          public int MinStarostGodina() => int.Parse(CitajVrednost("MinStarostGodina"));

          [WebMethod]
          public string PorukaMinStarost() => CitajVrednost("PorukaMinStarost");

          [WebMethod]
          public int MaxStarostGodina() => int.Parse(CitajVrednost("MaxStarostGodina"));

          [WebMethod]
          public string PorukaMaxStarost() => CitajVrednost("PorukaMaxStarost");

          // ======= ODELJENJE =======

          [WebMethod]
          public string TelefonRegex() => CitajVrednost("TelefonRegex");

          [WebMethod]
          public string PorukaOdeljenjeTelefon() => CitajVrednost("PorukaOdeljenjeTelefon");

          [WebMethod]
          public string EmailRegex() => CitajVrednost("EmailRegex");

          [WebMethod]
          public string PorukaOdeljenjeEmail() => CitajVrednost("PorukaOdeljenjeEmail");
     }
}
