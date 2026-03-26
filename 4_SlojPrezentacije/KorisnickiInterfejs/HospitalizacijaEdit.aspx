<%@ Page Title="Upravljanje hospitalizacijama" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="HospitalizacijaEdit.aspx.cs"
    Inherits="KorisnickiInterfejs.HospitalizacijaEditPage" %>

<asp:Content ID="cTitle" ContentPlaceHolderID="TitleContent" runat="server">
    Upravljanje hospitalizacijama
</asp:Content>

<asp:Content ID="cMain" ContentPlaceHolderID="MainContent" runat="server">

    <%-- ===== PANEL: TABELA ===== --%>
    <asp:Panel ID="pnlTabela" runat="server" CssClass="kartica">
        <h2><i class="fas fa-list-alt"></i> Spisak hospitalizacija</h2>

        <asp:Label ID="lblTabelaPoruka" runat="server" Visible="false"/>

        <div style="margin-bottom:14px;">
            <a href="HospitalizacijaUnos.aspx" class="btn btn-uspeh" style="text-decoration:none;">
                <i class="fas fa-plus-circle"></i> Nova hospitalizacija
            </a>
        </div>

        <div style="overflow-x:auto;">
            <asp:GridView ID="gvHospitalizacije" runat="server"
                AutoGenerateColumns="false"
                CssClass="table"
                OnRowCommand="gvHospitalizacije_RowCommand"
                DataKeyNames="HospitalizacijaID">
                <Columns>
                    <asp:BoundField DataField="Naziv"           HeaderText="Naziv"/>
                    <asp:BoundField DataField="Lokacija"        HeaderText="Lokacija"/>
                    <asp:BoundField DataField="TipUsluge"       HeaderText="Tip usluge"/>
                    <asp:BoundField DataField="DatumPrijema"    HeaderText="Datum prijema"
                        DataFormatString="{0:dd.MM.yyyy}"/>
                    <asp:BoundField DataField="DatumOtpusta"    HeaderText="Datum otpusta"
                        DataFormatString="{0:dd.MM.yyyy}"/>
                    <asp:BoundField DataField="BrojPacijenata"  HeaderText="Pacijenata"/>
                    <asp:BoundField DataField="TipOdeljenjaJaz" HeaderText="Tip odeljenja"/>
                    <asp:BoundField DataField="TrajanjeDana"    HeaderText="Dana"/>

                    <asp:TemplateField HeaderText="Hitno">
                        <ItemTemplate>
                            <%# (bool)Eval("Hitno")
                                ? "<span class='badge-hitno'>🚨 Da</span>"
                                : "<span class='badge-redovno'>✅ Ne</span>" %>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Akcije">
                        <ItemTemplate>
                            <asp:LinkButton runat="server" CommandName="Izmeni"
                                CommandArgument='<%# Eval("HospitalizacijaID") %>'
                                CssClass="btn btn-primarni"
                                style="font-size:0.8rem; padding:5px 12px; text-decoration:none;">
                                <i class="fas fa-edit"></i> Izmeni
                            </asp:LinkButton>
                            <asp:LinkButton runat="server" CommandName="Obrisi"
                                CommandArgument='<%# Eval("HospitalizacijaID") %>'
                                CssClass="btn btn-opasnost"
                                style="font-size:0.8rem; padding:5px 12px; text-decoration:none;"
                                OnClientClick="return confirm('Da li ste sigurni da želite obrisati ovu hospitalizaciju?');">
                                <i class="fas fa-trash-alt"></i> Obriši
                            </asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>
                    <div style="padding:20px; text-align:center; color:#6c757d;">
                        <i class="fas fa-inbox" style="font-size:2rem; margin-bottom:8px; display:block;"></i>
                        Trenutno nema unetih hospitalizacija u bazi.
                    </div>
                </EmptyDataTemplate>
            </asp:GridView>
        </div>
    </asp:Panel>


    <%-- ===== PANEL: FORMA ZA IZMENU ===== --%>
    <asp:Panel ID="pnlForma" runat="server" CssClass="kartica" Visible="false"
        style="max-width:860px; margin:0 auto;">
        <h2><i class="fas fa-edit"></i> Izmena hospitalizacije</h2>

        <asp:Label ID="lblPoruka" runat="server" CssClass="poruka-greska" Visible="false"/>
        <asp:HiddenField ID="hfHospitalizacijaID" runat="server"/>

        <div class="row">
            <div class="col-md-6">
                <div class="forma-red">
                    <label>Naziv hospitalizacije: *</label>
                    <asp:TextBox ID="txtNaziv" runat="server" MaxLength="150" CssClass="form-control"/>
                </div>
                <div class="forma-red">
                    <label>Lokacija (ustanova): *</label>
                    <asp:TextBox ID="txtLokacija" runat="server" MaxLength="150" CssClass="form-control"/>
                </div>
                <div class="forma-red">
                    <label>Tip medicinske usluge: *</label>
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
                    <label>ID Tipa odeljenja: *</label>
                    <asp:TextBox ID="txtTipOdeljenjaId" runat="server" TextMode="Number" CssClass="form-control"
                        placeholder="1=Interna, 2=Hirurgija, 3=Pedijatrija, 4=Neurologija, 5=Kardiologija"/>
                </div>
            </div>
            <div class="col-md-6">
                <div class="forma-red">
                    <label>Datum prijema: *</label>
                    <asp:TextBox ID="txtDatumPrijema" runat="server" TextMode="Date" CssClass="form-control"/>
                </div>
                <div class="forma-red">
                    <label>Datum otpusta: *</label>
                    <asp:TextBox ID="txtDatumOtpusta" runat="server" TextMode="Date" CssClass="form-control"/>
                </div>
                <div class="forma-red">
                    <label>Broj pacijenata: *</label>
                    <asp:TextBox ID="txtBrojPacijenata" runat="server" TextMode="Number" CssClass="form-control"/>
                </div>
                <div class="forma-red" style="margin-top:14px;">
                    <div class="forma-checkbox">
                        <asp:CheckBox ID="chkHitno" runat="server"/>
                        <label style="color:#dc3545; font-weight:600;">
                            <i class="fas fa-exclamation-triangle" style="color:#dc3545;"></i>
                            Hitna hospitalizacija
                        </label>
                    </div>
                </div>
            </div>
        </div>

        <div class="forma-red">
            <label>Napomena:</label>
            <asp:TextBox ID="txtNapomena" runat="server" TextMode="MultiLine"
                CssClass="form-control" Rows="3"/>
        </div>

        <div class="btn-akcije">
            <asp:Button ID="btnSacuvaj" runat="server" Text="Sačuvaj izmene"
                CssClass="btn btn-uspeh" OnClick="btnSacuvaj_Click"/>
            <asp:Button ID="btnOdustani" runat="server" Text="Odustani"
                CssClass="btn btn-neutral" OnClick="btnOdustani_Click" CausesValidation="false"/>
        </div>
    </asp:Panel>

</asp:Content>
