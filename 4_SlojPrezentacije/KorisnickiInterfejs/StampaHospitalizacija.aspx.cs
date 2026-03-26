using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using PrezentacionaLogika;

namespace KorisnickiInterfejs
{
     public partial class StampaHospitalizacija : Page
     {
          private FormaHospitalizacijaEditKlasa _logika;

          protected void Page_Load(object sender, EventArgs e)
          {
               string cs = ConfigurationManager.ConnectionStrings["MedicinskiSistemConn"].ConnectionString;
               _logika = new FormaHospitalizacijaEditKlasa(cs);

               if (!IsPostBack)
               {
                    UcitajTipoveOdeljenja();
                    PrikaziSveHospitalizacije();
               }
          }

          private void UcitajTipoveOdeljenja()
          {
               DataTable dt = _logika.DajTipoveOdeljenja();
               ddlTipOdeljenja.DataSource = dt;
               ddlTipOdeljenja.DataTextField = "Naziv";
               ddlTipOdeljenja.DataValueField = "TipOdeljenjaID";
               ddlTipOdeljenja.DataBind();
               ddlTipOdeljenja.Items.Insert(0, new ListItem("-- Svi tipovi --", "0"));
          }

          protected void btnPrikaziSve_Click(object sender, EventArgs e)
          {
               lblPoruka.Visible = false;
               txtDatumOd.Text = "";
               txtDatumDo.Text = "";
               ddlTipOdeljenja.SelectedIndex = 0;
               PrikaziSveHospitalizacije();
          }

          private void PrikaziSveHospitalizacije()
          {
               DataTable dt = _logika.PripremiZaStampuSve();
               gvHospitalizacije.DataSource = dt;
               gvHospitalizacije.DataBind();
          }

          protected void btnFiltriraj_Click(object sender, EventArgs e)
          {
               lblPoruka.Visible = false;
               string poruka;

               DataTable dt = _logika.PripremiZaStampuParametarski(
                   txtDatumOd.Text,
                   txtDatumDo.Text,
                   ddlTipOdeljenja.SelectedValue,
                   out poruka);

               if (dt != null)
               {
                    gvHospitalizacije.DataSource = dt;
                    gvHospitalizacije.DataBind();
               }
               else
               {
                    lblPoruka.Text = poruka;
                    lblPoruka.Visible = true;
                    gvHospitalizacije.DataSource = null;
                    gvHospitalizacije.DataBind();
               }
          }
     }
}
