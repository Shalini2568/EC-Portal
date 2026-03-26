<%@ Page Title="" Language="C#" MasterPageFile="~/emaster.Master" AutoEventWireup="true" CodeBehind="Receipt.aspx.cs"
    Inherits="ecportal.Receipt" %>
    <asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
        <!-- Inline styles minimized - using emaster.css system -->
        <style>
            .receipt-grid {
                display: flex;
                flex-wrap: wrap;
                gap: 20px;
                justify-content: flex-start;
                padding: 20px 0;
            }

            .receipt-item {
                background: #fff;
                border: 1px solid #e1e1e1;
                border-radius: 12px;
                padding: 20px;
                width: 240px;
                text-align: center;
                transition: all 0.3s ease;
                box-shadow: 0 4px 6px rgba(0, 0, 0, 0.05);
                display: flex;
                flex-direction: column;
                align-items: center;
            }

            .receipt-item:hover {
                transform: translateY(-5px);
                box-shadow: 0 8px 15px rgba(0, 0, 0, 0.1);
                border-color: var(--primary-green);
            }

            .receipt-icon {
                width: 60px;
                height: 60px;
                background: #f8f9fa;
                border-radius: 10px;
                display: flex;
                align-items: center;
                justify-content: center;
                margin-bottom: 15px;
                color: var(--primary-green);
            }

            .receipt-id {
                font-weight: 700;
                font-size: 1.1em;
                color: var(--dark-text);
                margin-bottom: 5px;
            }

            .receipt-details {
                font-size: 0.9em;
                color: #6c757d;
                margin-bottom: 15px;
            }

            /* Simplified Dashboard Dropdown */
            .receipt-type-picker {
                display: inline-flex;
                align-items: center;
                background: #ffffff;
                padding: 10px 25px;
                border-radius: 50px;
                box-shadow: 0 8px 25px rgba(0, 0, 0, 0.05);
                border: 1px solid #f0f0f0;
                gap: 15px;
            }

            .receipt-dropdown {
                border: none;
                background: transparent;
                font-size: 1.1rem;
                font-weight: 700;
                color: var(--dark-text);
                outline: none;
                cursor: pointer;
            }

            .invoice-actions {
                display: flex;
                gap: 10px;
                width: 100%;
            }

            .invoice-actions .btn {
                flex: 1;
                font-size: 0.8em;
                padding: 8px 0;
            }
        </style>
    </asp:Content>


    <asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
        <div class="custom-row">
            <div class="custom-col-12 text-center mb-4" style="position: relative;">
                <div style="position: absolute; left: 15px; top: 0;" class="no-print">
                    <a href="landing.aspx<%= CurrentCPID %>#services-section" class="btn-outline-custom btn-sm" style="display: inline-flex; align-items: center; gap: 6px; text-decoration: none; padding: 6px 12px; border-radius: 20px; border: 1px solid #ddd; color: #666; transition: all 0.3s ease; font-size: 0.8rem;">
                        <svg width="12" height="12" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                            <line x1="19" y1="12" x2="5" y2="12"></line>
                            <polyline points="12 19 5 12 12 5"></polyline>
                        </svg>
                        Back
                    </a>
                </div>
                <h1 class="display-title">Payment Receipt Portal</h1>
                <p class="lead-text">Access and download your digital payment receipts securely.</p>
                <div style="margin-top: 10px;">
                    <asp:Label ID="lblCPIDInfo" runat="server" CssClass="badge"
                        Style="background-color: #1b5e20; color: white; padding: 5px 15px; border-radius: 20px; font-weight: normal;"
                        Visible="false"></asp:Label>
                </div>
            </div>
        </div>

        <div class="invoice-card">
            <div class="nav-inner mb-4" style="flex-wrap: wrap; gap: 20px;">
                <h3>Receipt Repository</h3>
                <div class="receipt-type-picker" style="display: flex; flex-wrap: wrap; align-items: center; gap: 20px;">
                    <div class="picker-group">
                        <span class="picker-label">Select Receipt Type</span>
                        <asp:DropDownList ID="ddlReceiptType" runat="server" CssClass="receipt-dropdown">
                            <asp:ListItem Text="-- Select Type --" Value=""></asp:ListItem>
                            <asp:ListItem Text="Water Receipt" Value="Water"></asp:ListItem>
                            <asp:ListItem Text="City Maintenance Receipt" Value="Maintenance"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="picker-group" style="padding-left: 20px; border-left: 1px solid #f0f0f0;">
                        <span class="picker-label">Year</span>
                        <asp:DropDownList ID="ddlYear" runat="server" CssClass="receipt-dropdown">
                        </asp:DropDownList>
                    </div>
                    <div class="picker-group" style="padding-left: 20px; border-left: 1px solid #f0f0f0;">
                        <span class="picker-label">Month</span>
                        <asp:DropDownList ID="ddlMonth" runat="server" CssClass="receipt-dropdown">
                            <asp:ListItem Text="-- All Months --" Value=""></asp:ListItem>
                            <asp:ListItem Text="January" Value="01"></asp:ListItem>
                            <asp:ListItem Text="February" Value="02"></asp:ListItem>
                            <asp:ListItem Text="March" Value="03"></asp:ListItem>
                            <asp:ListItem Text="April" Value="04"></asp:ListItem>
                            <asp:ListItem Text="May" Value="05"></asp:ListItem>
                            <asp:ListItem Text="June" Value="06"></asp:ListItem>
                            <asp:ListItem Text="July" Value="07"></asp:ListItem>
                            <asp:ListItem Text="August" Value="08"></asp:ListItem>
                            <asp:ListItem Text="September" Value="09"></asp:ListItem>
                            <asp:ListItem Text="October" Value="10"></asp:ListItem>
                            <asp:ListItem Text="November" Value="11"></asp:ListItem>
                            <asp:ListItem Text="December" Value="12"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="picker-group" style="padding-left: 20px; border-left: 1px solid #f0f0f0;">
                        <asp:LinkButton ID="btnShowResults" runat="server" CssClass="btn-primary-custom btn-sm"
                            OnClick="btnShowResults_Click"
                            style="text-decoration: none; display: flex; align-items: center; gap: 8px;">
                            <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor"
                                stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                                <circle cx="11" cy="11" r="8"></circle>
                                <line x1="21" y1="21" x2="16.65" y2="16.65"></line>
                            </svg>
                            Show Results
                        </asp:LinkButton>
                    </div>
                </div>
            </div>
    
            <div class="debug-section" style="text-align:center; margin-bottom: 20px;">
                <asp:Label ID="lblDebugStatus" runat="server" Text="" Visible="false" ForeColor="Red" Font-Size="14px">
                </asp:Label>
                <br />
                <asp:Label ID="lblTotalFiles" runat="server" Text="" Visible="false" Font-Bold="true" Font-Size="16px"
                    ForeColor="#1b5e20"></asp:Label>
            </div>

            <div class="receipt-grid">
                <asp:Repeater ID="rptReceipts" runat="server">
                    <ItemTemplate>
                        <div class="receipt-item">
                            <div class="receipt-icon">
                                <svg width="32" height="32" viewBox="0 0 24 24" fill="none" stroke="currentColor"
                                    stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                                    <path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z"></path>
                                    <polyline points="14 2 14 8 20 8"></polyline>
                                    <path d="M16 13H8"></path>
                                    <path d="M16 17H8"></path>
                                    <path d="M10 9H9h-1"></path>
                                </svg>
                            </div>
                            <div class="receipt-id">
                                ID: <%# Eval("ReceiptId") %>
                            </div>
                            <div class="receipt-details">
                                <div style="font-weight: 600; color: var(--primary-green);">
                                    <%# Eval("ReceiptMonth") %>
                                </div>
                                <div>Paid on: <%# Eval("Date") %>
                                </div>
                            </div>
                            <div class="invoice-actions">
                                <asp:HyperLink ID="lnkView" runat="server" NavigateUrl='<%# Eval("FilePath") %>'
                                    Target="_blank" CssClass="btn btn-outline-custom btn-sm">View</asp:HyperLink>
                                <asp:HyperLink ID="lnkDownload" runat="server" NavigateUrl='<%# Eval("DownloadPath") %>'
                                    Download='<%# Eval("FileName") %>' CssClass="btn btn-primary-custom btn-sm">Save</asp:HyperLink>

                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>

                <asp:PlaceHolder ID="phEmpty" runat="server" Visible="false">
                    <div
                        style="width: 100%; text-align: center; padding: 60px; color: #6c757d; background: #f8f9fa; border-radius: 12px; border: 2px dashed #dee2e6;">
                        <svg width="48" height="48" viewBox="0 0 24 24" fill="none" stroke="currentColor"
                            stroke-width="1" stroke-linecap="round" stroke-linejoin="round"
                            style="margin-bottom: 15px; opacity: 0.5;">
                            <path d="M13 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V9z"></path>
                            <polyline points="13 2 13 9 20 9"></polyline>
                        </svg>
                        <p style="font-size: 1.1em; margin: 0;">No receipts found for the selection.</p>
                    </div>
                </asp:PlaceHolder>
            </div>
        </div>
    </asp:Content>