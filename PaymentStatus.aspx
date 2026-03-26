<%@ Page Title="" Language="C#" MasterPageFile="~/emaster.Master" AutoEventWireup="true" CodeBehind="PaymentStatus.aspx.cs" Inherits="ecportal.PaymentStatus" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/bootstrap/5.3.3/css/bootstrap.min.css" />
    <style>
        .status-container { display: flex; align-items: center; justify-content: center; min-height: 60vh; padding: 2rem 0; }
        .status-card { background: white; padding: 40px; border-radius: 12px; box-shadow: 0 4px 15px rgba(0,0,0,0.1); text-align: center; max-width: 500px; width: 100%; border: 1px solid #eee; }
        .status-icon { font-size: 4rem; margin-bottom: 20px; }
        .success { color: #28a745; }
        .failure { color: #dc3545; }
        .btn-home { margin-top: 20px; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="status-container">
        <div class="status-card" id="pnlStatus" runat="server">
            <div class="status-icon"><asp:Literal ID="litIcon" runat="server"></asp:Literal></div>
            <h2 class="mb-3"><asp:Literal ID="litStatusTitle" runat="server">Processing...</asp:Literal></h2>
            <p class="text-muted mb-4"><asp:Literal ID="litStatusMsg" runat="server">Please wait while we verify your transaction.</asp:Literal></p>
            <div class="mb-4 text-start p-3 bg-light rounded">
                <strong>Transaction ID:</strong> <asp:Literal ID="litTxnId" runat="server"></asp:Literal><br />
                <strong>Amount:</strong> &#8377;<asp:Literal ID="litAmount" runat="server"></asp:Literal>
            </div>
            <asp:HyperLink ID="lnkReturn" runat="server" NavigateUrl="Payment.aspx" CssClass="btn btn-primary btn-home">Return to Payment Portal</asp:HyperLink>
        </div>
    </div>
</asp:Content>
