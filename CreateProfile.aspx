<%@ Page Title="" Language="C#" MasterPageFile="~/emaster.Master" AutoEventWireup="true" CodeFile="CreateProfile.aspx.cs" Inherits="ecportal.CreateUserProfile" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .profile-container {
            max-width: 800px;
            margin: 0 auto;
            padding: 20px;
        }
        .form-section {
            margin-bottom: 30px;
        }
        .form-label {
            display: block;
            font-weight: 700;
            color: var(--primary-green);
            margin-bottom: 8px;
            text-transform: uppercase;
            font-size: 0.85rem;
            letter-spacing: 1px;
        }
        .form-control-custom {
            width: 100%;
            padding: 12px 18px;
            border-radius: 12px;
            border: 2px solid #eef2f1;
            background: #fff;
            font-size: 1rem;
            transition: all 0.3s ease;
            outline: none;
        }
        .form-control-custom:focus {
            border-color: var(--primary-green);
            box-shadow: 0 0 0 4px rgba(94, 139, 26, 0.1);
        }
        .upload-area {
            border: 2px dashed var(--secondary-blue);
            padding: 30px;
            text-align: center;
            border-radius: 15px;
            cursor: pointer;
            transition: all 0.3s ease;
            background: rgba(164, 209, 240, 0.05);
        }
        .upload-area:hover {
            border-color: var(--primary-green);
            background: rgba(94, 139, 26, 0.05);
        }
        .profile-preview {
            width: 120px;
            height: 120px;
            border-radius: 50%;
            background: #eee;
            margin: 0 auto 15px;
            display: flex;
            align-items: center;
            justify-content: center;
            overflow: hidden;
            border: 3px solid var(--white);
            box-shadow: 0 5px 15px rgba(0,0,0,0.1);
        }
        .profile-preview img {
            width: 100%;
            height: 100%;
            object-fit: cover;
        }
        .form-header {
            text-align: center;
            margin-bottom: 40px;
        }
        .error-message {
            font-size: 0.8rem;
            margin-top: 5px;
            display: block;
        }

        /* Password Checklist Styles */
        .password-checklist {
            background: rgba(0, 0, 0, 0.02);
            padding: 15px;
            border-radius: 12px;
            margin-top: 10px;
            border: 1px solid #eee;
        }

        .checklist-item {
            display: flex;
            align-items: center;
            gap: 10px;
            font-size: 0.85rem;
            color: #888;
            margin-bottom: 8px;
            transition: all 0.3s ease;
        }

        .checklist-item:last-child {
            margin-bottom: 0;
        }

        .checklist-item.valid {
            color: var(--primary-green);
            font-weight: 600;
        }

        .check-icon {
            width: 18px;
            height: 18px;
            display: flex;
            align-items: center;
            justify-content: center;
            border-radius: 50%;
            border: 1.5px solid #ccc;
            transition: all 0.3s ease;
        }

        .valid .check-icon {
            background-color: var(--primary-green);
            border-color: var(--primary-green);
            color: white;
        }

        .check-icon svg {
            width: 12px;
            height: 12px;
            display: none;
        }

        .valid .check-icon svg {
            display: block;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="profile-container">
        <div class="form-header">
            <h1 class="display-title">Create Your Profile</h1>
            <p class="lead-text">Complete your information to access personalized citizen services.</p>
        </div>

        <div class="invoice-card">
            <div class="custom-row">
                <!-- Username -->
                <div class="custom-col-12">
                    <div class="form-section">
                        <label class="form-label">Username</label>
                        <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control-custom" placeholder="Choose a unique username"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvUsername" runat="server" ControlToValidate="txtUsername" 
                            ErrorMessage="Username is required" ForeColor="#cc0000" Display="Dynamic" CssClass="error-message" SetFocusOnError="True" EnableClientScript="false"></asp:RequiredFieldValidator>
                    </div>
                </div>

                <!-- Password -->
                <div class="custom-col-12">
                    <div class="form-section">
                        <label class="form-label">Password</label>
                        <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control-custom" placeholder="Create a strong password" TextMode="Password"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword" 
                            ErrorMessage="Password is required" ForeColor="#cc0000" Display="Dynamic" CssClass="error-message" SetFocusOnError="True" EnableClientScript="false"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="revPassword" runat="server" ControlToValidate="txtPassword"
                            ValidationExpression="^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$"
                            ErrorMessage="Please fulfill all password requirements below." 
                            ForeColor="#cc0000" Display="Dynamic" CssClass="error-message" SetFocusOnError="True" EnableClientScript="false"></asp:RegularExpressionValidator>

                        <!-- Password Checklist UI -->
                        <div class="password-checklist">
                            <div id="check-length" class="checklist-item">
                                <div class="check-icon"><svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"><polyline points="20 6 9 17 4 12"></polyline></svg></div>
                                <span>At least 8 characters</span>
                            </div>
                            <div id="check-upper" class="checklist-item">
                                <div class="check-icon"><svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"><polyline points="20 6 9 17 4 12"></polyline></svg></div>
                                <span>One uppercase letter (A-Z)</span>
                            </div>
                            <div id="check-lower" class="checklist-item">
                                <div class="check-icon"><svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"><polyline points="20 6 9 17 4 12"></polyline></svg></div>
                                <span>One lowercase letter (a-z)</span>
                            </div>
                            <div id="check-number" class="checklist-item">
                                <div class="check-icon"><svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"><polyline points="20 6 9 17 4 12"></polyline></svg></div>
                                <span>One number (0-9)</span>
                            </div>
                            <div id="check-special" class="checklist-item">
                                <div class="check-icon"><svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"><polyline points="20 6 9 17 4 12"></polyline></svg></div>
                                <span>One special character (@$!%*?&)</span>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="custom-col-12 text-center" style="margin-top: 20px;">
                    <asp:Button ID="btnSubmit" runat="server" Text="Create Profile" CssClass="btn-primary-custom" OnClick="btnSubmit_Click" />
                    <div style="margin-top: 15px;">
                        <a href="landing.aspx" style="color: #666; text-decoration: none; font-size: 0.9rem;">Cancel and Go Back</a>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        function previewImage(input) {
            if (input.files && input.files[0]) {
                var reader = new FileReader();
                reader.onload = function (e) {
                    var preview = document.getElementById('previewContainer');
                    preview.innerHTML = '<img src="' + e.target.result + '" alt="Preview" />';
                }
                reader.readAsDataURL(input.files[0]);
            }
        }

        // Real-time Password Validation Logic
        document.addEventListener('DOMContentLoaded', function () {
            const passwordInput = document.getElementById('<%= txtPassword.ClientID %>');
            const checks = {
                length: document.getElementById('check-length'),
                upper: document.getElementById('check-upper'),
                lower: document.getElementById('check-lower'),
                number: document.getElementById('check-number'),
                special: document.getElementById('check-special')
            };

            passwordInput.addEventListener('input', function () {
                const val = this.value;

                // Validate length
                updateState(checks.length, val.length >= 8);
                // Validate uppercase
                updateState(checks.upper, /[A-Z]/.test(val));
                // Validate lowercase
                updateState(checks.lower, /[a-z]/.test(val));
                // Validate number
                updateState(checks.number, /\d/.test(val));
                // Validate special char
                updateState(checks.special, /[@$!%*?&]/.test(val));
            });

            function updateState(element, isValid) {
                if (isValid) {
                    element.classList.add('valid');
                } else {
                    element.classList.remove('valid');
                }
            }
        });
    </script>
</asp:Content>
