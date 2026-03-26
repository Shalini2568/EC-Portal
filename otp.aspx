<%@ Page Title="Verify OTP - EC Portal" Language="C#" MasterPageFile="~/emaster.Master" AutoEventWireup="true" CodeBehind="otp.aspx.cs" Inherits="ecportal.otp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="https://fonts.googleapis.com/css2?family=Outfit:wght@300;400;600;800&display=swap" rel="stylesheet">
    <style>
        .otp-body {
            min-height: calc(100vh - 100px);
            display: flex;
            flex-direction: column;
            align-items: center;
            justify-content: center;
            padding: 60px 20px 40px 20px;
            font-family: 'Outfit', sans-serif;
            background: linear-gradient(135deg, #f8fbf8 0%, #f1f8f1 100%);
            position: relative;
            overflow: hidden;
            box-sizing: border-box;
        }

        /* Animated Background Elements */
        .bg-shape {
            position: absolute;
            background: linear-gradient(45deg, rgba(46, 125, 50, 0.05), rgba(212, 175, 55, 0.05));
            border-radius: 50%;
            z-index: 0;
            animation: float 20s infinite alternate ease-in-out;
        }

        .shape-1 { width: 600px; height: 600px; top: -200px; right: -200px; }
        .shape-2 { width: 400px; height: 400px; bottom: -100px; left: -100px; animation-delay: -5s; }
        .shape-3 { width: 300px; height: 300px; top: 20%; left: 10%; animation-delay: -10s; }

        @keyframes float {
            0% { transform: translate(0, 0) rotate(0deg); }
            100% { transform: translate(30px, 50px) rotate(10deg); }
        }

        .otp-logo-container {
            margin-bottom: 40px;
            z-index: 10;
            animation: fadeInDown 1s ease-out;
        }

        .otp-logo-container img {
            max-height: 160px;
            width: auto;
            margin-bottom: -70px;
            display: block;
            margin-left: auto;
            margin-right: auto;
        }

        @keyframes fadeInDown {
            from { opacity: 0; transform: translateY(-30px); }
            to { opacity: 1; transform: translateY(0); }
        }

        .otp-glass-card {
            background: #ffffff;
            border: 1px solid rgba(0, 0, 0, 0.05);
            border-radius: 40px;
            padding: 60px 50px;
            max-width: 580px;
            width: 100%;
            text-align: center;
            box-shadow: 0 40px 80px -20px rgba(0, 0, 0, 0.05);
            animation: fadeInScale 0.8s cubic-bezier(0.16, 1, 0.3, 1);
            position: relative;
            z-index: 5;
        }

        @keyframes fadeInScale {
            0% { opacity: 0; transform: scale(0.9) translateY(40px); }
            100% { opacity: 1; transform: scale(1) translateY(0); }
        }

        .otp-icon-wrap {
            width: 100px;
            height: 100px;
            background: linear-gradient(135deg, rgba(46, 125, 50, 0.1), rgba(46, 125, 50, 0.05));
            border-radius: 50%;
            display: flex;
            align-items: center;
            justify-content: center;
            margin: 0 auto 35px;
            position: relative;
            border: 1px solid rgba(46, 125, 50, 0.1);
        }

        .otp-icon-wrap svg {
            width: 48px;
            height: 48px;
            color: #2e7d32;
        }

        .otp-icon-wrap::after {
            content: '';
            position: absolute;
            top: -12px; left: -12px; right: -12px; bottom: -12px;
            border: 2px dashed rgba(46, 125, 50, 0.15);
            border-radius: 50%;
            animation: rotateOuter 15s linear infinite;
        }

        @keyframes rotateOuter {
            from { transform: rotate(0deg); }
            to { transform: rotate(360deg); }
        }

        .otp-glass-card h1 {
            font-size: 32px;
            font-weight: 700;
            color: #1b5e20;
            margin-bottom: 12px;
            letter-spacing: -1px;
        }

        .otp-glass-card p {
            color: #617d61;
            font-size: 17px;
            line-height: 1.6;
            margin-bottom: 45px;
        }

        .form-group-otp {
            text-align: left;
            margin-bottom: 30px;
        }

        .label-otp {
            display: block;
            font-size: 13px;
            font-weight: 700;
            color: #2e7d32;
            margin-bottom: 12px;
            text-transform: uppercase;
            letter-spacing: 1.5px;
            opacity: 0.8;
        }

        .input-phone {
            width: 100%;
            padding: 16px 20px;
            background: #f8f9fa;
            border: 1px solid #e9ecef;
            border-radius: 12px;
            font-size: 18px;
            font-weight: 600;
            color: #495057;
            cursor: not-allowed;
            pointer-events: none;
            letter-spacing: 1px;
        }

        .input-otp-main {
            width: 100%;
            padding: 22px 20px;
            background: #ffffff;
            border: 2px solid #e8f5e9;
            border-radius: 22px;
            font-size: 32px;
            font-weight: 800;
            text-align: center;
            color: #1b5e20;
            letter-spacing: 12px;
            transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1);
            box-shadow: 0 4px 15px rgba(0,0,0,0.02);
        }

        .input-otp-main:focus {
            outline: none;
            border-color: #2e7d32;
            background: #fff;
            box-shadow: 0 12px 30px rgba(46, 125, 50, 0.12);
            transform: translateY(-2px);
        }

        .btn-verify-otp {
            width: 100%;
            padding: 22px;
            background: #1b5e20;
            color: #fff;
            border: none;
            border-radius: 22px;
            font-size: 19px;
            font-weight: 700;
            cursor: pointer;
            transition: all 0.4s cubic-bezier(0.4, 0, 0.2, 1);
            margin-top: 25px;
            box-shadow: 0 20px 40px -10px rgba(46, 125, 50, 0.4);
            display: flex;
            align-items: center;
            justify-content: center;
            gap: 15px;
        }

        .btn-verify-otp:hover {
            transform: translateY(-6px);
            box-shadow: 0 25px 50px -10px rgba(46, 125, 50, 0.5);
            filter: brightness(1.1);
        }

        .btn-verify-otp:active {
            transform: translateY(-2px);
        }

        .btn-send-otp {
            padding: 14px 28px;
            background: #fff;
            color: #1b5e20;
            border: 1.5px solid #1b5e20;
            border-radius: 12px;
            font-size: 15px;
            font-weight: 700;
            cursor: pointer;
            transition: all 0.3s ease;
            text-decoration: none;
            display: inline-flex;
            align-items: center;
            gap: 10px;
        }

        .btn-send-otp:hover:not(.sent-success) {
            background: #1b5e20;
            color: #fff;
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(27, 94, 32, 0.2);
        }

        .sent-success {
            background: #f8fbf8 !important;
            color: #2e7d32 !important;
            border-color: #2e7d32 !important;
            cursor: default !important;
            pointer-events: none;
            opacity: 0.8;
        }

        .sent-success svg {
            color: #2e7d32;
        }

        .toast {
            position: fixed;
            top: 20px;
            right: 20px;
            background: #2e7d32;
            color: white;
            padding: 15px 30px;
            border-radius: 8px;
            font-weight: 600;
            box-shadow: 0 10px 30px rgba(0,0,0,0.1);
            z-index: 10000;
            display: none;
            animation: slideIn 0.3s forwards;
        }

        @keyframes slideIn {
            from { transform: translateX(100%); opacity: 0; }
            to { transform: translateX(0); opacity: 1; }
        }

        .welcome-msg {
            font-size: 24px;
            font-weight: 700;
            color: #1b5e20;
            margin-bottom: 5px;
        }

        .polite-subtext {
            color: #4e6e4e;
            font-size: 16px;
            line-height: 1.5;
            margin-bottom: 35px;
            font-weight: 500;
        }

        .guest-name {
            color: #2e7d32;
            font-weight: 700;
            display: block;
            margin-bottom: 20px;
            font-size: 36px;
            letter-spacing: -1px;
            line-height: 1.1;
        }

        .resend-link {
            display: inline-block;
            margin-top: 25px;
            color: #2e7d32;
            text-decoration: none;
            font-size: 16px;
            font-weight: 800;
            transition: all 0.3s ease;
            position: relative;
            padding: 5px 10px;
            background: rgba(46, 125, 50, 0.05);
            border-radius: 8px;
        }
        
        .resend-link::after {
            content: '';
            position: absolute;
            width: 0;
            height: 2px;
            bottom: -4px;
            left: 0;
            background-color: #2e7d32;
            transition: width 0.3s ease;
        }

        .resend-link:hover {
            color: #1b5e20;
        }

        .resend-link:hover::after {
            width: 100%;
        }

        .countdown {
            color: #999;
            font-size: 14px;
            margin-top: 15px;
            font-weight: 500;
        }

        /* Error Message Handling */
        .err-msg {
            color: #d32f2f;
            background: rgba(211, 47, 47, 0.08);
            padding: 15px;
            border-radius: 15px;
            font-size: 14px;
            margin-bottom: 25px;
            display: block;
            border: 1px solid rgba(211, 47, 47, 0.1);
            animation: shake 0.5s ease-in-out;
        }

        @keyframes shake {
            0%, 100% { transform: translateX(0); }
            25% { transform: translateX(-5px); }
            75% { transform: translateX(5px); }
        }

        @media (max-width: 480px) {
            .otp-glass-card {
                padding: 45px 30px;
                border-radius: 30px;
            }
            .otp-logo-container img {
                max-height: 90px;
            }
            .input-otp-main {
                font-size: 26px;
                letter-spacing: 8px;
            }
        }
    </style>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="otp-body">
        <!-- Background Shapes -->
        <div class="bg-shape shape-1"></div>
        <div class="bg-shape shape-2"></div>
        <div class="bg-shape shape-3"></div>

        <div class="otp-glass-card">
            <div class="otp-logo-container" style="margin-bottom: 30px;">
                <img src="<%= ResolveUrl("~/Images/logo2.png") %>" alt="Esteemed Citizen's Logo" />
            </div>

            <div class="welcome-msg">Welcome,</div>
            <asp:Label ID="lblGuestName" runat="server" CssClass="guest-name" Text="Guest"></asp:Label>

            <h1 style="margin-top: 10px; font-size: 28px;">Identity Verification</h1>
            <p class="polite-subtext">
                To keep your account secure, we need to verify your identity. 
                Please confirm your mobile number below to receive a secure access code.
            </p>
            
            <asp:Panel ID="pnlError" runat="server" CssClass="err-msg" Visible="false">
                <asp:Label ID="lblError" runat="server"></asp:Label>
            </asp:Panel>

            <div class="form-group-otp">
                <span class="label-otp">Registered Mobile Number</span>
                <asp:TextBox ID="txtPhoneNumber" runat="server" CssClass="input-phone" ReadOnly="true"></asp:TextBox>
                <div style="margin-top: 15px;">
                    <asp:LinkButton ID="btnSendOTP" runat="server" CssClass="btn-send-otp" OnClick="btnSendOTP_Click">
                        <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round">
                            <line x1="22" y1="2" x2="11" y2="13"></line>
                            <polygon points="22 2 15 22 11 13 2 9 22 2"></polygon>
                        </svg>
                        <span>Send OTP Code</span>
                    </asp:LinkButton>
                </div>
            </div>

            <div class="form-group-otp" style="margin-top: 35px;">
                <span class="label-otp">Enter 6-Digit Security Code</span>
                <asp:TextBox ID="txtOTP" runat="server" CssClass="input-otp-main" MaxLength="6" 
                    autocomplete="one-time-code" placeholder="000000" inputmode="numeric" 
                    onkeypress="return (event.charCode >= 48 && event.charCode <= 57)"
                    oninput="this.value = this.value.replace(/[^0-9]/g, '');"></asp:TextBox>
            </div>

            <asp:Button ID="btnVerify" runat="server" Text="Verify & Continue" CssClass="btn-verify-otp" OnClick="btnVerify_Click" />

            <div style="margin-top: 25px;">
                <asp:LinkButton ID="btnResend" runat="server" CssClass="resend-link" OnClick="btnResend_Click">Resend Security Code</asp:LinkButton>
            </div>
        </div>
    </div>

    <div id="simpleToast" class="toast"></div>

    <script>
        function showToast(message) {
            const toast = document.getElementById('simpleToast');
            if(!toast) return;
            toast.innerText = message;
            toast.style.display = 'block';
            
            setTimeout(() => {
                toast.style.display = 'none';
            }, 3000);
        }
    </script>
</asp:Content>
