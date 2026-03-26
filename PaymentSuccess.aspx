<%@ Page Title="" Language="C#" MasterPageFile="~/emaster.Master" AutoEventWireup="true" CodeBehind="PaymentSuccess.aspx.cs" Inherits="ecportal.PaymentSuccess" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/bootstrap/5.3.3/css/bootstrap.min.css" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.2/css/all.min.css" />
    <link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Poppins:wght@300;400;500;600;700&display=swap" />
    <style>
        :root {
            --bg-body: #f3f4f6;
            --bg-card: #ffffff;
            --text-main: #1f2937;
            --text-muted: #6b7280;
            --border-light: #e5e7eb;
            --color-success: #059669;
            --color-water: #0284c7;
            --color-cmo: #059669;
            --shadow-md: 0 4px 6px -1px rgba(0,0,0,0.1), 0 2px 4px -1px rgba(0,0,0,0.06);
        }
        .success-container { padding: 3rem 1rem; max-width: 680px; margin: 0 auto; }
        .success-card { background: var(--bg-card); border-radius: 12px; padding: 2.5rem; box-shadow: var(--shadow-md); border: 1px solid var(--border-light); text-align: center; }
        .success-icon { font-size: 4rem; color: var(--color-success); margin-bottom: 1.5rem; }
        .txn-details { background: #f8fafc; border-radius: 8px; padding: 1.25rem; margin: 2rem 0; text-align: left; border: 1px solid var(--border-light); }
        .txn-detail-row { display: flex; justify-content: space-between; padding: 8px 0; border-bottom: 1px solid var(--border-light); }
        .txn-detail-row:last-child { border-bottom: none; }
        .detail-label { color: var(--text-muted); font-size: 0.9rem; }
        .detail-value { font-weight: 600; color: var(--text-main); font-size: 0.9rem; }
        .btn-download-water { background: var(--color-water); border: none; color: white; padding: 10px 24px; border-radius: 8px; font-weight: 600; font-size: 0.95rem; text-decoration: none; display: inline-flex; align-items: center; gap: 8px; transition: all 0.2s ease; }
        .btn-download-water:hover { background: #0369a1; color: white; transform: translateY(-1px); }
        .btn-download-cmo { background: var(--color-cmo); border: none; color: white; padding: 10px 24px; border-radius: 8px; font-weight: 600; font-size: 0.95rem; text-decoration: none; display: inline-flex; align-items: center; gap: 8px; transition: all 0.2s ease; }
        .btn-download-cmo:hover { background: #047857; color: white; transform: translateY(-1px); }
        .btn-back { background: #f3f4f6; border: 1px solid var(--border-light); color: var(--text-main); padding: 10px 24px; border-radius: 8px; font-weight: 500; font-size: 0.95rem; text-decoration: none; display: inline-flex; align-items: center; gap: 8px; transition: all 0.2s ease; }
        .btn-back:hover { background: #e5e7eb; color: var(--text-main); }
        .receipt-section { margin-top: 2rem; padding-top: 1.5rem; border-top: 1px solid var(--border-light); }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="success-container">
        <div class="success-card">
            <div class="success-icon">
                <i class="fas fa-check-circle"></i>
            </div>
            <h2 class="fw-bold mb-2">Payment Successful!</h2>
            <p class="text-muted mb-0">Thank you. Your transaction has been processed and your account has been credited.</p>

            <div class="txn-details">
                <div class="txn-detail-row">
                    <span class="detail-label">Transaction ID</span>
                    <span class="detail-value"><asp:Literal ID="litTxnId" runat="server"></asp:Literal></span>
                </div>
                <div class="txn-detail-row">
                    <span class="detail-label">Easebuzz Payment ID</span>
                    <span class="detail-value"><asp:Literal ID="litPaymentId" runat="server"></asp:Literal></span>
                </div>
                <div class="txn-detail-row">
                    <span class="detail-label">Amount Paid</span>
                    <span class="detail-value">&#8377;<asp:Literal ID="litAmount" runat="server"></asp:Literal></span>
                </div>
                <div class="txn-detail-row">
                    <span class="detail-label">Date &amp; Time</span>
                    <span class="detail-value"><asp:Literal ID="litDate" runat="server"></asp:Literal></span>
                </div>
            </div>

            <asp:Panel ID="pnlReceipts" runat="server" CssClass="receipt-section">
                <p class="text-muted mb-4"><i class="fas fa-file-pdf me-1"></i> Your payment receipts have been generated. You can download them below:</p>
                <div class="d-flex justify-content-center flex-wrap gap-3">
                    <asp:HyperLink ID="lnkWaterReceipt" runat="server" CssClass="btn-download-water" Target="_blank" Visible="false">
                        <i class="fas fa-download"></i> Water Receipt (PDF)
                    </asp:HyperLink>
                    <asp:HyperLink ID="lnkCMOReceipt" runat="server" CssClass="btn-download-cmo" Target="_blank" Visible="false">
                        <i class="fas fa-download"></i> CMO Receipt (PDF)
                    </asp:HyperLink>
                </div>
            </asp:Panel>

            <div class="mt-5">
                <asp:HyperLink ID="lnkBack" runat="server" NavigateUrl="Payment.aspx" CssClass="btn-back"><i class="fas fa-arrow-left"></i> Back to Payment Portal</asp:HyperLink>
            </div>
        </div>
    </div>
</asp:Content>

