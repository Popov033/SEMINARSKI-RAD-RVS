<%@ Page Title="Početna" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="Pocetna.aspx.cs"
    Inherits="KorisnickiInterfejs.PocetnaPage" %>

<asp:Content ID="cTitle" ContentPlaceHolderID="TitleContent" runat="server">
    <title>Početna – Medicinski Sistem</title>
    <style>
        .dobrodosli-header {
            display: flex;
            align-items: center;
            gap: 15px;
            margin-bottom: 6px;
        }
        .dobrodosli-header .av {
            background: #e8f0fe;
            color: #0d6efd;
            width: 50px; height: 50px;
            border-radius: 50%;
            display: flex; align-items: center; justify-content: center;
            font-size: 1.4rem;
            flex-shrink: 0;
        }

        .stat-grid {
            display: flex;
            gap: 18px;
            flex-wrap: wrap;
            margin-top: 8px;
        }

        .stat-box {
            background: #f8faff;
            border: 1px solid #c7d9f8;
            padding: 22px 28px;
            border-radius: 12px;
            text-align: center;
            min-width: 200px;
            flex: 1;
            transition: transform 0.2s, box-shadow 0.2s;
        }
        .stat-box:hover {
            transform: translateY(-4px);
            box-shadow: 0 8px 20px rgba(13,110,253,0.10);
        }
        .stat-box .broj {
            font-size: 2.8rem;
            font-weight: 700;
            color: #0d6efd;
            line-height: 1;
        }
        .stat-box .opis {
            font-size: 0.8rem;
            color: #6c757d;
            margin-top: 8px;
            text-transform: uppercase;
            letter-spacing: 0.5px;
            font-weight: 600;
        }
        .stat-box .ikona {
            font-size: 1.8rem;
            margin-bottom: 10px;
            opacity: 0.7;
        }

        .brzi-pristup {
            display: flex;
            gap: 14px;
            flex-wrap: wrap;
        }

        .btn-prec {
            padding: 14px 22px;
            border-radius: 10px;
            font-weight: 600;
            font-size: 0.95rem;
            text-decoration: none;
            display: inline-flex;
            align-items: center;
            gap: 9px;
            transition: all 0.18s;
            color: white;
        }
        .btn-prec:hover { transform: translateY(-2px); color: white; text-decoration: none; }

        .btn-plavi   { background: #0d6efd; }
        .btn-plavi:hover   { background: #0a58ca; }
        .btn-zeleni  { background: #198754; }
        .btn-zeleni:hover  { background: #157347; }
        .btn-sivi    { background: #6c757d; }
        .btn-sivi:hover    { background: #5a6268; }
    </style>
</asp:Content>

<asp:Content ID="cMain" ContentPlaceHolderID="MainContent" runat="server">

    <div class="kartica">
        <div class="dobrodosli-header">
            <div class="av"><i class="fas fa-user-md"></i></div>
            <div>
                <h2 style="border:none; padding:0; margin:0; font-size:1.35rem;">
                    Dobrodošli, <asp:Literal ID="litKorisnik" runat="server"/>!
                </h2>
                <p style="color:#6c757d; margin:4px 0 0; font-size:0.9rem;">
                    Sistem za evidenciju realizacije medicinskih usluga za vreme hospitalizacije
                </p>
            </div>
        </div>

        <div class="stat-grid">
            <div class="stat-box">
                <div class="ikona">🏥</div>
                <div class="broj"><asp:Literal ID="litBrojHospitalizacija" runat="server">0</asp:Literal></div>
                <div class="opis">Ukupno Hospitalizacija</div>
            </div>
            <div class="stat-box">
                <div class="ikona">🩺</div>
                <div class="broj"><asp:Literal ID="litBrojUsluga" runat="server">0</asp:Literal></div>
                <div class="opis">Realizovane Usluge</div>
            </div>
            <div class="stat-box">
                <div class="ikona">🚨</div>
                <div class="broj" style="color:#dc3545;"><asp:Literal ID="litBrojHitnih" runat="server">0</asp:Literal></div>
                <div class="opis">Hitnih Hospitalizacija</div>
            </div>
        </div>
    </div>

    <div class="kartica">
        <h2><i class="fas fa-bolt"></i> Brzi pristup</h2>
        <div class="brzi-pristup">
            <a href="HospitalizacijaUnos.aspx" class="btn-prec btn-zeleni">
                <i class="fas fa-plus-circle"></i> Nova hospitalizacija
            </a>
            <a href="HospitalizacijaEdit.aspx" class="btn-prec btn-plavi">
                <i class="fas fa-edit"></i> Pregled i izmena
            </a>
            <a href="StampaHospitalizacija.aspx" class="btn-prec btn-sivi">
                <i class="fas fa-print"></i> Štampa izveštaja
            </a>
        </div>
    </div>

</asp:Content>
