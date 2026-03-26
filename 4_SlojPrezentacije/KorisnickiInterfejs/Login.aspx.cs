using System;
using System.Data;
using System.Web.Security;
using System.Web.UI;
using System.Configuration;
using PrezentacionaLogika;

namespace KorisnickiInterfejs
{
     public partial class LoginPage : Page
     {
          protected void Page_Load(object sender, EventArgs e)
          {
               // Ako je već ulogovan, preusmeri
               if (Session["KorisnikID"] != null)
                    Response.Redirect("~/Pocetna.aspx");
          }

          protected void btnPrijava_Click(object sender, EventArgs e)
          {
               string cs = ConfigurationManager.ConnectionStrings["MedicinskiSistemConn"].ConnectionString;
               FormaLoginKlasa forma = new FormaLoginKlasa(cs);

               DataTable dt = forma.ProveraKorisnika(txtEmail.Text.Trim(), txtLozinka.Text);
               if (dt != null && dt.Rows.Count > 0)
               {
                    Session["KorisnikID"] = dt.Rows[0]["KorisnikID"];
                    Session["ImePrezime"] = dt.Rows[0]["Ime"] + " " + dt.Rows[0]["Prezime"];
                    Session["Uloga"] = dt.Rows[0]["Uloga"];

                    FormsAuthentication.SetAuthCookie(txtEmail.Text.Trim(), false);
                    Response.Redirect("~/Pocetna.aspx");
               }
               else
               {
                    lblGreska.Text = "Pogrešan email ili lozinka.";
                    lblGreska.Visible = true;
               }
          }
     }
}
