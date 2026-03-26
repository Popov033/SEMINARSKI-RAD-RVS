<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="KorisnickiInterfejs.LoginPage" %>
<!DOCTYPE html>
<html lang="sr">
<head>
    <meta charset="utf-8"/>
    <meta name="viewport" content="width=device-width, initial-scale=1.0"/>
    <title>Prijava – Medicinski Sistem</title>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" />
    <style>
        * { box-sizing: border-box; margin: 0; padding: 0; }

        body {
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background: linear-gradient(135deg, #e8f0fe 0%, #f0f4f8 50%, #e3f2fd 100%);
            display: flex;
            justify-content: center;
            align-items: center;
            min-height: 100vh;
            color: #212529;
        }

        .login-wrap {
            width: 100%;
            max-width: 440px;
            padding: 20px;
        }

        /* Logo area */
        .login-logo {
            text-align: center;
            margin-bottom: 20px;
        }

        .login-logo .logo-circle {
            background: #0d6efd;
            color: white;
            width: 72px;
            height: 72px;
            border-radius: 50%;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            font-size: 2rem;
            box-shadow: 0 6px 20px rgba(13,110,253,0.3);
            margin-bottom: 14px;
        }

        .login-logo h1 {
            font-size: 1.5rem;
            font-weight: 700;
            color: #0d6efd;
            margin-bottom: 4px;
        }

        .login-logo p {
            font-size: 0.85rem;
            color: #6c757d;
        }

        /* Kartica */
        .kartica {
            background: #ffffff;
            padding: 36px 38px;
            border-radius: 14px;
            box-shadow: 0 10px 40px rgba(0,0,0,0.10);
            border: 1px solid #e9ecef;
        }

        .kartica h2 {
            text-align: center;
            font-size: 1.1rem;
            font-weight: 600;
            margin-bottom: 26px;
            color: #495057;
        }

        /* Forme */
        .forma-red {
            margin-bottom: 18px;
            display: flex;
            flex-direction: column;
        }

        .forma-red label {
            margin-bottom: 7px;
            font-size: 0.875rem;
            font-weight: 600;
            color: #495057;
            display: flex;
            align-items: center;
            gap: 7px;
        }

        .forma-red label i { color: #0d6efd; font-size: 0.85rem; }

        .forma-red input {
            padding: 11px 15px;
            border: 1px solid #dee2e6;
            border-radius: 8px;
            font-size: 0.95rem;
            color: #212529;
            transition: border-color 0.2s, box-shadow 0.2s;
            width: 100%;
            background: #fafafa;
        }

        .forma-red input:focus {
            border-color: #0d6efd;
            box-shadow: 0 0 0 3px rgba(13,110,253,0.12);
            outline: none;
            background: #fff;
        }

        .btn-prijava {
            width: 100%;
            padding: 12px;
            font-size: 1rem;
            font-weight: 600;
            border-radius: 8px;
            border: none;
            cursor: pointer;
            background: #0d6efd;
            color: white;
            transition: background 0.2s, transform 0.1s;
            display: flex;
            align-items: center;
            justify-content: center;
            gap: 8px;
            margin-top: 8px;
        }

        .btn-prijava:hover { background: #0a58ca; }
        .btn-prijava:active { transform: scale(0.98); }

        .poruka-greska {
            display: block;
            background: #fff5f5;
            color: #b91c1c;
            padding: 11px 14px;
            border-radius: 7px;
            margin-bottom: 18px;
            font-size: 0.88rem;
            text-align: center;
            border: 1px solid #fca5a5;
        }

        .demo-hint {
            text-align: center;
            font-size: 0.78rem;
            color: #adb5bd;
            margin-top: 20px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="login-wrap">
            <div class="login-logo">
                <div class="logo-circle"><i class="fas fa-hospital-symbol"></i></div>
                <h1>Medicinski Sistem</h1>
                <p>Evidencija medicinskih usluga za vreme hospitalizacije</p>
            </div>

            <div class="kartica">
                <h2><i class="fas fa-lock" style="color:#0d6efd; margin-right:6px;"></i>Prijava u sistem</h2>

                <asp:Label ID="lblGreska" runat="server" CssClass="poruka-greska" Visible="false"/>

                <div class="forma-red">
                    <label><i class="fas fa-envelope"></i> Email adresa</label>
                    <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" MaxLength="100"
                                 placeholder="korisnik@bolnica.rs"/>
                </div>

                <div class="forma-red">
                    <label><i class="fas fa-key"></i> Lozinka</label>
                    <asp:TextBox ID="txtLozinka" runat="server" TextMode="Password" MaxLength="50"
                                 placeholder="••••••••"/>
                </div>

                <asp:Button ID="btnPrijava" runat="server" Text="Prijavi se"
                            CssClass="btn-prijava" OnClick="btnPrijava_Click"/>

                <p class="demo-hint">Demo: admin@bolnica.com / admin123</p>
            </div>
        </div>
    </form>
</body>
</html>
