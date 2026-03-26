using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using KlasePodataka.SPKlase;

namespace KorisnickiInterfejs
{
     public partial class PocetnaPage : Page
     {
          protected void Page_Load(object sender, EventArgs e)
          {
               if (!IsPostBack)
               {
                    // Prikaz korisničkog imena
                    if (Session["ImePrezime"] != null)
                         litKorisnik.Text = Session["ImePrezime"].ToString();

                    UcitajStatistiku();
               }
          }

          private void UcitajStatistiku()
          {
               try
               {
                    string cs = ConfigurationManager.ConnectionStrings["MedicinskiSistemConn"].ConnectionString;
                    var db = new SPHospitalizacijaDBKlasa(cs);

                    DataTable dtHosp = db.DajSveHospitalizacije();
                    litBrojHospitalizacija.Text = dtHosp.Rows.Count.ToString();

                    // Broj hitnih
                    int hitnih = 0;
                    foreach (DataRow red in dtHosp.Rows)
                    {
                         if (red["Hitno"] != DBNull.Value && (bool)red["Hitno"])
                              hitnih++;
                    }
                    litBrojHitnih.Text = hitnih.ToString();

                    // Broj realizovanih usluga
                    var dbUsluge = new SPRealizovanaUslugaDBKlasa(cs);
                    DataTable dtUsluge = dbUsluge.DajSveRealizovaneUsluge();
                    litBrojUsluga.Text = dtUsluge.Rows.Count.ToString();
               }
               catch
               {
                    litBrojHospitalizacija.Text = "—";
                    litBrojUsluga.Text = "—";
                    litBrojHitnih.Text = "—";
               }
          }
     }
}
