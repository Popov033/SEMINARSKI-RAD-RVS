<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="StampaHospitalizacija.aspx.cs"
    Inherits="KorisnickiInterfejs.StampaHospitalizacija" %>

<!DOCTYPE html>
<html lang="sr">
<head runat="server">
    <meta charset="utf-8"/>
    <meta name="viewport" content="width=device-width, initial-scale=1.0"/>
    <title>Štampa – Medicinski Sistem</title>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css"/>
    <style>
        * { box-sizing: border-box; }
        body {
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background: #f0f4f8;
            padding: 20px;
            color: #212529;
        }

        .naslov-stampa {
            display: flex;
            align-items: center;
            gap: 12px;
            margin-bottom: 20px;
        }

        .naslov-stampa h2 {
            margin: 0;
            color: #0d6efd;
            font-size: 1.4rem;
        }

        .filter-panel {
            background: #ffffff;
            padding: 20px 24px;
            border-radius: 10px;
            border: 1px solid #dee2e6;
            margin-bottom: 20px;
            box-shadow: 0 2px 8px rgba(0,0,0,0.05);
        }

        .filter-panel h4 {
            margin: 0 0 16px;
            font-size: 1rem;
            color: #495057;
            font-weight: 600;
        }

        .filter-row {
            display: flex;
            flex-wrap: wrap;
            gap: 16px;
            align-items: flex-end;
        }

        .filter-polje {
            display: flex;
            flex-direction: column;
            gap: 5px;
            min-width: 180px;
        }

        .filter-polje label {
            font-size: 0.85rem;
            font-weight: 600;
            color: #495057;
        }

        .filter-polje input, .filter-polje select {
            padding: 8px 12px;
            border: 1px solid #dee2e6;
            border-radius: 7px;
            font-size: 0.9rem;
            background: #fafafa;
        }

        .filter-polje input:focus, .filter-polje select:focus {
            border-color: #0d6efd;
            outline: none;
        }

        .btn-group { display: flex; gap: 10px; flex-wrap: wrap; margin-top: 4px; }

        .btn {
            padding: 9px 18px;
            border: none;
            border-radius: 7px;
            font-weight: 600;
            font-size: 0.88rem;
            cursor: pointer;
            display: inline-flex;
            align-items: center;
            gap: 7px;
            transition: all 0.18s;
            text-decoration: none;
        }

        .btn-filtriraj { background: #0d6efd; color: white; }
        .btn-filtriraj:hover { background: #0a58ca; }
        .btn-sve { background: #6c757d; color: white; }
        .btn-sve:hover { background: #5a6268; }
        .btn-stampaj { background: #198754; color: white; }
        .btn-stampaj:hover { background: #157347; }
        .btn-nazad {
            background: #f8f9fa; color: #495057;
            border: 1px solid #dee2e6;
        }
        .btn-nazad:hover { background: #e9ecef; }

        .poruka-greska {
            background: #fff5f5; color: #b91c1c;
            padding: 10px 14px; border-radius: 7px;
            border: 1px solid #fca5a5; font-size: 0.9rem;
            margin-bottom: 14px; display: block;
        }

        /* Tabela */
        .print-area { background: white; padding: 20px; border-radius: 10px; border: 1px solid #dee2e6; }

        .print-naslov {
            text-align: center;
            display: none;
            margin-bottom: 16px;
        }

        .grid-view { width: 100%; border-collapse: collapse; font-size: 0.88rem; }
        .grid-view th {
            background: #e8f0fe; color: #1e3a8a;
            padding: 10px 12px; text-align: left;
            border-bottom: 2px solid #c7d9f8; font-weight: 600;
        }
        .grid-view td {
            padding: 9px 12px;
            border-bottom: 1px solid #f1f5f9;
        }
        .grid-view tr:hover td { background: #f8faff; }

        /* Štampa - sakriva sve osim tabele */
        @media print {
            .no-print { display: none !important; }
            body { background: white; padding: 0; }
            .print-area { border: none; padding: 0; }
            .print-naslov { display: block !important; }
            .grid-view th { background: #ddd !important; -webkit-print-color-adjust: exact; }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">

        <div class="no-print">
            <div class="naslov-stampa">
                <i class="fas fa-print" style="font-size:1.6rem; color:#0d6efd;"></i>
                <h2>Štampa – Hospitalizacije</h2>
            </div>

            <asp:Label ID="lblPoruka" runat="server" CssClass="poruka-greska no-print" Visible="false"/>

            <div class="filter-panel">
                <h4><i class="fas fa-filter" style="color:#0d6efd; margin-right:6px;"></i>Parametri filtriranja</h4>
                <div class="filter-row">
                    <div class="filter-polje">
                        <label>Datum prijema Od:</label>
                        <asp:TextBox ID="txtDatumOd" runat="server" TextMode="Date"/>
                    </div>
                    <div class="filter-polje">
                        <label>Datum prijema Do:</label>
                        <asp:TextBox ID="txtDatumDo" runat="server" TextMode="Date"/>
                    </div>
                    <div class="filter-polje">
                        <label>Tip odeljenja:</label>
                        <asp:DropDownList ID="ddlTipOdeljenja" runat="server"/>
                    </div>
                    <div class="btn-group">
                        <asp:Button ID="btnFiltriraj" runat="server"
                            Text="🔍 Parametarska štampa"
                            CssClass="btn btn-filtriraj"
                            OnClick="btnFiltriraj_Click"/>
                        <asp:Button ID="btnPrikaziSve" runat="server"
                            Text="📋 Obična štampa (sve)"
                            CssClass="btn btn-sve"
                            OnClick="btnPrikaziSve_Click"/>
                        <button type="button" onclick="window.print();" class="btn btn-stampaj">
                            <i class="fas fa-print"></i> Štampaj
                        </button>
                        <a href="Pocetna.aspx" class="btn btn-nazad">
                            <i class="fas fa-arrow-left"></i> Nazad
                        </a>
                    </div>
                </div>
            </div>
        </div>

        <div class="print-area" id="printArea">
            <div class="print-naslov">
                <h2 style="font-size:1.2rem; margin:0 0 4px;">Evidencija realizacije medicinskih usluga</h2>
                <p style="color:#6c757d; font-size:0.85rem; margin:0;">Izveštaj generisan: <%: DateTime.Now.ToString("dd.MM.yyyy HH:mm") %></p>
            </div>

            <asp:GridView ID="gvHospitalizacije" runat="server"
                AutoGenerateColumns="true"
                CssClass="grid-view"
                EmptyDataText="Nema podataka za izabrane kriterijume.">
            </asp:GridView>
        </div>

    </form>
</body>
</html>
