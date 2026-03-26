using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using PrezentacionaLogika;
using KlasePodataka.SPKlase;

namespace KorisnickiInterfejs
{
     public partial class HospitalizacijaUnosPage : Page
     {
          private string CS => ConfigurationManager.ConnectionStrings["MedicinskiSistemConn"].ConnectionString;

          protected void Page_Load(object sender, EventArgs e) { }

          protected void btnSacuvaj_Click(object sender, EventArgs e)
          {
               string unetiNaziv = txtNaziv.Text.Trim();

               // 1. Provera dužine naziva
               if (unetiNaziv.Length > 150)
               {
                    PrikaziGresku("Naziv hospitalizacije ne sme biti duži od 150 karaktera.");
                    return;
               }

               // 2. Provera jedinstvenosti naziva
               SPHospitalizacijaDBKlasa db = new SPHospitalizacijaDBKlasa(CS);
               DataTable dtSve = db.DajSveHospitalizacije();

               foreach (DataRow red in dtSve.Rows)
               {
                    if (red["Naziv"].ToString().Equals(unetiNaziv, StringComparison.OrdinalIgnoreCase))
                    {
                         PrikaziGresku("Hospitalizacija sa ovim nazivom već postoji! Molimo vas unesite drugačiji naziv.");
                         return;
                    }
               }

               // 3. Čuvanje kroz prezentacionu logiku
               var forma = new FormaHospitalizacijaUnosKlasa(CS);
               string poruka;

               bool ok = forma.SacuvajHospitalizaciju(
                   unetiNaziv,
                   txtLokacija.Text,
                   ddlTipUsluge.SelectedValue,
                   txtDatumPrijema.Text,
                   txtDatumOtpusta.Text,
                   txtBrojPacijenata.Text,
                   txtTipOdeljenjaId.Text,
                   chkHitno.Checked,
                   txtNapomena.Text,
                   out poruka);

               if (ok)
                    Response.Redirect("HospitalizacijaEdit.aspx");
               else
                    PrikaziGresku(poruka);
          }

          private void PrikaziGresku(string tekst)
          {
               lblPoruka.Text = tekst;
               lblPoruka.Visible = true;
          }
     }
}
