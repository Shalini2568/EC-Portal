<%@ Page Title="Welcome - Esteemed Citizen's Portal" Language="C#" MasterPageFile="~/emaster.Master"
    AutoEventWireup="true" CodeBehind="landing.aspx.cs" Inherits="ecportal.landing" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
        <meta charset="UTF-8">
        <style>
            /*    <video autoplay muted loop class="background-video">
    <source src="3524178793-preview.mp4" type="video/mp4">
</video>*/
            .hero {
                padding: 120px 0;
                position: relative;
                overflow: hidden;
                background: #000;
                /* Fallback for video */
                color: white;
            }

            .hero-bg-image {
                position: absolute;
                top: 0;
                left: 0;
                width: 100%;
                height: 100%;
                object-fit: cover;
                z-index: 1;
                opacity: 0.5;
                /* Balanced for professional look and readability */
                animation: slowZoom 20s ease-in-out infinite alternate;
            }

            @keyframes slowZoom {
                from {
                    transform: scale(1);
                }

                to {
                    transform: scale(1.1);
                }
            }

            .hero-overlay {
                position: absolute;
                top: 0;
                left: 0;
                width: 100%;
                height: 100%;
                background: linear-gradient(to right, rgba(0, 0, 0, 0.8) 0%, rgba(0, 0, 0, 0.4) 100%);
                z-index: 2;
            }

            .hero-grid {
                display: flex;
                align-items: center;
                gap: 50px;
                width: 100%;
                position: relative;
                z-index: 3;
            }

            .hero-fluid-no-padding {
                padding-left: 60px !important;
                padding-right: 0 !important;
                /* Absolute edge for photo */
                width: 100% !important;
                max-width: 100% !important;
            }

            .hero-text {
                max-width: 800px;
                /* Slightly wider for fluid container */
            }

            .hero-photo-container {
                display: none;
                flex-direction: column;
                align-items: center;
                justify-content: center;
                width: 380px;
                position: absolute;
                right: 50px;
                top: 50%;
                transform: translateY(-50%);
                z-index: 10;
            }

            .hero-photo {
                width: 320px;
                height: 400px;
                object-fit: cover;
                border-radius: 25px;
                border: 6px solid rgba(255, 255, 255, 0.15);
                box-shadow: 0 30px 60px rgba(0, 0, 0, 0.5);
                backdrop-filter: blur(10px);
                margin-bottom: 20px;
                transition: transform 0.5s ease;
                animation: fadeInOnly 1s ease-out backwards;
            }

            .hero-photo:hover {
                transform: scale(1.02);
            }

            .welcome-owner {
                font-size: 1.25rem;
                font-family: 'Inter', 'Segoe UI', Roboto, Helvetica, Arial, sans-serif;
                font-weight: 500;
                color: #f8f9fa;
                letter-spacing: 0.5px;
                text-transform: capitalize;
                text-shadow: 0 2px 4px rgba(0, 0, 0, 0.6);
                text-align: center;
                display: block;
                animation: fadeInUp 1s ease-out 0.3s both;
                width: 100%; /* Matches container width (300px) */
                margin-top: 10px;
                border-top: 1px solid rgba(255,255,255,0.2);
                padding-top: 15px;
            }

            @keyframes fadeInOnly {
                from { opacity: 0; }
                to { opacity: 1; }
            }

            @media (max-width: 992px) {
                .welcome-owner {
                    text-align: center;
                }
                .hero-fluid-no-padding {
                    padding-left: 20px !important;
                    padding-right: 20px !important;
                }
                .hero-photo-container {
                    margin-left: auto;
                    margin-right: auto;
                }
            }

            @keyframes fadeInRight {
                from {
                    opacity: 0;
                    transform: translateX(30px);
                }

                to {
                    opacity: 1;
                    transform: translateX(0);
                }
            }

            .hero-text h1 {
                font-size: 64px;
                /* Slightly larger for more impact */
                color: #ffffff;
                margin-bottom: 25px;
                text-shadow: 0 4px 10px rgba(0, 0, 0, 0.5);
                line-height: 1.1;
                animation: fadeInUp 1s ease-out;
            }

            @keyframes fadeInUp {
                from {
                    opacity: 0;
                    transform: translateY(20px);
                }

                to {
                    opacity: 1;
                    transform: translateY(0);
                }
            }

            .hero-text p {
                font-size: 19px;
                line-height: 1.7;
                color: #e0e0e0;
                margin-bottom: 30px;
            }

            .btn-primary-landing {
                background: #2e7d32;
                color: white;
                padding: 12px 30px;
                border-radius: 30px;
                border: none;
                cursor: pointer;
                margin-right: 15px;
                font-weight: 600;
                transition: background 0.3s ease;
            }

            .btn-primary-landing:hover {
                background: #1b5e20;
            }

            .btn-outline-landing {
                border: 2px solid #ffffff;
                background: transparent;
                color: #ffffff;
                padding: 10px 28px;
                border-radius: 30px;
                cursor: pointer;
                font-weight: 600;
                transition: all 0.3s ease;
            }

            .btn-outline-landing:hover {
                background: #ffffff;
                color: #2e7d32;
            }

            .services {
                padding: 80px 0;
                background-color: #f9fdf9;
            }

            .section-title {
                text-align: center;
                font-size: 34px;
                color: #1b5e20;
                margin-bottom: 50px;
            }

            .card-grid {
                display: grid;
                grid-template-columns: repeat(4, 1fr);
                gap: 25px;
            }

            .service-card {
                background: white;
                padding: 35px;
                border-radius: 15px;
                box-shadow: 0 4px 15px rgba(0, 0, 0, 0.05);
                transition: all 0.3s ease;
                text-align: center;
                border-top: 4px solid #81c784;
            }

            .service-card:hover {
                transform: translateY(-8px);
                box-shadow: 0 12px 30px rgba(0, 0, 0, 0.1);
                border-top-color: #2e7d32;
            }

            .service-card h3 {
                color: #2e7d32;
                margin-bottom: 15px;
            }

            @media (max-width: 992px) {
                .hero-grid {
                    flex-direction: column;
                    text-align: center;
                    max-width: 800px;
                }

                .hero-photo-container {
                    position: relative;
                    margin: 40px auto 0 auto;
                    right: auto;
                    top: auto;
                    transform: none;
                }

                .hero-shape {
                    margin: 40px auto 0;
                }

                .card-grid {
                    grid-template-columns: repeat(2, 1fr);
                }
            }

            @media (max-width: 576px) {
                .card-grid {
                    grid-template-columns: 1fr;
                }
            }

            .scroll-indicator {
                position: absolute;
                bottom: 30px;
                left: 50%;
                transform: translateX(-50%);
                z-index: 4;
                display: flex;
                flex-direction: column;
                align-items: center;
                gap: 10px;
                color: rgba(255, 255, 255, 0.6);
                font-size: 16px;
                /* Increased from 14px */
                text-transform: uppercase;
                letter-spacing: 2.5px;
                /* Slightly more space for clarity */
                animation: fadeIn 2s ease-in;
            }

            .mouse {
                width: 26px;
                height: 42px;
                border: 2px solid rgba(255, 255, 255, 0.4);
                border-radius: 20px;
                position: relative;
            }

            .mouse::before {
                content: '';
                width: 4px;
                height: 8px;
                background: var(--white);
                position: absolute;
                top: 8px;
                left: 50%;
                transform: translateX(-50%);
                border-radius: 2px;
                animation: scrollMouse 2s infinite;
            }

            /* Feature & Stats Sections */
            .features-section {
                padding: 100px 0;
                background: var(--white);
            }

            .feature-grid {
                display: grid;
                grid-template-columns: repeat(auto-fit, minmax(280px, 1fr));
                gap: 40px;
                margin-top: 50px;
            }

            .feature-box {
                padding: 40px;
                background: var(--light-bg);
                border-radius: 20px;
                transition: all 0.3s ease;
                border: 1px solid #eee;
                text-align: center;
            }

            .feature-box:hover {
                background: var(--white);
                box-shadow: 0 15px 40px rgba(0, 0, 0, 0.08);
                transform: translateY(-10px);
                border-color: #2e7d32;
            }

            .feature-icon {
                font-size: 2.5rem;
                margin-bottom: 20px;
                display: block;
            }

            .feature-box h3 {
                margin-bottom: 15px;
                color: #2e7d32;
            }


            @keyframes scrollMouse {
                0% {
                    opacity: 1;
                    transform: translate(-50%, 0);
                }

                100% {
                    opacity: 0;
                    transform: translate(-50%, 15px);
                }
            }

            @keyframes fadeIn {
                from {
                    opacity: 0;
                }

                to {
                    opacity: 1;
                }
            }

            /* Hide Home link exclusively on the landing page */
            #navItemHome {
                display: none !important;
            }
            /* ADVERTISING TICKER STYLES */
            .ad-ticker-wrapper {
                background: linear-gradient(to right, #000 0%, #0a0a0a 50%, #000 100%);
                border-top: 1px solid rgba(255,255,255,0.05);
                border-bottom: 2px solid #2e7d32;
                padding: 10px 0;
                overflow: hidden;
                position: relative;
                z-index: 10;
                box-shadow: 0 4px 15px rgba(0,0,0,0.3);
            }

            .ad-ticker-wrapper:hover .ad-ticker-content {
                animation-play-state: paused;
            }

            .ad-ticker-content {
                display: flex;
                white-space: nowrap;
                animation: adTickerLoop 40s linear infinite;
                width: max-content;
            }

            @keyframes adTickerLoop {
                0% { transform: translateX(0); }
                100% { transform: translateX(-50%); }
            }

            .ad-item {
                display: inline-flex;
                align-items: center;
                gap: 15px;
                padding: 0 50px;
                color: #e0e0e0;
                font-family: 'Inter', sans-serif;
                font-size: 15px;
                letter-spacing: 0.3px;
            }

            .ad-item .ad-badge {
                background: #2e7d32;
                color: #fff;
                padding: 3px 10px;
                border-radius: 4px;
                font-size: 11px;
                font-weight: 800;
                text-transform: uppercase;
                box-shadow: 0 0 10px rgba(46, 125, 50, 0.5);
            }

            .ad-item .ad-dates {
                color: #81c784;
                font-size: 13px;
                font-style: italic;
                opacity: 0.8;
            }

            .ad-bullet {
                color: #2e7d32;
                font-size: 20px;
            }

        </style>
    </asp:Content>

    <asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
        <!-- HERO SECTION -->
        <section class="hero">
            <img src="https://images.unsplash.com/photo-1522071820081-009f0129c71c?auto=format&fit=crop&w=1600&q=80"
                class="hero-bg-image" alt="Professional Team" />
            <div class="hero-overlay"></div>
            <div class="custom-container-fluid hero-fluid-no-padding">
                <div class="hero-grid">
                    <div class="hero-text">
                        <h1>Digital Governance Made Simple</h1>
                        <p>
                            Access essential citizen services securely and efficiently.
                            Apply, track and download certificates anytime through our
                            trusted EC portal platform.
                        </p>
                        <div class="hero-btns">
                            <a href="#services-section" class="btn-primary-landing"
                                style="display: inline-block; text-decoration: none;">Explore Services</a>

<%--                            <asp:Button ID="btnSupport" runat="server" Text="Customer Support"
                                CssClass="btn-outline-landing" OnClick="btnSupport_Click" />
                        </div>--%>
                    </div>
                    <asp:Panel ID="pnlOwnerPhoto" runat="server" CssClass="hero-photo-container">
                        <asp:Image ID="imgOwnerPhoto" runat="server" CssClass="hero-photo" AlternateText="Owner Photo" />
                        <asp:Label ID="lblWelcomeOwner" runat="server" CssClass="welcome-owner"></asp:Label>
                    </asp:Panel>
                    <asp:Label ID="lblDBError" runat="server" ForeColor="Red" Font-Size="Small" Visible="false" style="display:block; margin-top:10px;"></asp:Label>
                </div>
            </div>
            <div class="scroll-indicator">
                <span>Explore</span>
                <div class="mouse"></div>
            </div>
        </section>

        <!-- CREATIVE ADVERTISING TICKER -->
        <asp:Panel ID="pnlAdTicker" runat="server" CssClass="ad-ticker-wrapper" Visible="false">
            <div class="ad-ticker-content">
                <asp:Literal ID="litAdContent" runat="server"></asp:Literal>
                <asp:Literal ID="litAdContentRepeat" runat="server"></asp:Literal>
            </div>
        </asp:Panel>

        <!-- GLASS SERVICES SECTION -->
        <section id="services-section" class="services-glass">
            <div class="custom-container">
                <h2 class="section-title" style="color: white; margin-bottom: 60px;">Digital Citizen Services</h2>

                <div class="glass-cards-wrap">
                    <a href="WaterInvoice.aspx<%= CurrentCPID %>" class="glass-card" data-text=" Water Invoice" style="--r:-15;">
                        <span class="card-icon">🧾</span>
                    </a>

                    <a href="WaterStatement.aspx<%= CurrentCPID %>" class="glass-card" data-text="Water Billing Statement"
    style="--r:15;">
                        
                        <span class="card-icon"
                            style="position: relative; display: flex; justify-content: center; align-items: center;">
                            <span
                                style="position: absolute; font-size: 1.3em; opacity: 0.3; transform: translate(5px, 5px); z-index: 0;">💧</span>
                            <span style="position: relative; z-index: 1;">📝</span>
                        </span>


                    <a href="CityInvoice.aspx<%= CurrentCPID %>" class="glass-card" data-text="City Maintenance Invoice" style="--r:5;">
                        <span class="card-icon">🏢</span>
                    </a>
                    
<%--                        <span class="card-icon"
                            style="position: relative; display: flex; justify-content: center; align-items: center;">
                            <span
                                style="position: absolute; font-size: 1.3em; opacity: 0.3; transform: translate(5px, 5px); z-index: 0;">💧</span>
                            <span style="position: relative; z-index: 1;">📝</span>
                        </span>--%>  
                    </a>
                    <a href="ComingSoon.aspx<%= CurrentCPID %>" class="glass-card" data-text="City Maintenance Billing Statement"
                        style="--r:-5;">
                        <span class="card-icon">📊</span>
                    </a>

                    
                    <a href="Receipt.aspx<%= CurrentCPID %>" class="glass-card" data-text="Payment Receipt" style="--r:5;">
                        <span class="card-icon">💸</span>
                    </a>

                    
                    <asp:Panel ID="pnlNDCCard" runat="server" Visible="false" style="display:contents;">
                    <a href="ndc.aspx<%= CurrentCPID %>" class="glass-card" data-text="NDC " style="--r:5;">
                        <span class="card-icon">✔️</span>
                    </a>
                    </asp:Panel>

                    

                                        <a href="Payment.aspx<%= CurrentCPID %>" class="glass-card" data-text="Pay Outstanding " style="--r:5;">
    <span class="card-icon">💵</span>
</a>

                                        <a href="EKyc.aspx<%= CurrentCPID %>" class="glass-card" data-text="KYC form " style="--r:5;">
    <span class="card-icon">📑</span>
</a>

                </div>
            </div>
        </section>

        <!-- WHY CHOOSE US SECTION -->
        <section class="features-section">
            <div class="custom-container">
                <h2 class="section-title">Why Choose EC Portal?</h2>
                <div class="feature-grid">
                    <div class="feature-box">
                        <span class="feature-icon">🔒</span>r
                        <h3>Secure & Trusted</h3>
                        <p>Your data is protected with enterprise-grade security and encryption protocols.</p>
                    </div>
                    <div class="feature-box">
                        <span class="feature-icon">⚡</span>
                        <h3>Fast & Efficient</h3>
                        <p>Process applications and downloads in minutes, not days. Optimized for speed.</p>
                    </div>
                    <div class="feature-box">
                        <span class="feature-icon">📱</span>
                        <h3>24/7 Access</h3>
                        <p>Access your citizen dashboard anytime, anywhere, from any device.</p>
                    </div>
                </div>
            </div>
        </section>
    </asp:Content>
