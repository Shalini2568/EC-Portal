<%@ Page Title="" Language="C#" MasterPageFile="~/emaster.Master" AutoEventWireup="true" CodeBehind="Payment.aspx.cs" Inherits="ecportal.Payment" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/bootstrap/5.3.3/css/bootstrap.min.css" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.2/css/all.min.css" />
    <link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Poppins:wght@300;400;500;600;700&display=swap" />
    <style>
        :root {
            --primary: #2563eb;
            --primary-light: #eff6ff;
            --success: #059669;
            --success-light: #ecfdf5;
            --info: #0284c7;
            --info-light: #f0f9ff;
            --warning: #d97706;
            --danger: #dc2626;
            --text-main: #1e293b;
            --text-muted: #64748b;
            --bg-body: #f8fafc;
            --card-bg: #ffffff;
            --card-border: #e2e8f0;
            --card-shadow: 0 4px 6px -1px rgb(0 0 0 / 0.1), 0 2px 4px -2px rgb(0 0 0 / 0.1);
            --card-shadow-hover: 0 10px 15px -3px rgb(0 0 0 / 0.1), 0 4px 6px -4px rgb(0 0 0 / 0.1);
        }

        .payment-wrapper { padding: 1rem 0.5rem; max-width: 800px; margin: 0 auto; }

        /* Header Styling */
        .page-header { text-align: center; margin-bottom: 1.5rem; position: relative; }
        .page-header h1 { font-family: 'Poppins'; font-weight: 700; font-size: 1.4rem; color: var(--text-main); border-bottom: 3px solid var(--primary); display: inline-block; padding-bottom: 4px; border-radius: 2px; }

        /* Card System */
        .premium-card { background: var(--card-bg); border: 1px solid var(--card-border); border-radius: 12px; box-shadow: var(--card-shadow); margin-bottom: 1rem; overflow: hidden; transition: box-shadow 0.2s; }
        .premium-card:hover { box-shadow: var(--card-shadow-hover); }
        .card-header-gradient { background: #fdfdfd; padding: 0.75rem 1rem; border-bottom: 1px solid var(--card-border); display: flex; align-items: center; }
        .card-header-gradient h5 { margin: 0; font-weight: 600; font-size: 0.9rem; color: var(--text-main); }
        .card-header-gradient i { font-size: 1rem; color: var(--primary); margin-right: 0.5rem; }

        /* Customer Data Rows */
        .data-grid { display: grid; grid-template-columns: repeat(3, 1fr); gap: 0.75rem; padding: 1rem; }
        .data-item { display: flex; flex-direction: column; }
        .data-item.full-mobile { grid-column: span 3; border-bottom: 1px solid var(--card-border); padding-bottom: 0.5rem; margin-bottom: 0.25rem; }
        .data-label { font-size: 0.7rem; font-weight: 600; color: var(--text-muted); text-transform: uppercase; letter-spacing: 0.5px; margin-bottom: 0.1rem; }
        .data-value { font-weight: 600; color: var(--text-main); font-size: 0.85rem; }

        @media (min-width: 768px) {
            .data-grid { grid-template-columns: repeat(4, 1fr); padding: 1.25rem; }
            .data-item.full-mobile { grid-column: span 1; border-bottom: none; padding-bottom: 0; margin-bottom: 0; }
            .page-header h1 { font-size: 1.8rem; }
            .payment-wrapper { padding: 2rem 1rem; }
        }

        /* Outstanding Widgets */
        .os-row { display: grid; grid-template-columns: 1fr; gap: 0.75rem; margin-bottom: 1rem; }
        @media (min-width: 768px) { .os-row { grid-template-columns: 1fr 1fr; } }
        
        .os-widget { padding: 1rem; border-radius: 12px; position: relative; display: flex; align-items: center; justify-content: space-between; box-shadow: var(--card-shadow); border: 1px solid rgba(0,0,0,0.05); }
        .os-widget.water { background: linear-gradient(135deg, #0ea5e9, #0284c7); color: white; }
        .os-widget.cmo { background: linear-gradient(135deg, #10b981, #059669); color: white; }
        
        .os-info .label { font-size: 0.7rem; font-weight: 500; text-transform: uppercase; opacity: 0.9; display: block; margin-bottom: 2px; }
        .os-info .value { font-size: 1.4rem; font-weight: 700; line-height: 1.1; }
        .os-icon { font-size: 2rem; opacity: 0.2; }

        /* Payment Form Styling */
        .form-group-premium { margin-bottom: 1rem; }
        .form-label-premium { display: block; font-weight: 500; font-size: 0.85rem; color: var(--text-main); margin-bottom: 0.25rem; }
        .input-icon-group { position: relative; }
        .input-icon-group i { position: absolute; left: 0.75rem; top: 50%; transform: translateY(-50%); color: var(--text-muted); font-size: 0.9rem; }
        .form-control-premium { 
            width: 100%; 
            padding: 0.5rem 0.75rem 0.5rem 2rem; 
            border: 2px solid var(--card-border); 
            border-radius: 10px; 
            font-size: 1rem; 
            font-weight: 600; 
            transition: all 0.2s; 
            background: #fcfcfc;
        }
        .form-control-premium:focus { border-color: var(--primary); outline: none; box-shadow: 0 0 0 3px rgba(37, 99, 235, 0.1); background: #fff; }

        /* Amount Badge */
        .total-container { background: var(--primary-light); border: 2px dashed var(--primary); padding: 1rem; border-radius: 12px; text-align: center; margin-bottom: 1.25rem; }
        .total-label { font-size: 0.75rem; font-weight: 600; color: var(--primary); text-transform: uppercase; margin-bottom: 0.25rem; display: block; }
        .total-amount-display { font-size: 1.75rem; font-weight: 800; color: var(--primary); }

        /* Action Button */
        .btn-pay-premium { background: var(--primary); color: white; border: none; padding: 0.6rem 2.5rem; font-weight: 600; font-size: 0.95rem; border-radius: 8px; width: auto; text-transform: uppercase; letter-spacing: 0.5px; transition: all 0.3s; box-shadow: 0 4px 10px 0 rgba(37, 99, 235, 0.2); cursor: pointer; display: inline-block; }
        .btn-pay-premium:hover { background: var(--primary-light); color: var(--primary); box-shadow: 0 6px 15px rgba(37, 99, 235, 0.15); transform: translateY(-1px); }
        .btn-pay-premium.btn-warning { background: #f59e0b; color: white; border: none; }
        .btn-pay-premium.btn-warning:hover { background: #d97706; color: white; }
        .action-footer { text-align: center; }

        /* Message Styles */
        .msg-alert { border-radius: 12px; padding: 1rem; font-weight: 500; font-size: 0.95rem; }
        .text-danger { color: var(--danger) !important; }
        .text-success { color: var(--success) !important; }
        .text-warning { color: var(--warning) !important; }

        /* Loading Animation */
        .loader-dots { display: inline-block; position: relative; width: 80px; height: 80px; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="payment-wrapper">
        <header class="page-header">
            <h1>Online Payment</h1>
        </header>

        <asp:Panel ID="pnlDetails" runat="server" Visible="false">
            <!-- Customer Details Card -->
            <div class="premium-card">
                <div class="card-header-gradient">
                    <i class="fas fa-user-shield"></i>
                    <h5>Customer Verification</h5>
                </div>
                <div class="data-grid">
                    <div class="data-item full-mobile">
                        <span class="data-label">Customer Name</span>
                        <span class="data-value"><asp:Literal ID="litCustomerName" runat="server"></asp:Literal></span>
                    </div>
                    <div class="data-item">
                        <span class="data-label">CPID</span>
                        <span class="data-value"><asp:Literal ID="litCPID" runat="server"></asp:Literal></span>
                    </div>
                    <div class="data-item">
                        <span class="data-label">Plot Number</span>
                        <span class="data-value"><asp:Literal ID="litPlotNo" runat="server"></asp:Literal></span>
                    </div>
                    <div class="data-item">
                        <span class="data-label">Zone</span>
                        <span class="data-value"><asp:Literal ID="litZone" runat="server"></asp:Literal></span>
                    </div>
                </div>
            </div>

            <!-- Outstanding Widgets -->
            <div class="os-row">
                <div class="os-widget water">
                    <div class="os-info">
                        <span class="label">Water Outstanding</span>
                        <div class="value">₹<asp:Literal ID="litWaterOS" runat="server" Text="0.00"></asp:Literal></div>
                    </div>
                    <i class="fas fa-faucet-drip os-icon"></i>
                </div>
                <div class="os-widget cmo">
                    <div class="os-info">
                        <span class="label">CM Outstanding</span>
                        <div class="value">₹<asp:Literal ID="litCMOOS" runat="server" Text="0.00"></asp:Literal></div>
                    </div>
                    <i class="fas fa-building-shield os-icon"></i>
                </div>
            </div>

            <!-- Payment Form -->
            <div class="premium-card">
                <div class="card-header-gradient">
                    <i class="fas fa-credit-card"></i>
                    <h5>Payment Amounts</h5>
                </div>
                <div class="p-4">
                    <div class="row g-3">
                        <div class="col-md-6">
                            <div class="form-group-premium">
                                <label class="form-label-premium">Water Payment (₹)</label>
                                <div class="input-icon-group">
                                    <i class="fas fa-droplet" style="color:var(--info);"></i>
                                    <asp:TextBox ID="txtWaterPay" runat="server" CssClass="form-control-premium" style="color: var(--info);" TextMode="Number" step="any" placeholder="0.00" onkeyup="calculateTotal()" onkeydown="return isNumberKey(event)"></asp:TextBox>
                                </div>
                                <div id="waterWarning" class="text-warning small mt-1 fw-bold" style="display:none;"></div>
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="form-group-premium">
                                <label class="form-label-premium">CM Payment (₹)</label>
                                <div class="input-icon-group">
                                    <i class="fas fa-leaf" style="color:var(--success);"></i>
                                    <asp:TextBox ID="txtCMOPay" runat="server" CssClass="form-control-premium" style="color: var(--success);" TextMode="Number" step="any" placeholder="0.00" onkeyup="calculateTotal()" onkeydown="return isNumberKey(event)"></asp:TextBox>
                                </div>
                                <div id="cmoWarning" class="text-warning small mt-1 fw-bold" style="display:none;"></div>
                            </div>
                        </div>
                    </div>

                    <div class="total-container">
                        <span class="total-label">Total Payable Amount</span>
                        <div class="total-amount-display">₹<span id="spnTotal">0.00</span></div>
                        <asp:HiddenField ID="hfTotal" runat="server" Value="0" />
                        <asp:HiddenField ID="hfAdvanceConfirmed" runat="server" Value="0" />
                    </div>

                    <div class="action-footer">
                        <asp:Button ID="btnPayNow" runat="server" Text="PROCEED TO PAY NOW" CssClass="btn-pay-premium" OnClick="btnPayNow_Click" OnClientClick="return validatePayment();" />
                    </div>
                </div>
            </div>
        </asp:Panel>

        <!-- Global Message Label (Always Visible) -->
        <asp:Label ID="lblMsg" runat="server" CssClass="mt-3 d-block text-center fw-bold mb-3"></asp:Label>
    </div>

    <script type="text/javascript">
        function isNumberKey(evt) {
            var charCode = (evt.which) ? evt.which : evt.keyCode;
            // Prevent 'e', '+', '-', '_'
            // 69: e, 107: +, 109: -, 187: +, 189: -, 190: . (dot should be allowed)
            if (charCode == 69 || charCode == 107 || charCode == 109 || charCode == 187 || charCode == 189) {
                return false;
            }
            return true;
        }

        function resetConfirmation() {
            var hf = document.getElementById('<%= hfAdvanceConfirmed.ClientID %>');
            var btn = document.getElementById('<%= btnPayNow.ClientID %>');
            var lblMsg = document.getElementById('<%= lblMsg.ClientID %>');
            
            if (hf && hf.value === "1") {
                hf.value = "0";
                if (btn) {
                    btn.value = "PROCEED TO PAY NOW";
                    btn.className = "btn-pay-premium";
                }
                if (lblMsg) lblMsg.innerText = "";
            }
        }

        function calculateTotal() {
            var txtWater = document.getElementById('<%= txtWaterPay.ClientID %>');
            if (!txtWater) return; // Panel is hidden

            resetConfirmation();
            var waterOS = parseFloat('<%= litWaterOS.Text %>') || 0;
            var cmoOS = parseFloat('<%= litCMOOS.Text %>') || 0;

            var waterPay = parseFloat(document.getElementById('<%= txtWaterPay.ClientID %>').value) || 0;
            var cmoPay = parseFloat(document.getElementById('<%= txtCMOPay.ClientID %>').value) || 0;

            // Warnings
            var waterWarning = document.getElementById('waterWarning');
            if (waterPay > 0 && waterPay > waterOS) {
                waterWarning.style.display = 'block';
                waterWarning.className = 'text-warning small mt-1 fw-bold';
                waterWarning.innerText = waterOS <= 0 ? "Note: This will be credited as an advance payment." : "Note: Amount exceeds outstanding (Advance Payment).";
            } else {
                waterWarning.style.display = 'none';
            }

            var cmoWarning = document.getElementById('cmoWarning');
            if (cmoPay > 0 && cmoPay > cmoOS) {
                cmoWarning.style.display = 'block';
                cmoWarning.className = 'text-warning small mt-1 fw-bold';
                cmoWarning.innerText = cmoOS <= 0 ? "Note: This will be credited as an advance payment." : "Note: Amount exceeds outstanding (Advance Payment).";
            } else {
                cmoWarning.style.display = 'none';
            }

            var total = waterPay + cmoPay;
            document.getElementById('spnTotal').innerText = total.toLocaleString('en-IN', { minimumFractionDigits: 2 });
            document.getElementById('<%= hfTotal.ClientID %>').value = total.toFixed(2);
        }

        function validatePayment() {
            var lblMsg = document.getElementById('<%= lblMsg.ClientID %>');
            var hf = document.getElementById('<%= hfAdvanceConfirmed.ClientID %>');
            var btn = document.getElementById('<%= btnPayNow.ClientID %>');
            
            var waterOS = parseFloat('<%= litWaterOS.Text %>') || 0;
            var cmoOS = parseFloat('<%= litCMOOS.Text %>') || 0;

            var waterPay = parseFloat(document.getElementById('<%= txtWaterPay.ClientID %>').value) || 0;
            var cmoPay = parseFloat(document.getElementById('<%= txtCMOPay.ClientID %>').value) || 0;

            // Clear previous error message
            lblMsg.innerText = "";

            if (waterPay < 0 || cmoPay < 0) {
                lblMsg.innerText = "Payment amount cannot be negative.";
                lblMsg.className = "mt-3 d-block text-center fw-bold text-danger mb-3";
                return false;
            }

            if (waterPay === 0 && cmoPay === 0) {
                lblMsg.innerText = "Please enter a payment amount for at least one service.";
                lblMsg.className = "mt-3 d-block text-center fw-bold text-danger mb-3";
                return false;
            }

            // ADVANCE PAYMENT LOGIC (Label-based confirmation)
            var isAdvance = (waterPay > waterOS) || (cmoPay > cmoOS);
            if (isAdvance && hf.value !== "1") {
                lblMsg.innerHTML = "<i class='fas fa-info-circle me-1'></i> Amount exceeds outstanding. Click button again to confirm <b>Advance Payment</b>.";
                lblMsg.className = "mt-3 d-block text-center fw-bold text-warning mb-3";
                
                hf.value = "1";
                btn.value = "CONFIRM ADVANCE PAYMENT";
                btn.className = "btn-pay-premium btn-warning";
                
                // Scroll to message to ensure visibility
                lblMsg.scrollIntoView({ behavior: 'smooth', block: 'center' });
                return false;
            }

            return true;
        }

        // Initialize total on load
        window.addEventListener('load', calculateTotal);
    </script>
</asp:Content>


