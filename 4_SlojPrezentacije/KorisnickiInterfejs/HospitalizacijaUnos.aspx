<%@ Page Title="Nova hospitalizacija" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="HospitalizacijaUnos.aspx.cs"
    Inherits="KorisnickiInterfejs.HospitalizacijaUnosPage" %>

<asp:Content ID="cTitle" ContentPlaceHolderID="TitleContent" runat="server">
    <title>Nova hospitalizacija – Medicinski Sistem</title>
</asp:Content>

<asp:Content ID="cMain" ContentPlaceHolderID="MainContent" runat="server">
<div class="kartica" style="max-width:860px; margin:0 auto;">
    <h2><i class="fas fa-plus-circle"></i> Dodaj novu hospitalizaciju</h2>

    <asp:Label ID="lblPoruka" runat="server" CssClass="poruka-greska" Visible="false"/>

    <div class="row">
        <div class="col-md-6">
            <div class="forma-red">
                <label><i class="fas fa-tag" style="color:#0d6efd;"></i> Naziv hospitalizacije: *</label>
                <asp:TextBox ID="txtNaziv" runat="server" MaxLength="150" CssClass="form-control"
                    placeholder="npr. Hospitalizacija 2026-001"/>
            </div>

            <div class="forma-red">
                <label><i class="fas fa-map-marker-alt" style="color:#0d6efd;"></i> Lokacija (ustanova): *</label>
                <asp:TextBox ID="txtLokacija" runat="server" MaxLength="150" CssClass="form-control"
                    placeholder="npr. Beograd, KC Srbije"/>
            </div>

            <div class="forma-red">
                <label><i class="fas fa-stethoscope" style="color:#0d6efd;"></i> Tip medicinske usluge: *</label>
                <asp:DropDownList ID="ddlTipUsluge" runat="server" CssClass="form-select">
                    <asp:ListItem Value="Dijagnostika">Dijagnostika</asp:ListItem>
                    <asp:ListItem Value="Hirurgija">Hirurgija</asp:ListItem>
                    <asp:ListItem Value="Terapija">Terapija</asp:ListItem>
                    <asp:ListItem Value="Rehabilitacija">Rehabilitacija</asp:ListItem>
                    <asp:ListItem Value="Intenzivna nega">Intenzivna nega</asp:ListItem>
                    <asp:ListItem Value="Opstetricija">Opstetricija</asp:ListItem>
                    <asp:ListItem Value="Pedijatrija">Pedijatrija</asp:ListItem>
                    <asp:ListItem Value="Psihijatrija">Psihijatrija</asp:ListItem>
                    <asp:ListItem Value="Onkologija">Onkologija</asp:ListItem>
                    <asp:ListItem Value="Opsta">Opšta</asp:ListItem>
                </asp:DropDownList>
            </div>

            <div class="forma-red">
                <label><i class="fas fa-layer-group" style="color:#0d6efd;"></i> ID Tipa odeljenja: *</label>
                <asp:TextBox ID="txtTipOdeljenjaId" runat="server" TextMode="Number" CssClass="form-control"
                    placeholder="1=Interna, 2=Hirurgija, 3=Pedijatrija..."/>
            </div>
        </div>

        <div class="col-md-6">
            <div class="forma-red">
                <label><i class="fas fa-calendar-plus" style="color:#0d6efd;"></i> Datum prijema: *</label>
                <asp:TextBox ID="txtDatumPrijema" runat="server" TextMode="Date" CssClass="form-control"/>
            </div>

            <div class="forma-red">
                <label><i class="fas fa-calendar-check" style="color:#0d6efd;"></i> Datum otpusta: *</label>
                <asp:TextBox ID="txtDatumOtpusta" runat="server" TextMode="Date" CssClass="form-control"/>
            </div>

            <div class="forma-red">
                <label><i class="fas fa-users" style="color:#0d6efd;"></i> Broj pacijenata: *</label>
                <asp:TextBox ID="txtBrojPacijenata" runat="server" TextMode="Number" CssClass="form-control"
                    placeholder="npr. 12"/>
            </div>

            <div class="forma-red" style="margin-top:10px;">
                <div class="forma-checkbox">
                    <asp:CheckBox ID="chkHitno" runat="server"/>
                    <label style="color:#dc3545; font-weight:600;">
                        <i class="fas fa-exclamation-triangle" style="color:#dc3545;"></i>
                        Da, ovo je hitna hospitalizacija
                    </label>
                </div>
            </div>
        </div>
    </div>

    <div class="forma-red">
        <label><i class="fas fa-sticky-note" style="color:#0d6efd;"></i> Napomena:</label>
        <asp:TextBox ID="txtNapomena" runat="server" TextMode="MultiLine" Rows="3"
            CssClass="form-control" placeholder="Opcioni detalji o hospitalizaciji..."/>
    </div>

    <div class="btn-akcije">
        <asp:Button ID="btnSacuvaj" runat="server" Text="Sačuvaj" CssClass="btn btn-uspeh"
            OnClick="btnSacuvaj_Click"/>
        <a href="HospitalizacijaEdit.aspx" class="btn btn-neutral">
            <i class="fas fa-times"></i> Odustani
        </a>
    </div>
</div>
</asp:Content>
