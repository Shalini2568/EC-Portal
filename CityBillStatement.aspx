<%@ Page Title="City Maintenance Statement" Language="C#" MasterPageFile="~/emaster.Master" AutoEventWireup="true"
    CodeBehind="CityBillStatement.aspx.cs" Inherits="ecportal.CityBillStatement" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
        <!-- Inline styles moved to maintain consistency -->
    </asp:Content>

    <asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
        <style>
            .billing-container {
                max-width: 950px;
                margin: 40px auto;
                background: #ffffff;
                padding: 40px;
                border-radius: 18px;
                box-shadow: 0 8px 25px rgba(0, 0, 0, 0.08);
            }

            .billing-title {
                text-align: center;
                font-size: 30px;
                font-weight: bold;
                color: #1f3c4d;
                margin-bottom: 5px;
            }

            .billing-subtitle {
                text-align: center;
                color: #6c757d;
                margin-bottom: 35px;
            }

            .info-section {
                display: flex;
                justify-content: space-between;
                margin-bottom: 30px;
            }

            .info-box {
                width: 48%;
                line-height: 28px;
            }

            .info-box strong {
                color: #2f5d50;
            }

            .statement-table {
                width: 100%;
                border-collapse: collapse;
                margin-top: 20px;
            }

            .statement-table th {
                background-color: #2f5d50;
                color: white;
                padding: 12px;
                text-align: left;
            }

            .statement-table td {
                padding: 12px;
                border-bottom: 1px solid #e0e0e0;
            }

            .statement-table tr:hover {
                background-color: #f1f9f6;
            }

            .summary-section {
                text-align: right;
                margin-top: 25px;
                font-size: 18px;
            }

            .summary-section strong {
                color: #2f5d50;
                font-size: 20px;
            }

            .pay-btn {
                display: block;
                width: 220px;
                margin: 35px auto 0;
                padding: 12px;
                background-color: #2f5d50;
                color: white;
                border: none;
                border-radius: 30px;
                font-size: 16px;
                cursor: pointer;
                transition: 0.3s;
            }

            .pay-btn:hover {
                background-color: #24473d;
            }

            @media (max-width: 600px) {
                .billing-container {
                    padding: 20px;
                    margin: 20px auto;
                }
                .info-section {
                    flex-direction: column;
                    gap: 15px;
                }
                .info-box {
                    width: 100%;
                }
            }
        </style>

        <div class="billing-container">
            <div class="billing-title">
                City Maintenance Billing Statement
            </div>
            <div class="billing-subtitle">
                Esteemed Citizen's Monthly Maintenance Summary
            </div>

            <div class="info-section">
                <div class="info-box">
                    <strong>Resident Name:</strong>
                    <asp:Label ID="lblName" runat="server" Text="Shalini M"></asp:Label> <br />
                    <strong>Flat No:</strong>
                    <asp:Label ID="lblFlat" runat="server" Text="B-203"></asp:Label> <br />
                    <strong>Billing Month:</strong>
                    <asp:Label ID="lblMonth" runat="server" Text="February 2026"></asp:Label>
                </div>
                <div class="info-box">
                    <strong>Statement No:</strong>
                    <asp:Label ID="lblStatementNo" runat="server" Text="CM-2001"></asp:Label> <br />
                    <strong>Date Issued:</strong>
                    <asp:Label ID="lblDateIssued" runat="server" Text='<%# DateTime.Now.ToString("dd MMM yyyy") %>'>
                    </asp:Label> <br />
                    <strong>Due Date:</strong>
                    <asp:Label ID="lblDueDate" runat="server" Text="10 March 2026"></asp:Label>
                </div>
            </div>

            <div class="table-responsive">
                <table class="statement-table">
                    <thead>
                        <tr>
                            <th>Description</th>
                            <th>Amount (₹)</th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr>
                            <td>security services </td>
                            <td> 1000</td>
                        </tr>
                        <tr>
                            <td>Cleaning and Housekeeping</td>
                            <td>500</td>
                        </tr>
                        <tr>
                            <td>Lift Maintenance</td>
                            <td>300</td>
                        </tr>
                        <tr>
                            <td>Common Area Electricity </td>
                            <td>300</td>
                        </tr>
                        <tr>
                            <td>Garden Area Electricity </td>
                            <td>200</td>
                        </tr>
                        <tr>
                            <td>Garden Maintenance</td>
                            <td> 200</td>
                        </tr>
                    </tbody>
                </table>
            </div>
            <div class="summary-section">
                Subtotal:₹2400<br />
                GST(18%):₹432<br />
                <strong>Total Payable: ₹2832</strong>
            </div>
            <asp:Button ID="btnPayNow" runat="server" Text="Pay Maintenance" CssClass="pay-btn" />
            </div>
    </asp:Content>