<%@ Page Title="Under Development - EC Portal" Language="C#" MasterPageFile="~/emaster.Master" AutoEventWireup="true" CodeBehind="ComingSoon.aspx.cs" Inherits="ecportal.ComingSoon" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .coming-soon-container {
            display: flex;
            align-items: center;
            justify-content: center;
            min-height: 70vh;
            padding: 40px 20px;
        }

        .cs-card {
            background: rgba(255, 255, 255, 0.85); /* Glassmorph effect */
            backdrop-filter: blur(15px);
            -webkit-backdrop-filter: blur(15px);
            border: 1px solid rgba(255, 255, 255, 0.4);
            border-radius: 40px;
            padding: 70px 50px;
            text-align: center;
            max-width: 650px;
            width: 100%;
            box-shadow: 0 40px 100px -20px rgba(0, 0, 0, 0.12);
            position: relative;
            overflow: hidden;
            animation: slideUpScale 1s cubic-bezier(0.19, 1, 0.22, 1);
        }

        @keyframes slideUpScale {
            0% { opacity: 0; transform: translateY(40px) scale(0.95); }
            100% { opacity: 1; transform: translateY(0) scale(1); }
        }

        /* Decorative Background Gradient Animation */
        .cs-card::before {
            content: '';
            position: absolute;
            top: -50%;
            left: -50%;
            width: 200%;
            height: 200%;
            background: radial-gradient(circle, rgba(46, 125, 50, 0.05) 0%, transparent 70%);
            z-index: -1;
            animation: pulseBg 8s infinite ease-in-out;
        }

       

        @keyframes pulseBg {
            0%, 100% { transform: scale(1); }
            50% { transform: scale(1.1); }
        }

        .cs-icon-area {
            position: relative;
            width: 120px;
            height: 120px;
            margin: 0 auto 35px;
            display: flex;
            align-items: center;
            justify-content: center;
            background: rgba(46, 125, 50, 0.1);
            border-radius: 50%;
        }

       

        .cs-icon-area span {
            font-size: 64px;
            z-index: 2;
        }

        .icon-ring {
            position: absolute;
            width: 100%;
            height: 100%;
            border: 3px dashed #2e7d32;
            border-radius: 50%;
            animation: spinRing 15s linear infinite;
        }

        @keyframes spinRing {
            from { transform: rotate(0deg); }
            to { transform: rotate(360deg); }
        }

        .cs-card h1 {
            font-size: 48px;
            font-weight: 850;
            margin-bottom: 20px;
            letter-spacing: -1.5px;
            color: #1b5e20;
            line-height: 1.1;
        }

        .cs-card p {
            font-size: 19px;
            color: #556b55;
            line-height: 1.7;
            margin-bottom: 45px;
            max-width: 500px;
            margin-left: auto;
            margin-right: auto;
        }

        .btn-return {
            background: #2e7d32;
            color: #ffffff !important;
            padding: 16px 45px;
            border-radius: 60px;
            text-decoration: none;
            font-weight: 700;
            font-size: 17px;
            transition: all 0.4s cubic-bezier(0.4, 0, 0.2, 1);
            display: inline-flex;
            align-items: center;
            gap: 12px;
            box-shadow: 0 12px 30px -10px rgba(46, 125, 50, 0.4);
            border: none;
            cursor: pointer;
        }

        .btn-return:hover {
            background: #1b5e20;
            transform: translateY(-5px);
            box-shadow: 0 20px 40px -10px rgba(46, 125, 50, 0.5);
        }

        .btn-return svg {
            width: 20px;
            height: 20px;
            transition: transform 0.3s ease;
        }

        .btn-return:hover svg {
            transform: translateX(-6px);
        }

        @media (max-width: 576px) {
            .cs-card {
                padding: 50px 25px;
            }
            .cs-card h1 {
                font-size: 34px;
            }
            .cs-card p {
                font-size: 17px;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="coming-soon-container">
        <div class="cs-card">
            <div class="cs-icon-area">
                <div class="icon-ring"></div>
                <span>🚀</span>
            </div>
            
            <h1>Under<br/>Development</h1>
            
            <p>
                Something grand is taking shape. We're refining every detail of this feature 
                to ensure you receive a state-of-the-art citizen experience.
            </p>
            
            <a href="landing.aspx<%= CurrentCPID %>" class="btn-return">
                <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="3" stroke-linecap="round" stroke-linejoin="round">
                    <line x1="19" y1="12" x2="5" y2="12"></line>
                    <polyline points="12 19 5 12 12 5"></polyline>
                </svg>
                Back to Dashboard
            </a>
        </div>
    </div>
</asp:Content>