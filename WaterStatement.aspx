<%@ Page Title="Water Usage Statement" Language="C#" MasterPageFile="~/emaster.Master" AutoEventWireup="true"
    CodeBehind="WaterStatement.aspx.cs" Inherits="ecportal.WaterStatement" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
        <style>
            :root {
                --primary-gradient: linear-gradient(135deg, #1e3c72 0%, #2a5298 100%);
                --accent-gradient: linear-gradient(135deg, var(--primary-green), #4a6d15);
                --card-shadow: 0 10px 40px rgba(0, 0, 0, 0.08);
                --glass-bg: rgba(255, 255, 255, 0.95);
            }

            .main-content-panel {
                animation: fadeIn 0.8s ease-out;
            }

            @keyframes fadeIn {
                from { opacity: 0; transform: translateY(20px); }
                to { opacity: 1; transform: translateY(0); }
            }

            .dashboard-header {
                margin-bottom: 40px;
                text-align: center;
            }

            /* Premium Filter Bar */
            .filter-sticky-bar {
                background: var(--glass-bg);
                backdrop-filter: blur(10px);
                padding: 15px 30px;
                border-radius: 50px;
                box-shadow: var(--card-shadow);
                display: flex;
                justify-content: center;
                align-items: center;
                gap: 20px;
                margin: -30px auto 40px;
                width: fit-content;
                z-index: 100;
                border: 1px solid rgba(255, 255, 255, 0.3);
            }

            .date-input-group {
                display: flex;
                align-items: center;
                gap: 10px;
            }

            .date-input-group label {
                font-size: 0.75rem;
                font-weight: 800;
                text-transform: uppercase;
                color: #666;
                letter-spacing: 1px;
            }

            .modern-textbox {
                border: none;
                background: #f0f2f5;
                padding: 10px 18px;
                border-radius: 20px;
                font-weight: 600;
                color: #333;
                outline: none;
                transition: all 0.3s;
                font-size: 0.9rem;
            }

            .modern-textbox:focus {
                background: #eef1f5;
                box-shadow: 0 0 0 2px var(--primary-green);
            }

            /* KPI Cards Section */
            .kpi-container {
                display: grid;
                grid-template-columns: repeat(auto-fit, minmax(220px, 1fr));
                gap: 25px;
                margin-bottom: 50px;
            }

            .premium-kpi-card {
                background: #fff;
                border-radius: 24px;
                padding: 25px;
                box-shadow: var(--card-shadow);
                transition: transform 0.3s cubic-bezier(0.175, 0.885, 0.32, 1.275);
                border: 1px solid #f0f0f0;
                position: relative;
                overflow: hidden;
            }

            .premium-kpi-card:hover {
                transform: translateY(-8px);
            }

            .premium-kpi-card::before {
                content: '';
                position: absolute;
                top: 0;
                left: 0;
                width: 5px;
                height: 100%;
                background: var(--primary-green);
            }

            .kpi-icon {
                width: 45px;
                height: 45px;
                border-radius: 12px;
                display: flex;
                align-items: center;
                justify-content: center;
                margin-bottom: 20px;
                background: rgba(94, 139, 26, 0.1);
                color: var(--primary-green);
            }

            .kpi-label {
                color: #6c757d;
                font-size: 0.85rem;
                font-weight: 700;
                text-transform: uppercase;
                letter-spacing: 0.5px;
            }

            .kpi-value {
                font-size: 1.8rem;
                font-weight: 800;
                color: #2d3436;
                margin-top: 5px;
                display: block;
            }

            /* Info Panels */
            .detail-panels {
                display: grid;
                grid-template-columns: 1fr 1fr;
                gap: 30px;
                margin-bottom: 40px;
            }

            .info-panel {
                background: #fff;
                border-radius: 20px;
                padding: 25px;
                box-shadow: 0 5px 15px rgba(0,0,0,0.03);
            }

            .panel-title {
                font-weight: 800;
                font-size: 1.1rem;
                color: var(--primary-green);
                margin-bottom: 20px;
                display: flex;
                align-items: center;
                gap: 10px;
                border-bottom: 1px solid #eee;
                padding-bottom: 15px;
            }

            .data-row {
                display: flex;
                justify-content: space-between;
                padding: 8px 0;
                font-size: 0.95rem;
                border-bottom: 1px dashed #f0f0f0;
            }

            .data-row:last-child {
                border-bottom: none;
            }

            .data-label {
                color: #666;
                font-weight: 600;
            }

            .data-value {
                color: #333;
                font-weight: 700;
            }

            /* Responsive Table Wrap */
            .premium-grid-wrap {
                background: #fff;
                border-radius: 20px;
                box-shadow: var(--card-shadow);
                margin-bottom: 40px;
                overflow-x: auto;
                -webkit-overflow-scrolling: touch;
            }

            .premium-grid {
                width: 100%;
                border-collapse: separate;
                border-spacing: 0;
            }

            .premium-grid th {
                background-color: #f8f9fa;
                color: #2d3436;
                padding: 20px 15px;
                text-align: left;
                font-size: 0.85rem;
                font-weight: 800;
                text-transform: uppercase;
                letter-spacing: 1px;
                border-bottom: 2px solid #eee;
            }

            .premium-grid td {
                padding: 18px 15px;
                font-size: 0.95rem;
                color: #444;
                border-bottom: 1px solid #f0f0f0;
                vertical-align: middle;
            }

            .premium-grid tr:hover td {
                background-color: #f9fbfa;
            }

            .status-tag {
                padding: 4px 12px;
                border-radius: 50px;
                font-size: 0.75rem;
                font-weight: 800;
                text-transform: uppercase;
                display: inline-block;
            }

            .tag-success { background: rgba(94, 139, 26, 0.1); color: var(--primary-green); }

            .text-paid { 
                color: var(--primary-green); 
                font-weight: 800; 
            }

            .net-payable-tag {
                font-size: 0.95rem;
                background: #fdf2f2;
                color: #e74c3c;
                border: 1px solid #fee2e2;
            }

            /* Action Buttons Container */
            .action-footer {
                display: flex;
                justify-content: center;
                gap: 20px;
                margin-top: 50px;
            }

            .print-btn {
                background: #6c757d;
                color: white;
                border: none;
                padding: 12px 30px;
                border-radius: 50px;
                font-weight: 700;
                cursor: pointer;
                display: flex;
                align-items: center;
                gap: 8px;
                transition: 0.3s;
            }

            .print-btn:hover {
                background: #5a6268;
                transform: translateY(-2px);
            }

            .no-print-abs {
                position: absolute;
                left: 0;
                top: 0;
            }

            @media (max-width: 900px) {
                .detail-panels { grid-template-columns: 1fr; }
                .filter-sticky-bar { 
                    flex-direction: column; 
                    border-radius: 25px;
                    width: 90%;
                    gap: 15px;
                }
                .kpi-container { grid-template-columns: 1fr 1fr; }
            }

            @media print {
                .no-print, .filter-sticky-bar, .action-footer, .no-print-abs { display: none !important; }
                .main-content-panel { padding: 0 !important; margin: 0 !important; }
                body { background: white; }
                .premium-grid-wrap { box-shadow: none; border: 1px solid #eee; }
            }
        </style>
    </asp:Content>

    <asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
        <div class="main-content-panel" id="statementView">
            
            <div class="no-print-abs no-print">
                <a href="landing.aspx<%= CurrentCPID %>#services-section" class="btn-outline-custom btn-sm" style="display: inline-flex; align-items: center; gap: 6px; text-decoration: none; padding: 6px 15px; border-radius: 20px; color: #666; font-size: 0.85rem; margin-top: -10px;">
                    <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round">
                        <line x1="19" y1="12" x2="5" y2="12"></line>
                        <polyline points="12 19 5 12 12 5"></polyline>
                    </svg>
                    Back to Portal
                </a>
            </div>

            <header class="dashboard-header">
                <h1 class="display-title">Water Billing Statement</h1>
                <p class="lead-text">Comprehensive usage history and financial summary for your property.</p>
            </header>

            <!-- Sticky Filter Bar -->
            <div class="filter-sticky-bar no-print">
                <div class="date-input-group">
                    <label>From</label>
                    <asp:TextBox ID="txtFromDate" runat="server" TextMode="Date" CssClass="modern-textbox"></asp:TextBox>
                </div>
                <div class="date-input-group">
                    <label>To</label>
                    <asp:TextBox ID="txtToDate" runat="server" TextMode="Date" CssClass="modern-textbox"></asp:TextBox>
                </div>
                <asp:LinkButton ID="btnGenerate" runat="server" CssClass="btn-primary-custom" OnClick="btnGenerate_Click" style="padding: 10px 25px;">
                    <span style="display:flex; align-items:center; gap:8px;">
                        <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                            <circle cx="11" cy="11" r="8"></circle>
                            <line x1="21" y1="21" x2="16.65" y2="16.65"></line>
                        </svg>
                        Refresh Report
                    </span>
                </asp:LinkButton>
            </div>

            <!-- KPI Row -->
            <div class="kpi-container">
                <div class="premium-kpi-card">
                    <div class="kpi-icon">
                        <svg width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M12 2v20M17 5H9.5a3.5 3.5 0 0 0 0 7h5a3.5 3.5 0 0 1 0 7H6"></path></svg>
                    </div>
                    <span class="kpi-label">Previous Balance</span>
                    <asp:Label ID="lblKPIOpening" runat="server" Text="₹0.00" CssClass="kpi-value"></asp:Label>
                </div>
                <div class="premium-kpi-card" style="border-left-color: #3498db;">
                    <div class="kpi-icon" style="background: rgba(52, 152, 219, 0.1); color: #3498db;">
                        <svg width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4"></path><polyline points="7 10 12 15 17 10"></polyline><line x1="12" y1="15" x2="12" y2="3"></line></svg>
                    </div>
                    <span class="kpi-label">Current Charges</span>
                    <asp:Label ID="lblKPICurrent" runat="server" Text="₹0.00" CssClass="kpi-value"></asp:Label>
                </div>
                <div class="premium-kpi-card" style="border-left-color: #e67e22;">
                    <div class="kpi-icon" style="background: rgba(230, 126, 34, 0.1); color: #e67e22;">
                        <svg width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect x="2" y="5" width="20" height="14" rx="2"></rect><line x1="2" y1="10" x2="22" y2="10"></line></svg>
                    </div>
                    <span class="kpi-label">Total Payments</span>
                    <asp:Label ID="lblKPIPayments" runat="server" Text="₹0.00" CssClass="kpi-value"></asp:Label>
                </div>
                <div class="premium-kpi-card" style="border-left-color: #e74c3c;">
                    <div class="kpi-icon" style="background: rgba(231, 76, 60, 0.1); color: #e74c3c;">
                        <svg width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><line x1="12" y1="1" x2="12" y2="23"></line><path d="M17 5H9.5a3.5 3.5 0 0 0 0 7h5a3.5 3.5 0 0 1 0 7H6"></path></svg>
                    </div>
                    <span class="kpi-label">Net Payable</span>
                    <asp:Label ID="lblKPINetPayable" runat="server" Text="₹0.00" CssClass="kpi-value" style="color: #e74c3c;"></asp:Label>
                </div>
            </div>

            <!-- Detail Panels -->
            <div class="detail-panels">
                <div class="info-panel">
                    <h3 class="panel-title">
                        <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><path d="M20 21v-2a4 4 0 0 0-4-4H8a4 4 0 0 0-4 4v2"></path><circle cx="12" cy="7" r="4"></circle></svg>
                        Resident Information
                    </h3>
                    <div class="data-row">
                        <span class="data-label">Full Name</span>
                        <span class="data-value"><asp:Label ID="lblName" runat="server" Text="-"></asp:Label></span>
                    </div>
                    <div class="data-row">
                        <span class="data-label">Plot/Flat No.</span>
                        <span class="data-value"><asp:Label ID="lblFlat" runat="server" Text="-"></asp:Label></span>
                    </div>
                    <div class="data-row">
                        <span class="data-label">Property Type</span>
                        <span class="data-value"><asp:Label ID="lblPlotType" runat="server" Text="-" CssClass="status-tag tag-success" style="font-size: 0.8rem;"></asp:Label></span>
                    </div>
                    <div class="data-row">
                        <span class="data-label">Citizen ID (CPID)</span>
                        <span class="data-value"><asp:Label ID="lblCPIDDisplay" runat="server" Text="-"></asp:Label></span>
                    </div>
                </div>

                <div class="info-panel">
                    <h3 class="panel-title">
                        <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z"></path><polyline points="14 2 14 8 20 8"></polyline><line x1="16" y1="13" x2="8" y2="13"></line><line x1="16" y1="17" x2="8" y2="17"></line><polyline points="10 9 9 9 8 9"></polyline></svg>
                        Statement Reference
                    </h3>
                    <div class="data-row">
                        <span class="data-label">Report Period</span>
                        <span class="data-value"><asp:Label ID="lblPeriod" runat="server" Text="-"></asp:Label></span>
                    </div>
                    <div class="data-row">
                        <span class="data-label">Date Generated</span>
                        <span class="data-value"><asp:Label ID="lblDateIssued" runat="server"></asp:Label></span>
                    </div>
                    <div class="data-row">
                        <span class="data-label">Reference ID</span>
                        <span class="data-value">WBS-<%: DateTime.Now.ToString("yyMMdd") %>-<%: Guid.NewGuid().ToString().Substring(0,4).ToUpper() %></span>
                    </div>
                </div>
            </div>

            <!-- Transaction Table -->
            <div class="premium-grid-wrap">
                <asp:GridView ID="gvStatement" runat="server" AutoGenerateColumns="false" CssClass="premium-grid" 
                    GridLines="None" Width="100%" ShowHeaderWhenEmpty="true">
                    <Columns>
                        <asp:TemplateField HeaderText="Invoice Date">
                            <ItemTemplate>
                                <%# Eval("DebitNote", "{0:dd MMM yyyy}") %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Meter Detail">
                            <ItemTemplate>
                                <div style="font-weight: 700; color: #333;"><%# Eval("meterNo") %></div>
                                <div style="font-size: 0.75rem; color: #888;">ID: <%# Eval("meterid") %></div>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="startMeterReading" HeaderText="Start" ItemStyle-HorizontalAlign="Right" />
                        <asp:BoundField DataField="endMeterReading" HeaderText="End" ItemStyle-HorizontalAlign="Right" />
                        <asp:BoundField DataField="Unit" HeaderText="Units" ItemStyle-HorizontalAlign="Center" ItemStyle-Font-Bold="true" />
                        <asp:TemplateField HeaderText="Month Charge" ItemStyle-HorizontalAlign="Right">
                            <ItemTemplate>
                                ₹<%# Eval("cmpAmount", "{0:N2}") %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Previous O/S" ItemStyle-HorizontalAlign="Right">
                            <ItemTemplate>
                                ₹<%# Eval("PREVOS", "{0:N2}") %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Total Due" ItemStyle-HorizontalAlign="Right">
                            <ItemTemplate>
                                ₹<%# Eval("CURROS", "{0:N2}") %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Payment" ItemStyle-HorizontalAlign="Right">
                            <ItemTemplate>
                                <span class='<%# Convert.ToDecimal(Eval("PaymentMade")) > 0 ? "text-paid" : "" %>'>
                                    ₹<%# Eval("PaymentMade", "{0:N2}") %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Net Payable" ItemStyle-HorizontalAlign="Right">
                            <ItemTemplate>
                                <span class="status-tag net-payable-tag">
                                    ₹<%# Eval("PayableAmount", "{0:N2}") %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <EmptyDataTemplate>
                        <div style="padding: 60px; text-align: center; color: #888;">
                            <svg width="48" height="48" viewBox="0 0 24 24" fill="none" stroke="#ccc" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round" style="margin-bottom: 15px;"><path d="M14.5 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V7.5L14.5 2z"></path><polyline points="14 2 14 8 20 8"></polyline><line x1="12" y1="18" x2="12" y2="12"></line><line x1="9" y1="15" x2="15" y2="15"></line></svg>
                            <p style="font-size: 1.1rem; font-weight: 600;">No transactions found</p>
                            <p>Try adjusting your date range to see historical data.</p>
                        </div>
                    </EmptyDataTemplate>
                </asp:GridView>
            </div>

            <div class="action-footer no-print">
               <button type="button" class="print-btn" onclick="window.print();">
                   <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><polyline points="6 9 6 2 18 2 18 9"></polyline><path d="M6 18H4a2 2 0 0 1-2-2v-5a2 2 0 0 1 2-2h16a2 2 0 0 1 2 2v5a2 2 0 0 1-2 2h-2"></path><rect x="6" y="14" width="12" height="8"></rect></svg>
                   Download Statement
               </button>
               <asp:LinkButton ID="btnPayNow" runat="server" CssClass="btn-primary-custom" OnClick="btnPayNow_Click" style="padding: 12px 45px; border-radius: 50px; font-weight: 800; font-size: 1.1rem; box-shadow: 0 10px 20px rgba(94, 139, 26, 0.2);">
                   Make Payment Now
               </asp:LinkButton>
            </div>

            <div class="summary-section" id="divSummary" runat="server" visible="false" style="display:none;">
                <!-- Hidden but kept for logic compatibility if needed -->
                <asp:Label ID="lblTotalAmount" runat="server"></asp:Label>
            </div>
        </div>

        <script>
            // Add a little pulse to the Pay button if there's an outstanding amount
            document.addEventListener('DOMContentLoaded', function() {
                const netPayable = document.querySelector('.premium-kpi-card:last-child .kpi-value');
                if (netPayable && netPayable.innerText !== '₹0.00') {
                    // netPayable.classList.add('pulse');
                }
            });
        </script>
    </asp:Content>
