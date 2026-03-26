<%@ Page Title="NDC Invoices" Language="C#" MasterPageFile="~/emaster.Master" AutoEventWireup="true"
    CodeBehind="ndc.aspx.cs" Inherits="ecportal.ndc" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    </asp:Content>
    <asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
        <div class="custom-row">
            

            <div class="custom-col-12 text-center mb-4">
                <h1 class="display-title">NDC Invoices</h1>
                <p class="lead-text">Access and retrieve your Non-Development Charges (NDC) invoices professionally.</p>
                <div style="margin-top: 10px;">
                    <asp:Label ID="lblCPIDInfo" runat="server" CssClass="badge"
                        Style="background-color: #1b5e20; color: white; padding: 5px 15px; border-radius: 20px; font-weight: normal;"
                        Visible="false"></asp:Label>
                </div>
            </div>
        </div>

        <!-- Invoice Repository Component -->
        <div class="invoice-card">
            <div class="nav-inner mb-4" style="flex-wrap: wrap; gap: 20px;">
                <h3>NDC Repository</h3>
                <div class="advanced-range-picker">
                    <div class="picker-group">
                        <span class="picker-label">From Month</span>
                        <asp:TextBox ID="txtDateFrom" runat="server" TextMode="Month" CssClass="advanced-month-input" autocomplete="off">
                        </asp:TextBox>
                    </div>
                    <div class="picker-divider">
                        <svg width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor"
                            stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                            <line x1="5" y1="12" x2="19" y2="12"></line>
                            <polyline points="12 5 19 12 12 19"></polyline>
                        </svg>
                    </div>
                    <div class="picker-group">
                        <span class="picker-label">To Month</span>
                        <asp:TextBox ID="txtDateTo" runat="server" TextMode="Month" CssClass="advanced-month-input" autocomplete="off">
                        </asp:TextBox>

                    </div>
                    <div class="picker-group" style="justify-content: center; margin-left: 10px;">
                        <asp:LinkButton ID="btnFilter" runat="server" CssClass="btn-primary-custom btn-sm"
                            OnClick="btnFilter_Click">
                            Apply Filter
                        </asp:LinkButton>
                    </div>
                </div>
            </div>

            <style>
                .invoice-grid {
                    display: flex;
                    flex-wrap: wrap;
                    gap: 20px;
                    justify-content: flex-start;
                    padding: 20px 0;
                }

                .invoice-item {
                    background: #fff;
                    border: 1px solid #e1e1e1;
                    border-radius: 12px;
                    padding: 20px;
                    width: 220px;
                    text-align: center;
                    transition: all 0.3s ease;
                    box-shadow: 0 4px 6px rgba(0, 0, 0, 0.05);
                    display: flex;
                    flex-direction: column;
                    align-items: center;
                }

                .invoice-item:hover {
                    transform: translateY(-5px);
                    box-shadow: 0 8px 15px rgba(0, 0, 0, 0.1);
                    border-color: #28a745;
                }

                .pdf-icon {
                    width: 60px;
                    height: 60px;
                    background: #f8f9fa;
                    border-radius: 10px;
                    display: flex;
                    align-items: center;
                    justify-content: center;
                    margin-bottom: 15px;
                    color: #dc3545;
                }

                .invoice-name {
                    font-weight: 600;
                    font-size: 0.95em;
                    color: #333;
                    margin-bottom: 5px;
                    word-break: break-all;
                    display: -webkit-box;
                    -webkit-line-clamp: 2;
                    line-clamp: 2;
                    -webkit-box-orient: vertical;
                    overflow: hidden;
                    height: 2.8em;
                }

                .invoice-date {
                    font-size: 0.8em;
                    color: #6c757d;
                    margin-bottom: 15px;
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

            <div style="margin-bottom: 20px; font-weight: bold; color: #333;">
                <asp:Label ID="lblTotalFiles" runat="server" Text=""></asp:Label>
            </div>

            <div class="invoice-grid">
                <asp:Repeater ID="rptInvoices" runat="server">
                    <ItemTemplate>
                        <div class="invoice-item">
                            <div class="pdf-icon">
                                <svg width="32" height="32" viewBox="0 0 24 24" fill="none" stroke="currentColor"
                                    stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                                    <path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z"></path>
                                    <polyline points="14 2 14 8 20 8"></polyline>
                                    <line x1="16" y1="13" x2="8" y2="13"></line>
                                    <line x1="16" y1="17" x2="8" y2="17"></line>
                                    <polyline points="10 9 9 9 8 9"></polyline>
                                </svg>
                            </div>
                            


                            <div class="invoice-name" title='<%# Eval("FileName") %>'>
                                <%# Eval("FileName") %>
                            </div>
                            <div class="invoice-date">
                                <%# Eval("DisplayMonth") %>
                            </div>
                            <div class="invoice-actions">
                                <asp:HyperLink ID="lnkView" runat="server" NavigateUrl='<%# Eval("ViewUrl") %>'
                                    Target="_blank" CssClass="btn btn-outline-custom btn-sm">View</asp:HyperLink>
                                <asp:HyperLink ID="lnkDownload" runat="server" NavigateUrl='<%# Eval("DownloadUrl") %>'
                                    Download='<%# Eval("FileName") %>' CssClass="btn btn-primary-custom btn-sm">Save
                                </asp:HyperLink>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>

                <asp:PlaceHolder ID="phEmpty" runat="server" Visible="true">
                    <div
                        style="width: 100%; text-align: center; padding: 60px; color: #6c757d; background: #f8f9fa; border-radius: 12px; border: 2px dashed #dee2e6;">
                        <svg width="48" height="48" viewBox="0 0 24 24" fill="none" stroke="currentColor"
                            stroke-width="1" stroke-linecap="round" stroke-linejoin="round"
                            style="margin-bottom: 15px; opacity: 0.5;">
                            <path d="M13 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V9z"></path>
                            <polyline points="13 2 13 9 20 9"></polyline>
                        </svg>
                        <asp:Literal ID="litEmptyMsg" runat="server">
                            <p style="font-size: 1.1em; margin: 0; font-weight: 600;">Your invoice is being prepared.</p>
                            <p style="font-size: 0.9em; margin: 6px 0 0; color: #888;">PDFs are generated after the billing cycle closes for the selected month. Please check back shortly or try a different date range.</p>
                        </asp:Literal>
                        <asp:Literal ID="litDebug" runat="server" Visible="false"></asp:Literal>
                    </div>
                </asp:PlaceHolder>
            </div>
            <div style="margin-top: 20px; color: #d9534f; font-size: 0.9em; text-align: center;">
                <asp:Label ID="lblDebugStatus" runat="server" Visible="false"></asp:Label>
            </div>
        </div>
        

    </asp:Content>
