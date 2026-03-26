using System;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Web.UI;
using System.Web.UI.WebControls;
using KlasePodataka.Entiteti;
using KlasePodataka.SPKlase;
using PrezentacionaLogika;

namespace KorisnickiInterfejs
{
     public partial class HospitalizacijaEditPage : Page
     {
          private string CS => ConfigurationManager.ConnectionStrings["MedicinskiSistemConn"].ConnectionString;

          protected void Page_Load(object sender, EventArgs e)
          {
               if (!IsPostBack)
                    UcitajTabelu();
          }

          // ===== DEO 1: TABELA =====

          private void UcitajTabelu()
          {
               SPHospitalizacijaDBKlasa db = new SPHospitalizacijaDBKlasa(CS);
               DataTable dt = db.DajSveHospitalizacije();
               gvHospitalizacije.DataSource = dt;
               gvHospitalizacije.DataBind();
          }

          protected void gvHospitalizacije_RowCommand(object sender, GridViewCommandEventArgs e)
          {
               int hospitalizacijaID = Convert.ToInt32(e.CommandArgument);

               if (e.CommandName == "Izmeni")
               {
                    PopuniFormuZaIzmenu(hospitalizacijaID);
                    pnlTabela.Visible = false;
                    pnlForma.Visible = true;
                    lblPoruka.Visible = false;
               }
               else if (e.CommandName == "Obrisi")
               {
                    var formaLogika = new FormaHospitalizacijaEditKlasa(CS);
                    string poruka;
                    bool obrisano = formaLogika.ObrisiHospitalizaciju(hospitalizacijaID, out poruka);

                    if (obrisano)
                    {
                         PrikaziPorukaTabela("✅ Hospitalizacija je uspješno obrisana.", Color.Green);
                         UcitajTabelu();
                    }
                    else
                    {
                         PrikaziPorukaTabela("❌ " + poruka, Color.Red);
                    }
               }
          }

          // ===== DEO 2: FORMA ZA IZMENU =====

          private void PopuniFormuZaIzmenu(int id)
          {
               var formaLogika = new FormaHospitalizacijaEditKlasa(CS);
               HospitalizacijaKlasa h = formaLogika.UcitajHospitalizaciju(id);

               if (h != null)
               {
                    hfHospitalizacijaID.Value = h.HospitalizacijaID.ToString();
                    txtNaziv.Text = h.Naziv;
                    txtLokacija.Text = h.Lokacija;
                    txtDatumPrijema.Text = h.DatumPrijema.ToString("yyyy-MM-dd");
                    txtDatumOtpusta.Text = h.DatumOtpusta.ToString("yyyy-MM-dd");
                    txtBrojPacijenata.Text = h.BrojPacijenata.ToString();
                    txtTipOdeljenjaId.Text = h.TipOdeljenjaID.ToString();
                    chkHitno.Checked = h.Hitno;
                    txtNapomena.Text = h.Napomena;

                    var item = ddlTipUsluge.Items.FindByValue(h.TipUsluge);
                    if (item != null) ddlTipUsluge.SelectedValue = h.TipUsluge;
               }
          }

          protected void btnSacuvaj_Click(object sender, EventArgs e)
          {
               int id = Convert.ToInt32(hfHospitalizacijaID.Value);

               var formaLogika = new FormaHospitalizacijaEditKlasa(CS);
               string poruka;

               bool ok = formaLogika.IzmeniHospitalizaciju(
                   id,
                   txtNaziv.Text, txtLokacija.Text,
                   ddlTipUsluge.SelectedValue,
                   txtDatumPrijema.Text, txtDatumOtpusta.Text,
                   txtBrojPacijenata.Text, txtTipOdeljenjaId.Text,
                   chkHitno.Checked, txtNapomena.Text,
                   out poruka);

               if (ok)
               {
                    pnlTabela.Visible = true;
                    pnlForma.Visible = false;
                    PrikaziPorukaTabela("✅ Hospitalizacija je uspješno izmenjena.", Color.Green);
                    UcitajTabelu();
               }
               else
               {
                    lblPoruka.Text = poruka;
                    lblPoruka.Visible = true;
               }
          }

          protected void btnOdustani_Click(object sender, EventArgs e)
          {
               pnlForma.Visible = false;
               pnlTabela.Visible = true;
               lblTabelaPoruka.Visible = false;
          }

          private void PrikaziPorukaTabela(string tekst, Color boja)
          {
               lblTabelaPoruka.Text = tekst;
               lblTabelaPoruka.ForeColor = boja;
               lblTabelaPoruka.CssClass = boja == Color.Green ? "poruka-uspeh" : "poruka-greska";
               lblTabelaPoruka.Visible = true;
          }
     }
}
