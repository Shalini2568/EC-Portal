<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ecportal.Login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login - Esteemed Citizen's Portal</title>
    <link href="https://fonts.googleapis.com/css2?family=Outfit:wght@300;400;600;700&display=swap" rel="stylesheet" />
    <style>
        :root {
            --primary-green: #2e7d32;
            --light-green: #8bc34a;
            --gold-accent: #d4af37;
            --white: #ffffff;
            --text-dark: #1b3022;
            --glass-white: rgba(255, 255, 255, 0.7);
            --glass-border: rgba(255, 255, 255, 0.5);
            --shadow: 0 40px 100px -20px rgba(46, 125, 50, 0.15);
        }

        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
            font-family: 'Outfit', sans-serif;
        }

        body, html {
            height: 100%;
            overflow: hidden;
            background: #f1f8e9;
        }

        .login-wrapper {
            height: 100vh;
            display: flex;
            align-items: center;
            justify-content: center;
            position: relative;
            background-image: url('https://images.unsplash.com/photo-1502082553048-f009c37129b9?auto=format&fit=crop&w=1600&q=80');
            background-size: cover;
            background-position: center;
        }

        .hero-overlay {
            position: absolute;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background: linear-gradient(135deg, rgba(255, 255, 255, 0.2) 0%, rgba(200, 230, 201, 0.3) 100%);
            z-index: 2;
        }

        .login-card {
            width: 100%;
            max-width: 480px;
            padding: 35px 45px; /* Even tighter padding */
            background: var(--glass-white);
            backdrop-filter: blur(25px);
            -webkit-backdrop-filter: blur(25px);
            border: 1px solid var(--glass-border);
            border-radius: 32px;
            box-shadow: var(--shadow);
            z-index: 10;
            animation: fadeIn 1.2s cubic-bezier(0.23, 1, 0.32, 1);
            text-align: center;
        }

        @keyframes fadeIn {
            from { opacity: 0; transform: translateY(40px) scale(0.98); }
            to { opacity: 1; transform: translateY(0) scale(1); }
        }

        @media (max-width: 480px) {
            .login-card {
                padding: 30px 20px;
            }
            .portal-logo {
                width: 180px;
                margin-bottom: -40px;
            }
            .login-card h1 {
                font-size: 1.8rem;
            }
        }

        .logo-section {
            margin-top: 30px;
            margin-bottom: 25px;
            display: flex;
            flex-direction: column;
            align-items: center;
        }

        .logo-container {
            display: flex;
            flex-direction: column;
            align-items: center;
            justify-content: center;
            gap: 0; 
            margin-bottom: 0px;
        }

        .portal-logo {
            width: 240px; /* Increased size to look 'big' as requested */
            height: auto;
            filter: drop-shadow(0 10px 20px rgba(46, 125, 50, 0.1));
            margin-bottom: -55px; /* Aggressive negative margin to sit RIGHT above/on the heading */
            transform: translateX(-15px); /* Compensate for the extra space on the right of the image text */
            position: relative;
            z-index: 2;
        }

        .login-card h1 {
            color: var(--text-dark);
            font-size: 2.2rem;
            font-weight: 700;
            margin: 0;
            letter-spacing: -0.5px;
            text-transform: uppercase;
            position: relative;
            z-index: 1;
        }

        .brand-accent {
            color: var(--primary-green);
        }

        .login-card p {
            color: #4a6352;
            font-size: 1rem;
            font-weight: 500;
            letter-spacing: 0.5px;
        }

        .form-group {
            margin-bottom: 25px;
            text-align: left;
        }

        .form-label {
            display: block;
            color: #2e4a36;
            font-size: 0.75rem;
            font-weight: 700;
            margin-bottom: 12px;
            text-transform: uppercase;
            letter-spacing: 1.5px;
        }

        .form-control {
            width: 100%;
            padding: 18px 22px;
            background: rgba(255, 255, 255, 0.5);
            border: 1.5px solid rgba(46, 125, 50, 0.1);
            border-radius: 16px;
            color: var(--text-dark);
            font-size: 1rem;
            outline: none;
            transition: all 0.4s cubic-bezier(0.4, 0, 0.2, 1);
        }

        .form-control:focus {
            background: var(--white);
            border-color: var(--primary-green);
            box-shadow: 0 0 0 4px rgba(46, 125, 50, 0.1);
        }

        .btn-login {
            width: 100%;
            padding: 20px;
            background: var(--primary-green);
            color: var(--white);
            border: none;
            border-radius: 16px;
            font-size: 1.1rem;
            font-weight: 700;
            cursor: pointer;
            transition: all 0.4s cubic-bezier(0.4, 0, 0.2, 1);
            margin-top: 20px;
            text-transform: uppercase;
            letter-spacing: 2.5px;
            box-shadow: 0 15px 30px -10px rgba(46, 125, 50, 0.3);
        }

        .btn-login:hover {
            background: #235c26;
            transform: translateY(-4px) scale(1.02);
            box-shadow: 0 20px 40px -10px rgba(46, 125, 50, 0.4);
        }

        .btn-login:active {
            transform: translateY(-2px);
        }

        .error-msg {
            background: rgba(211, 47, 47, 0.08);
            color: #c62828;
            padding: 14px;
            border-radius: 12px;
            font-size: 0.9rem;
            margin-bottom: 25px;
            display: block;
            border: 1px solid rgba(211, 47, 47, 0.2);
            font-weight: 500;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="login-wrapper">
            <div class="hero-overlay"></div>

            <div class="login-card">
                <div class="logo-section">
                    <div class="logo-container">
                        <img src="Images/logo2.png" alt="Esteemed Citizen's Logo" class="portal-logo" />
                        <h1>EC <span class="brand-accent">Portal</span></h1>
                    </div>
                    <p>Building a Better Society Together</p>
                </div>

                <div class="form-group">
                    <label class="form-label">Username</label>
                    <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" placeholder="Enter Your Username"></asp:TextBox>
                </div>

                <div class="form-group">
                    <label class="form-label">Password</label>
                    <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Enter Your Password "></asp:TextBox>
                </div>

                <asp:Label ID="lblError" runat="server" CssClass="error-msg" Visible="false"></asp:Label>

                <asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="btn-login" OnClick="btnLogin_Click" />

                <%-- Footer links removed as per request --%>
            </div>
        </div>
    </form>
</body>
</html>
