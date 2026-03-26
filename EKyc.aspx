<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EKyc.aspx.cs" Inherits="ECS_KYC.EKyc" %>

    <!DOCTYPE html>
    <html xmlns="http://www.w3.org/1999/xhtml">

    <head runat="server">
        <meta name="viewport" content="width=device-width, initial-scale=1.0" />
        <title>ECS KYC – Grid Style</title>
        <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.1/font/bootstrap-icons.css" />
        <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
        <link href="static/Ekyc.css" rel="stylesheet" />


    </head>

    <body>
        <form runat="server" enctype="multipart/form-data">
            <!-- Hidden fields to pass nominee data to server-side code -->
            <asp:HiddenField ID="nomineeName" runat="server" />
            <asp:HiddenField ID="nomineeTitle" runat="server" />
            <asp:HiddenField ID="nomineeRelationship" runat="server" />
            <asp:HiddenField ID="nomineeContact" runat="server" />
            <asp:HiddenField ID="nomineeWhatsapp" runat="server" />
            <asp:HiddenField ID="nomineeEmail" runat="server" />
            <asp:HiddenField ID="nomineeAltEmail" runat="server" />
            <asp:HiddenField ID="nomineeCity" runat="server" />
            <asp:HiddenField ID="nomineeWater" runat="server" />
            <asp:HiddenField ID="nomineeGeneral" runat="server" />
            <asp:HiddenField ID="nomineeID" runat="server" />

            <!-- Hidden fields to pass owner data to server-side code -->
            <asp:HiddenField ID="ownerName" runat="server" />
            <asp:HiddenField ID="ownerTitle" runat="server" />
            <asp:HiddenField ID="ownerRelationship" runat="server" />
            <asp:HiddenField ID="ownerContact" runat="server" />
            <asp:HiddenField ID="ownerWhatsapp" runat="server" />
            <asp:HiddenField ID="ownerEmail" runat="server" />
            <asp:HiddenField ID="ownerAltEmail" runat="server" />
            <asp:HiddenField ID="ownerCity" runat="server" />
            <asp:HiddenField ID="ownerWater" runat="server" />
            <asp:HiddenField ID="ownerGeneral" runat="server" />
            <asp:HiddenField ID="ownerID" runat="server" />

            <!-- Hidden fields to pass staff data to server-side code -->
            <asp:HiddenField ID="staffName" runat="server" />
            <asp:HiddenField ID="staffTitle" runat="server" />
            <asp:HiddenField ID="staffRole" runat="server" />
            <asp:HiddenField ID="staffContact" runat="server" />
            <asp:HiddenField ID="staffWhatsapp" runat="server" />
            <asp:HiddenField ID="staffEmail" runat="server" />
            <asp:HiddenField ID="staffCity" runat="server" />
            <asp:HiddenField ID="staffWater" runat="server" />
            <asp:HiddenField ID="staffGeneral" runat="server" />
            <asp:HiddenField ID="staffStaffID" runat="server" />


            <!-- ================= HEADER ================= -->
            <style>
                .page-header {
                    display: flex;
                    justify-content: space-between;
                    align-items: center;
                    padding: 10px 30px;
                    background: #fff;
                    box-shadow: 0 2px 10px rgba(0,0,0,0.1);
                    margin-bottom: 20px;
                }
                .header-left {
                    display: flex;
                    align-items: center;
                }
                .header-text {
                    font-size: 1.2rem;
                    font-weight: 700;
                    color: #1e40af;
                    margin-left: 15px;
                }
                .profile-section {
                    display: flex;
                    align-items: center;
                    gap: 15px;
                }
                .owner-name-header {
                    font-weight: 600;
                    color: #475569;
                    font-size: 0.95rem;
                }
                .profile-img-header {
                    width: 45px;
                    height: 45px;
                    border-radius: 50%;
                    object-fit: cover;
                    border: 2px solid #e2e8f0;
                }
                @media (max-width: 768px) {
                    .profile-section { display: none; }
                    .header-text { font-size: 1rem; }
                }
            </style>
            <div class="page-header text-center">
                <div class="header-left">
                    <img src="Static/images/ambylogo.png" style="height: 50px;" />
                    <div class="header-text">MEMBER KYC / COMMUNICATION SETUP</div>
                </div>
            </div>
            <input type="hidden" id="hdnCPID" value='<%= ViewState["CPID"] %>' />

            <div class="container container-box">


                <!-- ================= MAIN TOP ROW ================= -->
                <div class="data-card">
                    <div class="section-title">MAIN DETAILS</div>
                    <div class="table-responsive">
                        <table class="grid-table" id="mainDetailsTable">
                            <thead>
                                <tr>
                                    <th>CPID</th>
                                    <th>Registered Name</th>
                                    <th>Address</th>
                                    <th>Zone</th>
                                    <th>Plot No / Villa No</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptMain" runat="server">
                                    <ItemTemplate>
                                        <tr>
                                            <td>
                                                <%# Eval("CPID") %>
                                            </td>
                                            <td>
                                                <%# Eval("Name") %>
                                            </td>
                                            <td>
                                                <%# Eval("FullAddress") %>
                                            </td>
                                            <td>
                                                <%# Eval("Zone") %>
                                            </td>
                                            <td>
                                                <%# Eval("PlotNo") %>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                    </div>
                </div>

            </div>
            <!-- ================= OWNER GRID ================= -->
            <div class="data-card">
                <div class="section-title">
                    <i class="bi bi-person-plus-fill me-2"></i>OWNER DETAILS
                </div>

                <div class="scrollable-grid">
                    <table class="grid-table" id="ownerTable">
                        <thead>
                            <tr>
                                <th style="width: 50px">Title</th>
                                <th style="width: 150px">Name</th>
                                <th style="width: 100px">Relationship</th>
                                <th style="width: 250px">Contact Number</th>
                                <th style="width: 200px">Whatsapp No</th>
                                <th style="width: 250px">Email ID</th>
                                <th style="width: 150px">Alt. Email</th>
                                <th style="width: 80px">City Maintenance Invoice & Payment Receipts</th>
                                <th style="width: 80px">Water Invoice & Payment Receipts </th>
                                <th style="width: 80px">General Communications</th>
                                <th style="width: 80px">#</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptOwners" runat="server">
                                <ItemTemplate>
                                    <tr id="ownerRow" runat="server">
                                        <td style="display: none;">
                                            <asp:HiddenField ID="hdnOwnerID" runat="server"
                                                Value='<%# Eval("OwnerID") %>' />
                                        </td>
                                        <%--<td>
                                            <div class="d-flex flex-column gap-2">
                                                <button type="button" class="btn-owner" onclick="addOwnerRow(this)">
                                                    <i class="bi bi-plus-circle"></i> ADD
                                                </button>
                                                <button type="button" class="btn-cancel ms-1"
                                                    onclick="cancelOwnerRow(this)" id="btnCancelOwner" runat="server">
                                                    <i class="bi bi-x-circle"></i> CANCEL
                                                </button>
                                            </div>
                                            </td>--%>


                                            <td>
                                                <asp:DropDownList ID="ddlTitle" runat="server"
                                                    SelectedValue='<%# Eval("Title") %>'>
                                                    <asp:ListItem Text="Mr" Value="Mr" />
                                                    <asp:ListItem Text="Ms" Value="Ms" />
                                                    <asp:ListItem Text="Mrs" Value="Mrs" />
                                                    <asp:ListItem Text="Dr" Value="Dr" />
                                                </asp:DropDownList>
                                            </td>


                                            <td>
                                                <asp:TextBox ID="txtOwnerName" runat="server" Text='<%# Eval("Name") %>'
                                                    name="ownerName" CssClass="form-control" ReadOnly="true" />
                                            </td>


                                            <td>
                                                <asp:TextBox ID="txtRelationship" runat="server"
                                                    Text='<%# Eval("Relationship") %>' name="ownerRelationship"
                                                    ReadOnly="true" />
                                            </td>


                                            <td class="contact-cell">
                                                <asp:TextBox ID="txtOwnerContact" runat="server"
                                                    Text='<%# Eval("PMobile") %>' CssClass="contact-input sync-contact"
                                                    name="ownerContact" />


                                                <div class="otp-row">
                                                    <asp:Button ID="btnSendOTP" runat="server" Text="Send OTP"
                                                        CssClass="btn btn-primary btn-sm otp-btn"
                                                        OnClick="btnSendOTP_Click" />

                                                    <div class="otp-group" id="otpGroup<%# Container.ItemIndex %>"
                                                        style="display: none;">
                                                        <asp:TextBox ID="txtOTP" runat="server"
                                                            CssClass="form-control otp-input-group"
                                                            placeholder="Enter OTP"></asp:TextBox>
                                                        <asp:Button ID="btnVerifyOTP" runat="server" Text="Verify"
                                                            CssClass="btn btn-success btn-sm otp-verify-btn"
                                                            OnClick="btnVerifyOTP_Click" />
                                                    </div>

                                                    <asp:Label ID="lblOTPStatus" runat="server" CssClass="otp-status"
                                                        Text=""></asp:Label>
                                                </div>
                                            </td>

                                            <td class="whatsapp-cell">
                                                <asp:TextBox ID="txtWhatsapp" runat="server"
                                                    Text='<%# Eval("Whatsapp") %>'
                                                    CssClass="whatsapp-input sync-whatsapp" name="ownerWhatsapp" />
                                                <div class="same-contact"
                                                    style="display: flex; align-items: center; gap: 8px; margin-top: 6px;">
                                                    <label class="switch" style="margin: 0;">
                                                        <input type="checkbox" class="same-checkbox"
                                                            onclick="syncContact(this)" />
                                                        <span class="slider"></span>
                                                    </label>
                                                    <label style="margin: 0; cursor: pointer;">Same as Contact</label>
                                                </div>
                                            </td>


                                            <td class="email-cell">
                                                <asp:TextBox ID="txtEmail" runat="server" Text='<%# Eval("PEmail") %>'
                                                    TextMode="Email" name="ownerEmail" CssClass="form-control" />

                                                <div class="otp-row mt-1">
                                                    <asp:Button ID="btnSendEmailOTP" runat="server" Text="Send OTP"
                                                        CssClass="btn btn-primary btn-sm otp-btn"
                                                        OnClick="btnSendEmailOTP_Click" />

                                                    <div class="otp-group" id="emailOtpGroup<%# Container.ItemIndex %>"
                                                        style="display: none;">
                                                        <asp:TextBox ID="txtEmailOTP" runat="server"
                                                            CssClass="form-control otp-input-group"
                                                            placeholder="Enter OTP"></asp:TextBox>
                                                        <asp:Button ID="btnVerifyEmailOTP" runat="server" Text="Verify"
                                                            CssClass="btn btn-success btn-sm otp-verify-btn"
                                                            OnClick="btnVerifyEmailOTP_Click" />
                                                    </div>

                                                    <asp:Label ID="lblEmailOTPStatus" runat="server"
                                                        CssClass="otp-status" Text=""></asp:Label>
                                                </div>
                                            </td>


                                            <td>
                                                <asp:TextBox ID="txtAltEmail" runat="server"
                                                    Text='<%# Eval("CEmail") %>' TextMode="Email"
                                                    name="ownerAltEmail" />
                                            </td>

                                            <td class="text-center">
                                                <label class="switch" style="display: flex; justify-content: center;">
                                                    <asp:CheckBox ID="chkCity" runat="server"
                                                        Checked='<%# Eval("IsCity") %>' />
                                                    <span class="slider"></span>
                                                </label>
                                            </td>

                                            <td class="text-center">
                                                <label class="switch" style="display: flex; justify-content: center;">
                                                    <asp:CheckBox ID="chkWater" runat="server"
                                                        Checked='<%# Eval("IsWater") %>' />
                                                    <span class="slider"></span>
                                                </label>
                                            </td>


                                            <td class="text-center">
                                                <label class="switch" style="display: flex; justify-content: center;">
                                                    <asp:CheckBox ID="chkGeneral" runat="server"
                                                        Checked='<%# Eval("IsGeneral") %>' />
                                                    <span class="slider"></span>
                                                </label>
                                            </td>

                                            <td>
                                                <div class="submit-container">
                                                    <span class="verification-status"
                                                        style="display: none; color: green; margin-right: 5px;">
                                                        <i class="bi bi-check-circle-fill"></i>
                                                    </span>
                                                    <button type="button" class="btn-owner"
                                                        onclick="submitOwnerRow(this)"
                                                        style="padding: 4px 8px; font-size: 11px;">
                                                        <i class="bi bi-check-circle"></i> SUBMIT
                                                    </button>
                                                </div>
                                            </td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>

                    </table>
                </div>
            </div>


            <div class="data-card mb-4">
                <div class="d-flex justify-content-between align-items-center mb-2 flex-wrap gap-2 responsive-header">
                    <div class="section-title mb-0"><i class="bi bi-person-vcard-fill me-2"></i>EC Card Holder</div>
                    <div class="header-actions">
                        <button type="button" class="btn-owner" data-bs-toggle="modal"
                            data-bs-target="#cifDocumentModal">
                            <i class="bi bi-file-earmark-text-fill me-1"></i> CIF Document
                        </button>
                    </div>
                </div>
                <div class="scrollable-grid">
                    <table class="grid-table" id="nomineeTable">
                        <thead>
                            <tr>
                                <th style="width: 100px">Action</th>
                                <th style="width: 50px">Title</th>
                                <th style="width: 150px">Name</th>
                                <th style="width: 100px">Relationship</th>
                                <th style="width: 150px">Contact No</th>
                                <th style="width: 150px">Whatsapp No</th>
                                <th style="width: 200px">Email ID</th>
                                <th style="width: 150px">Alt. Email</th>
                                <th style="width: 80px">City Maintenance Invoice & Payment Receipts</th>
                                <th style="width: 80px">Water Invoice & Payment Receipts</th>
                                <th style="width: 80px">General Communications</th>
                                <th style="width: 80px">#</th>
                            </tr>
                        </thead>

                        <tbody>
                            <asp:Repeater ID="rptNominees" runat="server">
                                <ItemTemplate>
                                    <tr>
                                        <td style="display: none;">
                                            <asp:HiddenField ID="hdnNomID" runat="server"
                                                Value='<%# Eval("NomID") %>' />
                                        </td>

                                        <td>
                                            <div class="d-flex flex-column gap-2">
                                                <button type="button" class="btn-owner" data-bs-toggle="modal"
                                                    data-bs-target="#editNomineeModal"
                                                    onclick="prefillEditNomineeModal(this)">
                                                    Modify
                                                </button>
                                                <button type="button" class="btn-cancel ms-1"
                                                    onclick="submitDeleteNominee(this)">
                                                    <i class="bi bi-trash3-fill me-1"></i>Delete Request
                                                </button>
                                            </div>
                                        </td>


                                        <td>
                                            <span>
                                                <%# Eval("Title") %>
                                            </span>
                                        </td>

                                        <td>
                                            <span>
                                                <%# Eval("Name") %>
                                            </span>
                                        </td>

                                        <td>
                                            <span>
                                                <%# Eval("Relation") %>
                                            </span>
                                        </td>

                                        <td>
                                            <span>
                                                <%# Eval("Mobile") %>
                                            </span>
                                        </td>

                                        <td>
                                            <span>
                                                <%# Eval("Tel2", "{0}" ) ?? Eval("Mobile") %>
                                            </span>
                                        </td>

                                        <td>
                                            <span>
                                                <%# Eval("Email") %>
                                            </span>
                                        </td>

                                        <td>
                                            <span>
                                                <%# Eval("EmailAlt") %>
                                            </span>
                                        </td>


                                        <td class="text-center">
                                            <span>
                                                <%# Convert.ToBoolean(Eval("IsCity")) ? "Yes" : "No" %>
                                            </span>
                                        </td>


                                        <td class="text-center">
                                            <span>
                                                <%# Convert.ToBoolean(Eval("IsWater")) ? "Yes" : "No" %>
                                            </span>
                                        </td>


                                        <td class="text-center">
                                            <span>
                                                <%# Convert.ToBoolean(Eval("IsGeneral")) ? "Yes" : "No" %>
                                            </span>
                                        </td>
                                        <td>
                                            <button type="button" class="btn-owner" onclick="submitNomineeRow(this)">
                                                <i class="bi bi-check-circle"></i> Submit
                                            </button>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                </div>
            </div>


            <!-- ================= STAFF GRID ================= -->
            <div class="data-card">
                <div class="d-flex justify-content-between align-items-center mb-2 flex-wrap gap-2 responsive-header">
                    <div class="section-title mb-0"><i class="bi bi-people-fill me-2"></i>STAFF / INTERNAL CONTACTS
                    </div>
                </div>

                <div class="scrollable-grid">
                    <table class="grid-table" id="staffTable">
                        <thead>
                            <tr>
                                <th style="width: 100px">Action</th>
                                <th style="width: 50px">Title</th>
                                <th style="width: 150px">Name</th>
                                <th style="width: 120px">Role</th>
                                <th style="width: 150px">Contact No</th>
                                <th style="width: 150px">Whatsapp No</th>
                                <th style="width: 200px">Email ID</th>
                                <th style="width: 80px">City Maintenance Invoice & Payment Receipts</th>
                                <th style="width: 80px">Water Invoice & Payment Receipts</th>
                                <th style="width: 80px">General Communictions</th>
                                <th style="width: 80px">#</th>
                            </tr>
                        </thead>

                        <tbody>
                            <asp:Repeater ID="rptStaff" runat="server">
                                <ItemTemplate>
                                    <tr
                                        class='<%# Eval("StaffID") != null && Eval("StaffID").ToString() != "0" ? "existing-staff" : "" %>'>
                                        <td style="display: none;">
                                            <asp:HiddenField ID="hdnStaffID" runat="server"
                                                Value='<%# Eval("StaffID") %>' />
                                        </td>
                                        <td>
                                            <div class="d-flex flex-column gap-2">
                                                <button type="button" class="btn-owner" onclick="addStaffRow(this)">
                                                    <i class="bi bi-plus-circle"></i>ADD
                                                </button>
                                                <button type="button" class="btn-cancel ms-1"
                                                    onclick="cancelStaffRow(this)" id="btnCancelStaff" runat="server">
                                                    <i class="bi bi-x-circle"></i>CANCEL
                                                </button>
                                            </div>
                                        </td>


                                        <td>
                                            <asp:DropDownList ID="ddlStaffTitle" runat="server"
                                                SelectedValue='<%# Eval("Title") %>'>
                                                <asp:ListItem Text="Mr" Value="Mr" />
                                                <asp:ListItem Text="Ms" Value="Ms" />
                                                <asp:ListItem Text="Mrs" Value="Mrs" />
                                                <asp:ListItem Text="Dr" Value="Dr" />
                                            </asp:DropDownList>
                                        </td>

                                        <td>
                                            <asp:TextBox ID="txtStaffName" runat="server" Text='<%# Eval("Name") %>'
                                                name="staffName" />
                                        </td>

                                        <td>
                                            <asp:DropDownList ID="ddlStaffRole" runat="server"
                                                SelectedValue='<%# Eval("Role") %>'>
                                                <asp:ListItem Text="-- Select Role --" Value="" />
                                                <asp:ListItem Text="Caretaker" Value="Caretaker" />
                                                <asp:ListItem Text="Accountant" Value="Accountant" />
                                                <asp:ListItem Text="CFO" Value="CFO" />
                                                <asp:ListItem Text="Bungalow Manager" Value="Bungalow Manager" />
                                            </asp:DropDownList>
                                        </td>

                                        <td class="contact-cell">
                                            <asp:TextBox ID="txtStaffContact" runat="server"
                                                Text='<%# Eval("Contact") %>' CssClass="contact-input sync-contact"
                                                name="staffContact" />
                                        </td>

                                        <td class="whatsapp-cell">
                                            <asp:TextBox ID="txtStaffWhatsapp" runat="server"
                                                Text='<%# Eval("Whatsapp") %>' CssClass="whatsapp-input sync-whatsapp"
                                                name="staffWhatsapp" />
                                            <div class="same-contact"
                                                style="display: flex; align-items: center; gap: 8px; margin-top: 6px;">
                                                <label class="switch" style="margin: 0;">
                                                    <input type="checkbox" class="same-checkbox"
                                                        onclick="syncContact(this)" />
                                                    <span class="slider"></span>
                                                </label>
                                                <label style="margin: 0; cursor: pointer;">Same as Contact</label>
                                            </div>
                                        </td>

                                        <td>
                                            <asp:TextBox ID="txtStaffEmail" runat="server" Text='<%# Eval("Email") %>'
                                                TextMode="Email" name="staffEmail" />
                                        </td>

                                        <td class="text-center">
                                            <label class="switch" style="display: flex; justify-content: center;">
                                                <asp:CheckBox ID="chkStaffCity" runat="server"
                                                    Checked='<%# Eval("IsCity") %>' />
                                                <span class="slider"></span>
                                            </label>
                                        </td>

                                        <td class="text-center">
                                            <label class="switch" style="display: flex; justify-content: center;">
                                                <asp:CheckBox ID="chkStaffWater" runat="server"
                                                    Checked='<%# Eval("IsWater") %>' />
                                                <span class="slider"></span>
                                            </label>
                                        </td>

                                        <td class="text-center">
                                            <label class="switch" style="display: flex; justify-content: center;">
                                                <asp:CheckBox ID="chkStaffGeneral" runat="server"
                                                    Checked='<%# Eval("IsGeneral") %>' />
                                                <span class="slider"></span>
                                            </label>
                                        </td>

                                        <td>
                                            <button type="button" class="btn-owner"
                                                style="max-width:100%; white-space:normal; font-size:9px; padding:5px 5px;"
                                                onclick="submitStaffRow(this)">
                                                <i class="bi bi-check-circle"></i>SUBMIT
                                            </button>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                </div>
            </div>

            <!-- ================= FINAL SUBMIT ================= -->
            <div class="text-center mt-4">
                <asp:Button ID="btnFinalSubmit" runat="server" CssClass="btn-final px-4" Text="FINAL SUBMIT"
                    OnClick="btnFinalSubmit_Click" />
            </div>

            <!-- ===== EDIT NOMINEE MODAL ===== -->
            <div class="modal fade" id="editNomineeModal" tabindex="-1" aria-labelledby="editNomineeLabel"
                aria-hidden="true">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header bg-primary text-white">
                            <h5 class="modal-title" id="editNomineeLabel"><i
                                    class="bi bi-person-lines-fill me-2"></i>Edit Nominee Request</h5>
                            <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                        </div>
                        <div class="modal-body">
                            <div id="editNomineeForm">
                                <div class="row g-3">
                                    <div class="col-md-2">
                                        <label>Title</label>
                                        <select class="form-select" name="editNomineeTitle">
                                            <option>Mr</option>
                                            <option>Ms</option>
                                            <option>Dr</option>
                                            <option>Mrs</option>
                                        </select>
                                    </div>
                                    <div class="col-md-4">
                                        <label>Name</label>
                                        <input type="text" class="form-control" name="editNomineeName"
                                            placeholder="Enter Name" readonly />
                                    </div>
                                    <div class="col-md-3">
                                        <label>Relationship</label>
                                        <select class="form-select" name="editNomineeRelationship">
                                            <option>Spouse</option>
                                            <option>Co-Owner</option>
                                            <option>Daughter</option>
                                            <option>Son</option>
                                        </select>
                                    </div>
                                    <div class="col-md-3">
                                        <label>Contact Number</label>
                                        <input type="text" class="form-control" name="editNomineeContact"
                                            placeholder="Enter Contact" />
                                    </div>
                                </div>

                                <div class="row g-3 mt-2">
                                    <div class="col-md-3">
                                        <label>Whatsapp Number</label>
                                        <input type="text" class="form-control" name="editNomineeWhatsapp"
                                            placeholder="Enter WhatsApp" />
                                    </div>
                                    <div class="col-md-3">
                                        <label>Email ID</label>
                                        <input type="email" class="form-control" name="editNomineeEmail"
                                            placeholder="Enter Email" />
                                    </div>
                                    <div class="col-md-3">
                                        <label>Alternate Email ID</label>
                                        <input type="email" class="form-control" name="editNomineeAltEmail"
                                            placeholder="Enter Alternate Email" />
                                    </div>
                                    <div class="col-md-3 d-flex align-items-center">
                                        <div>
                                            <label>City Maintenance Invoice & Payment Receipts</label>
                                            <input type="checkbox" class="form-check-input ms-2" name="editNomineeCity"
                                                onchange="updateYesNo(this)" />
                                            <span class="yes-no">No</span>
                                        </div>
                                    </div>
                                </div>

                                <div class="row g-3 mt-2">
                                    <div class="col-md-3 d-flex align-items-center">
                                        <div>
                                            <label>Water Invoice & Payment Receipts</label>
                                            <input type="checkbox" class="form-check-input ms-2" name="editNomineeWater"
                                                onchange="updateYesNo(this)" />
                                            <span class="yes-no">No</span>
                                        </div>
                                    </div>
                                    <div class="col-md-3 d-flex align-items-center">
                                        <div>
                                            <label>General Communications</label>
                                            <input type="checkbox" class="form-check-input" name="editNomineeGeneral"
                                                onchange="updateYesNo(this)" />
                                            <span class="yes-no">No</span>
                                        </div>
                                    </div>
                                </div>

                                <!-- ===== REMARK BOX ===== -->
                                <div class="row mt-3">
                                    <div class="col-12">
                                        <label for="nomineeRemark" class="form-label">Remark</label>
                                        <textarea id="nomineeRemark" class="form-control remark-box" rows="3"
                                            placeholder="Enter any remark here..."></textarea>
                                    </div>
                                </div>

                            </div>
                        </div>

                        <div class="modal-footer">
                            <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancel</button>
                            <asp:Button ID="btnEditNomineeSubmit" runat="server" Text="Submit Request"
                                CssClass="btn-red btn-submit" OnClick="btnEditNomineeSubmit_Click"
                                Style="display: none;" />
                            <asp:Button ID="btnDeleteNomineeSubmit" runat="server" Text="Delete Request"
                                CssClass="btn-red btn-submit" OnClick="btnDeleteNomineeSubmit_Click"
                                Style="display: none;" />
                            <button type="button" class="btn-red btn-submit"
                                onclick="submitEditNominee(); return false;">
                                <i class="bi bi-send-fill me-1"></i>Submit Request
                            </button>
                        </div>
                    </div>
                </div>
            </div>


            <!-- ===== CIF DOCUMENT MODAL ===== -->
            <div class="modal fade" id="cifDocumentModal" tabindex="-1" aria-labelledby="cifDocumentLabel"
                aria-hidden="true">
                <div class="modal-dialog modal-xl">
                    <div class="modal-content">
                        <div class="modal-body p-0">
                            <!-- CIF Document Container -->
                            <div class="cif-container" id="cifPrintArea">
                                <div class="cif-header text-center">
                                    <img src="Images/ambylogo.png" alt="Aamby Valley Logo" style="height: 60px;" />
                                    <h2 class="cif-title">Client Information Form</h2>
                                </div>

                                <div class="cif-top-info row g-0">
                                    <div class="col-6 border-end border-bottom p-2">
                                        <strong>Family particulars (including Self/ Corporate designate and Family
                                            member / Nominees)</strong>
                                    </div>
                                    <div class="col-2 border-end border-bottom p-2">
                                        <strong>Date:</strong>
                                        <asp:Label ID="lblCIFDate" runat="server" />
                                    </div>
                                    <div class="col-2 border-end border-bottom p-2">
                                        <strong>Plot No:</strong>
                                        <asp:Label ID="lblCIFPlotNo" runat="server" />
                                    </div>
                                    <div class="col-2 border-bottom p-2">
                                        <strong>EC Code:</strong>
                                        <asp:Label ID="lblCIFECCode" runat="server" />
                                    </div>
                                </div>

                                <div class="cif-summary row g-0">
                                    <div class="col-6 border-end border-bottom p-2">
                                        <strong>No Of Nominees :</strong>
                                        <asp:Label ID="lblCIFTotalNominees" runat="server" />
                                    </div>
                                    <div class="col-6 border-bottom p-2">
                                        <strong>No. of Golf Card nominees :</strong>
                                        <asp:Label ID="lblCIFGolfNominees" runat="server" />
                                    </div>
                                </div>

                                <div class="table-responsive">
                                    <table class="cif-table table table-bordered mb-0">
                                        <thead>
                                            <tr>
                                                <th>Names</th>
                                                <th>Relationship</th>
                                                <th>Date Of Birth</th>
                                                <th>Anniversary Date</th>
                                                <th>Cellular Number</th>
                                                <th>Email Address</th>
                                                <th>Fax No.</th>
                                                <th>Golf Usage (Y/N)</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <asp:Repeater ID="rptCIFNominees" runat="server">
                                                <ItemTemplate>
                                                    <tr>
                                                        <td>
                                                            <%# Eval("Name") %>
                                                        </td>
                                                        <td>
                                                            <%# Eval("Relation") %>
                                                        </td>
                                                        <td>
                                                            <%# Eval("DOB", "{0:dd-MMM-yyyy}" ) %>
                                                        </td>
                                                        <td>
                                                            <%# Eval("DOM", "{0:dd-MMM-yyyy}" ) %>
                                                        </td>
                                                        <td>
                                                            <%# Eval("Mobile") %>
                                                        </td>
                                                        <td>
                                                            <%# Eval("Email") %>
                                                        </td>
                                                        <td>
                                                            <%# Eval("FaxNo") %>
                                                        </td>
                                                        <td>
                                                            <%# Eval("GolfUsage") %>
                                                        </td>
                                                    </tr>
                                                </ItemTemplate>
                                            </asp:Repeater>
                                        </tbody>
                                    </table>
                                </div>





                                <!-- NEW NOMINEE ENTRY FORM SECTION -->
                                <div class="cif-entry-form-container mt-4 p-3 border-top">
                                    <h4 class="section-divider">NEW EC CARD HOLDER REQUEST</h4>
                                    <div class="p-3 border rounded bg-light">
                                        <div class="row g-3">
                                            <div class="col-md-2">
                                                <label class="form-label fw-bold small">Title</label>
                                                <asp:DropDownList ID="ddlCIFNewNomineeTitle" runat="server"
                                                    CssClass="form-select form-select-sm">
                                                    <asp:ListItem>Mr</asp:ListItem>
                                                    <asp:ListItem>Ms</asp:ListItem>
                                                    <asp:ListItem>Dr</asp:ListItem>
                                                    <asp:ListItem>Mrs</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-md-5">
                                                <label class="form-label fw-bold small">Full Name <span
                                                        class="text-danger">*</span></label>
                                                <asp:TextBox ID="txtCIFNewNomineeName" runat="server"
                                                    CssClass="form-control form-control-sm"
                                                    placeholder="Enter Full Name" />
                                            </div>
                                            <div class="col-md-5">
                                                <label class="form-label fw-bold small">Relationship <span
                                                        class="text-danger">*</span></label>
                                                <asp:DropDownList ID="ddlCIFNewNomineeRelation" runat="server"
                                                    CssClass="form-select form-select-sm">
                                                    <asp:ListItem>Spouse</asp:ListItem>
                                                    <asp:ListItem>Co-Owner</asp:ListItem>
                                                    <asp:ListItem>Daughter</asp:ListItem>
                                                    <asp:ListItem>Son</asp:ListItem>
                                                    <asp:ListItem>Father</asp:ListItem>
                                                    <asp:ListItem>Mother</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-md-3">
                                                <label class="form-label fw-bold small">Contact No <span
                                                        class="text-danger">*</span></label>
                                                <asp:TextBox ID="txtCIFNewNomineeContact" runat="server"
                                                    CssClass="form-control form-control-sm"
                                                    placeholder="Mobile Number" />
                                            </div>
                                            <div class="col-md-3">
                                                <label class="form-label fw-bold small">WhatsApp No</label>
                                                <asp:TextBox ID="txtCIFNewNomineeWhatsApp" runat="server"
                                                    CssClass="form-control form-control-sm"
                                                    placeholder="WhatsApp Number" />
                                            </div>
                                            <div class="col-md-3">
                                                <label class="form-label fw-bold small">Email ID <span
                                                        class="text-danger">*</span></label>
                                                <asp:TextBox ID="txtCIFNewNomineeEmail" runat="server"
                                                    CssClass="form-control form-control-sm"
                                                    placeholder="Email Address" />
                                            </div>
                                            <div class="col-md-3">
                                                <label class="form-label fw-bold small">Date of Birth</label>
                                                <asp:TextBox ID="txtCIFNewNomineeDOB" runat="server"
                                                    CssClass="form-control form-control-sm" TextMode="Date" />
                                            </div>

                                            <!-- Profile Details for New Nominee -->
                                            <div class="col-md-4">
                                                <label class="form-label fw-bold small">Company Name</label>
                                                <asp:TextBox ID="txtCIFNewNomineeCompany" runat="server"
                                                    CssClass="form-control form-control-sm"
                                                    placeholder="Company Name" />
                                            </div>
                                            <div class="col-md-4">
                                                <label class="form-label fw-bold small">Designation</label>
                                                <asp:TextBox ID="txtCIFNewNomineeDesignation" runat="server"
                                                    CssClass="form-control form-control-sm" placeholder="Designation" />
                                            </div>
                                            <div class="col-md-4">
                                                <label class="form-label fw-bold small">Education</label>
                                                <asp:TextBox ID="txtCIFNewNomineeEducation" runat="server"
                                                    CssClass="form-control form-control-sm" placeholder="Education" />
                                            </div>
                                            <div class="col-md-4">
                                                <label class="form-label fw-bold small">Business Type & Trade</label>
                                                <asp:TextBox ID="txtCIFNewNomineeBusiness" runat="server"
                                                    CssClass="form-control form-control-sm"
                                                    placeholder="Business Type" />
                                            </div>
                                            <div class="col-md-4">
                                                <label class="form-label fw-bold small">Religion</label>
                                                <asp:TextBox ID="txtCIFNewNomineeReligion" runat="server"
                                                    CssClass="form-control form-control-sm" placeholder="Religion" />
                                            </div>
                                            <div class="col-md-4">
                                                <label class="form-label fw-bold small">Marital Status</label>
                                                <asp:DropDownList ID="ddlCIFNewNomineeMarital" runat="server"
                                                    CssClass="form-select form-select-sm">
                                                    <asp:ListItem>Single</asp:ListItem>
                                                    <asp:ListItem>Married</asp:ListItem>
                                                    <asp:ListItem>Widowed</asp:ListItem>
                                                    <asp:ListItem>Divorced</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-md-12">
                                                <label class="form-label fw-bold small">Residential Address</label>
                                                <asp:TextBox ID="txtCIFNewNomineeResidence" runat="server"
                                                    CssClass="form-control form-control-sm" TextMode="MultiLine"
                                                    Rows="2" placeholder="Enter Full Residential Address" />
                                            </div>
                                        </div>

                                        <div class="mt-4">
                                            <h6 class="fw-bold text-primary mb-3"><i
                                                    class="bi bi-file-earmark-arrow-up-fill me-2"></i>REQUIRED
                                                DOCUMENTATION</h6>
                                            <div class="row g-3">
                                                <div class="col-md-4">
                                                    <label class="form-label small">Aadhaar Card <span
                                                            class="text-danger">*</span></label>
                                                    <asp:FileUpload ID="fuCIFNewAadhaar" runat="server"
                                                        CssClass="form-control form-control-sm" />
                                                </div>
                                                <div class="col-md-4">
                                                    <label class="form-label small">PAN Card <span
                                                            class="text-danger">*</span></label>
                                                    <asp:FileUpload ID="fuCIFNewPAN" runat="server"
                                                        CssClass="form-control form-control-sm" />
                                                </div>
                                                <div class="col-md-4">
                                                    <label class="form-label small">Passport Size Photo <span
                                                            class="text-danger">*</span></label>
                                                    <asp:FileUpload ID="fuCIFNewPhoto" runat="server"
                                                        CssClass="form-control form-control-sm" />
                                                </div>
                                            </div>
                                            <div class="mt-2 text-muted small px-1">
                                                <i class="bi bi-info-circle me-1"></i> Please upload Aadhaar card, PAN
                                                card, and a recent passport-size photograph. (PDF/Images, Max 5MB each)
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div class="cif-footer-notes mt-4 p-3 bg-light border-top">
                                    <p class="mb-1 small"><strong>Note:</strong> The request will be submitted for
                                        verification to the respective department.</p>
                                    <p class="mb-0 small">For any queries, please contact us at <a
                                            href="mailto:membership@aambyvalley.com">membership@aambyvalley.com</a></p>
                                </div>
                            </div>
                        </div>
                        <div class="modal-footer">
                            <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                            <asp:Button ID="btnSubmitCIFRequest" runat="server" Text="Submit CIF Request"
                                CssClass="btn btn-success px-4" OnClick="btnSubmitCIFRequest_Click" />
                        </div>
                    </div>
                </div>
            </div>


            <asp:Button ID="btnSaveOwnerSubmit" runat="server" Text="Save Owner Request" CssClass="btn-owner"
                OnClick="btnSaveOwnerSubmit_Click" Style="display: none;" />


            <asp:Button ID="btnEditStaffSubmit" runat="server" Text="Submit Staff Request" CssClass="btn-staff"
                OnClick="btnEditStaffSubmit_Click" Style="display: none;" />

            <!-- Hidden buttons to maintain compatibility with legacy JS -->
            <asp:Button ID="btnAddNomineeSubmit" runat="server" OnClick="btnAddNomineeSubmit_Click"
                Style="display: none;" />


            <div id="advisoryModal" runat="server" clientidmode="Static" class="modal fade" tabindex="-1">

                <div class="modal-dialog modal-dialog-centered modal-lg">
                    <div class="modal-content">
                        <div class="modal-header bg-primary text-white">
                            <h5 class="modal-title" id="advisoryModalLabel">Why We Collect These Details</h5>
                            <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal"></button>
                        </div>
                        <div class="modal-body">
                            <p>We collect information about your <strong>Accountant, Caretaker, or Bungalow
                                    Manager</strong> to:</p>
                            <ul>
                                <li>Coordinate billing, maintenance, and verification processes.</li>
                                <li>Ensure communication for service or document needs.</li>
                                <li>Maintain emergency contact information for property access.</li>
                            </ul>
                            <p class="text-muted mb-0">All information remains strictly confidential and is used only
                                for operational compliance.</p>
                        </div>
                        <div class="modal-footer">
                            <button type="button" class="btn btn-primary" data-bs-dismiss="modal">
                                Proceed to Form
                            </button>

                        </div>
                    </div>
                </div>
            </div>



            <!-- ================= FOOTER ================= -->
            <footer>
                © 2025 Aamby Valley City Ltd. All Rights Reserved. |
                <a href="#">Privacy Policy</a>
            </footer>

        </form>
        <script>
            // ===== GLOBAL VARIABLES =====
            let firstOwnerOTP = ""; // OTP sent only to the first owner mobile
            let generatedOTP = "";

            // Modal initialization function
            function showAdvisoryModal(modalId) {
                const modalElement = document.getElementById(modalId);
                if (modalElement) {
                    const myModal = new bootstrap.Modal(modalElement);
                    myModal.show();
                }
            }

            function enableOwnerEdit(btn) {
                let row = btn.closest("tr");
                row.querySelectorAll("input, select").forEach(e => {
                    e.removeAttribute("readonly");
                    e.removeAttribute("disabled");
                });
                row.querySelector(".owner-mobile").nextElementSibling.disabled = false;
            }
            // ===== ADD OWNER ROW =====
            function addOwnerRow(btn) {
                const table = document.getElementById("ownerTable").querySelector("tbody");
                const row = btn.closest("tr");
                const newRow = row.cloneNode(true);

                // Reset inputs
                newRow.querySelectorAll("input").forEach(input => {
                    if (input.type === "checkbox") input.checked = false;
                    else input.value = "";
                    input.classList.remove("is-invalid");
                });
                newRow.querySelectorAll("select").forEach(select => select.selectedIndex = 0);

                // Reset server-side controls
                newRow.querySelectorAll("input[type='text'], input[type='email'], input[type='tel'], select").forEach(input => {
                    input.value = "";
                });

                // Reset checkboxes and radio buttons
                newRow.querySelectorAll("input[type='checkbox'], input[type='radio']").forEach(input => {
                    input.checked = false;
                });

                // Show/hide OTP section appropriately
                const otpGroup = newRow.querySelector(".otp-group");
                if (otpGroup) {
                    otpGroup.style.display = "none";
                }

                // Reset OTP status
                const otpStatus = newRow.querySelector(".otp-status");
                if (otpStatus) {
                    otpStatus.textContent = "";
                    otpStatus.innerHTML = "";
                }

                // Replace ADD button with ADD + CANCEL
                const actionCell = newRow.querySelector("td");
                actionCell.innerHTML = `
            <div class="d-flex flex-column gap-2">
                <button type="button" class="btn-owner" onclick="addOwnerRow(this)">
                    <i class="bi bi-plus-circle"></i> ADD
                </button>
                <button type="button" class="btn-cancel ms-1" onclick="cancelOwnerRow(this)">
                    <i class="bi bi-x-circle"></i> CANCEL
                </button>
            </div>
        `;

                table.appendChild(newRow);
                attachValidationToNewRow(newRow);

            }

            // ===== CANCEL OWNER ROW =====
            function cancelOwnerRow(btn) {
                btn.closest("tr").remove();
            }

            // ===== SUBMIT OWNER ROW =====
            function submitOwnerRow(btn) {
                const row = btn.closest("tr");

                // Validate Name
                const nameInput = row.querySelector("input[id*='txtOwnerName']");
                if (!nameInput || nameInput.value.trim() === "") {
                    alert("Please enter Owner Name");
                    return;
                }

                // Validate contact number
                const contactInput = row.querySelector(".contact-input");
                if (contactInput && contactInput.value.trim() !== "") {
                    if (!validateContact(contactInput)) return;
                } else {
                    alert("Please enter a contact number");
                    return;
                }

                // Validate emails
                const emailInput = row.querySelector("input[type='email']");
                if (emailInput && emailInput.value.trim() !== "") {
                    if (!validateEmail(emailInput)) {
                        alert("Please enter a valid email before submitting.");
                        return;
                    }
                }

                // Get owner data from row
                const ownerIDField = row.querySelector("input[id*='hdnOwnerID']");
                const ownerID = ownerIDField ? ownerIDField.value : "0";
                const title = row.querySelector("select[id*='ddlTitle']")?.value || "Mr";
                const name = nameInput.value.trim();
                const relationship = row.querySelector("input[id*='txtRelationship']")?.value.trim() || "";
                const contact = contactInput?.value.trim() || "";
                const whatsapp = row.querySelector(".whatsapp-input")?.value.trim() || "";
                const email = emailInput?.value.trim() || "";
                const altEmailInput = row.querySelector("input[id*='txtAltEmail']");
                const altEmail = altEmailInput?.value.trim() || "";
                const isCity = row.querySelector("input[id*='chkCity']")?.checked || false;
                const isWater = row.querySelector("input[id*='chkWater']")?.checked || false;
                const isGeneral = row.querySelector("input[id*='chkGeneral']")?.checked || false;

                // Set form fields to hidden inputs
                document.getElementById('<%= ownerName.ClientID %>').value = name;
                document.getElementById('<%= ownerTitle.ClientID %>').value = title;
                document.getElementById('<%= ownerRelationship.ClientID %>').value = relationship;
                document.getElementById('<%= ownerContact.ClientID %>').value = contact;
                document.getElementById('<%= ownerWhatsapp.ClientID %>').value = whatsapp;
                document.getElementById('<%= ownerEmail.ClientID %>').value = email;
                document.getElementById('<%= ownerAltEmail.ClientID %>').value = altEmail;
                document.getElementById('<%= ownerCity.ClientID %>').value = isCity ? 'true' : 'false';
                document.getElementById('<%= ownerWater.ClientID %>').value = isWater ? 'true' : 'false';
                document.getElementById('<%= ownerGeneral.ClientID %>').value = isGeneral ? 'true' : 'false';
                document.getElementById('<%= ownerID.ClientID %>').value = ownerID;

                // Mark row as verified and show green tick
                row.classList.add('verified-row');
                const verificationStatus = row.querySelector('.verification-status');
                if (verificationStatus) {
                    verificationStatus.style.display = 'inline';
                }

                // Change button text to indicate verified status
                const submitBtn = row.querySelector('.btn-owner');
                if (submitBtn) {
                    submitBtn.textContent = 'SUBMITTED';
                    submitBtn.disabled = true;
                }

                // Disable buttons to prevent double submission
                const cancelBtn = row.querySelector(".btn-cancel");
                if (cancelBtn) cancelBtn.disabled = true;

                // Trigger the hidden button click to save on server
                const btnSubmit = document.getElementById('<%= btnSaveOwnerSubmit.ClientID %>');
                if (btnSubmit) {
                    btnSubmit.click();
                } else {
                    alert('Error: Submit button not found');
                    // Re-enable buttons if there's an error
                    if (submitBtn) submitBtn.disabled = false;
                    if (cancelBtn) cancelBtn.disabled = false;
                }
            }

            // ===== EMAIL VALIDATION =====
            function validateEmail(input) {
                const regex = /^\S+@\S+\.\S+$/;
                if (!regex.test(input.value.trim())) {
                    input.classList.add("is-invalid");
                    return false;
                }
                input.classList.remove("is-invalid");
                return true;
            }

            // ===== CONTACT NUMBER VALIDATION (Legacy - kept for compatibility) =====
            function validateContactNumber(input) {
                // Redirect to new validation system
                return validateContact(input);
            }

            // ===== Attach validation to all existing inputs =====
            function attachContactValidation() {
                const contactInputs = document.querySelectorAll(".contact-input");
                contactInputs.forEach(input => {
                    // Validate on blur
                    input.onblur = function () {
                        validateContactNumber(this);
                    };
                });
            }

            // ===== Call this after page load =====
            window.addEventListener("DOMContentLoaded", attachContactValidation);

            // ===== Call this after adding new rows dynamically =====
            function attachValidationToNewRow(row) {
                const contactInput = row.querySelector(".contact-input");
                if (contactInput) {
                    contactInput.onblur = function () {
                        validateContactNumber(this);
                    };
                }
            }


            // ===== SYNC WHATSAPP =====
            function syncWhatsapp(checkbox) {
                const row = checkbox.closest("tr");
                const contact = row.querySelector(".contact-input");
                const whatsapp = row.querySelector(".whatsapp-input");
                if (checkbox.checked) whatsapp.value = contact.value;
                else whatsapp.value = "";
            }

            // ===== OTP handling now done server-side =====

            // Function to handle OTP verification success
            function markOTPVerified(button) {
                // If button parameter is not provided or is null, find the closest tr from the calling context
                let row;
                if (button && button.closest) {
                    row = button.closest('tr');
                } else {
                    // If called directly after postback, find the row with verified OTP
                    // Look for the row containing a label with text-success class and text indicating success
                    const successLabels = document.querySelectorAll('.otp-status.text-success');
                    if (successLabels.length > 0) {
                        // Find the row that contains the success label
                        for (let i = 0; i < successLabels.length; i++) {
                            if (successLabels[i].textContent.toLowerCase().includes('verified') ||
                                successLabels[i].textContent.toLowerCase().includes('success')) {
                                row = successLabels[i].closest('tr');
                                break;
                            }
                        }
                        // If no specific verification text found, just use the first success label
                        if (!row) {
                            row = successLabels[0].closest('tr');
                        }
                    }
                }

                if (!row) {
                    // Fallback: look for the row with an input that has been marked as verified
                    const verifiedInputs = document.querySelectorAll('input.contact-input[readonly]');
                    if (verifiedInputs.length > 0) {
                        row = verifiedInputs[0].closest('tr');
                    }
                }

                if (row) {
                    markRowAsVerified(row);
                }
            }

            // Function to mark a row as verified
            function markRowAsVerified(row) {
                // Show verification status
                const verificationStatus = row.querySelector('.verification-status');
                if (verificationStatus) {
                    verificationStatus.style.display = 'inline';
                }

                // Change button text to indicate verified status
                const submitBtn = row.querySelector('.btn-owner');
                if (submitBtn) {
                    submitBtn.textContent = 'VERIFIED';
                    submitBtn.disabled = true;
                }

                // Add visual indicator to the row
                row.classList.add('verified-row');

                // Disable OTP verification elements
                const otpButtons = row.querySelectorAll('button[id*="btnVerifyOTP"]');
                otpButtons.forEach(btn => {
                    btn.disabled = true;
                });

                const sendOtpButtons = row.querySelectorAll('button[id*="btnSendOTP"]');
                sendOtpButtons.forEach(btn => {
                    btn.disabled = true;
                });

                // Store original values to detect changes
                storeOriginalValues(row);
            }

            // Function to remove verification status
            function removeVerificationStatus(row) {
                // Hide verification status
                const verificationStatus = row.querySelector('.verification-status');
                if (verificationStatus) {
                    verificationStatus.style.display = 'none';
                }

                // Change button text back to SUBMIT
                const submitBtn = row.querySelector('.btn-owner');
                if (submitBtn) {
                    submitBtn.textContent = 'SUBMIT';
                    submitBtn.disabled = false;
                }

                // Remove visual indicator from the row
                row.classList.remove('verified-row');

                // Enable OTP verification elements
                const otpButtons = row.querySelectorAll('button[id*="btnVerifyOTP"]');
                otpButtons.forEach(btn => {
                    btn.disabled = false;
                });

                const sendOtpButtons = row.querySelectorAll('button[id*="btnSendOTP"]');
                sendOtpButtons.forEach(btn => {
                    btn.disabled = false;
                });
            }

            // Function to store original values for change detection
            function storeOriginalValues(row) {
                const inputs = row.querySelectorAll('input, select, textarea');
                inputs.forEach(input => {
                    if (input.type !== 'button' && input.type !== 'submit') {
                        input.dataset.originalValue = input.value;
                    }
                });

                const checkboxes = row.querySelectorAll('input[type="checkbox"]');
                checkboxes.forEach(checkbox => {
                    checkbox.dataset.originalChecked = checkbox.checked;
                });
            }

            // Function to check if row values have changed
            function hasRowChanged(row) {
                const inputs = row.querySelectorAll('input, select, textarea');
                for (let input of inputs) {
                    if (input.type !== 'button' && input.type !== 'submit') {
                        if (input.dataset.originalValue !== undefined && input.value !== input.dataset.originalValue) {
                            return true;
                        }
                    }
                }

                const checkboxes = row.querySelectorAll('input[type="checkbox"]');
                for (let checkbox of checkboxes) {
                    if (checkbox.dataset.originalChecked !== undefined &&
                        checkbox.checked.toString() !== checkbox.dataset.originalChecked) {
                        return true;
                    }
                }

                return false;
            }

            // Function to handle input changes in owner rows
            function handleOwnerInputChange(event) {
                const row = event.target.closest('tr');
                if (row) {
                    // Check if the row was previously verified
                    if (row.classList.contains('verified-row')) {
                        // If values have changed, remove verification
                        if (hasRowChanged(row)) {
                            removeVerificationStatus(row);
                        }
                    }
                }
            }

            // Nominee POP-UPS
            function submitEditNominee() {
                // Here you can collect form data and send it via AJAX or ASP.NET postback
                alert("Edit Nominee Request submitted!");
                // Close modal
                var modal = bootstrap.Modal.getInstance(document.getElementById('editNomineeModal'));
                modal.hide();
            }

            function submitAddNominee() {
                alert("New Nominee Request submitted!");
                var modal = bootstrap.Modal.getInstance(document.getElementById('addNomineeModal'));
                modal.hide();
            }


        </script>
        <!-- Bootstrap JS Bundle -->
        <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>

        <script>
            document.addEventListener("DOMContentLoaded", function () {
                // Only show advisory modal on initial page load, not on postbacks
                var isPostBack = '<%= Page.IsPostBack %>' === 'True';
                if (!isPostBack) {
                    showAdvisoryModal('advisoryModal');
                }

                // Function to check for pre-verified owners on page load
                function checkPreVerifiedOwners() {
                    const rows = document.querySelectorAll('#ownerTable tbody tr');
                    rows.forEach(row => {
                        // Check if this row represents a verified owner
                        // Look for the data attribute set by server-side code
                        const nameInput = row.querySelector('input[name="ownerName"]');
                        const isPreVerified = nameInput && nameInput.dataset.isVerified === 'true';

                        if (isPreVerified) {
                            markRowAsVerified(row);
                        } else {
                            // Store original values for change detection
                            storeOriginalValues(row);
                        }
                    });
                }

                // Initialize original values and check for pre-verified owners
                setTimeout(function () {
                    // Check for pre-verified owners
                    checkPreVerifiedOwners();

                    // Check for already verified rows on page load (in case of postback with successful OTP verification)
                    // Look for rows with verified OTP status from current session
                    const successLabels = document.querySelectorAll('.otp-status.text-success');
                    if (successLabels.length > 0) {
                        for (let i = 0; i < successLabels.length; i++) {
                            if (successLabels[i].textContent.toLowerCase().includes('verified') ||
                                successLabels[i].textContent.toLowerCase().includes('success')) {
                                const row = successLabels[i].closest('tr');
                                if (row) {
                                    markRowAsVerified(row);
                                }
                            }
                        }
                    }
                }, 100); // Small delay to ensure DOM is fully rendered after postback

                // Add event listeners for input changes in owner table
                const ownerTable = document.getElementById('ownerTable');
                if (ownerTable) {
                    ownerTable.addEventListener('input', handleOwnerInputChange);
                    ownerTable.addEventListener('change', handleOwnerInputChange);
                }
            });
        </script>
        <script>
            function syncContact(cb) {
                const row = cb.closest('tr');

                const contact = row.querySelector('.sync-contact');
                const whatsapp = row.querySelector('.sync-whatsapp');

                if (!contact || !whatsapp) return;

                if (cb.checked) {
                    whatsapp.value = contact.value;
                    whatsapp.readOnly = true;
                } else {
                    whatsapp.readOnly = false;
                }
            }
        </script>

        <script>
            // ===== EMAIL VALIDATION =====
            //function validateEmail(input) {
            //    const emailRegex = /^\S+@\S+\.\S+$/;
            //    let feedback = input.nextElementSibling;

            //    if (input.value.trim() === "") {
            //        feedback.style.display = "none";
            //        input.classList.remove("is-invalid");
            //        return true;
            //    }

            //    if (!emailRegex.test(input.value)) {
            //        input.classList.add("is-invalid");
            //        feedback.style.display = "block";
            //        return false;
            //    } else {
            //        input.classList.remove("is-invalid");
            //        feedback.style.display = "none";
            //        return true;
            //    }
            //}

            // ===== CONTACT NUMBER VALIDATION (Legacy - kept for compatibility) =====
            function validateContactNumber(input) {
                // Redirect to new validation system
                return validateContact(input);
            }


            // ===== SYNC WHATSAPP =====
            //function syncContact(checkbox) {
            //    const row = checkbox.closest("tr");
            //    const contact = row.querySelector(".sync-contact");
            //    const whatsapp = row.querySelector(".sync-whatsapp");
            //    if (checkbox.checked) {
            //        whatsapp.value = contact.value;
            //    } else {
            //        whatsapp.value = "";
            //    }
            //}

            // ===== YES/NO CHECKBOXES =====
            function updateYesNo(checkbox) {
                const label = checkbox.nextElementSibling;
                label.textContent = checkbox.checked ? "Yes" : "No";
            }

            // ===== ADD STAFF ROW =====
            function addStaffRow(btn) {
                const table = document.getElementById("staffTable").querySelector("tbody");
                const row = btn.closest("tr");
                const newRow = row.cloneNode(true);

                // Reset inputs and classes
                newRow.classList.remove("existing-staff");
                newRow.querySelectorAll("input[type='text'], input[type='email']").forEach(input => {
                    input.value = "";
                    input.classList.remove("is-invalid");
                });
                newRow.querySelectorAll("input[type='checkbox']").forEach(input => {
                    input.checked = false;
                });
                newRow.querySelectorAll("select").forEach(select => {
                    select.selectedIndex = 0;
                });

                // Replace content of the action cell (skipping the hidden ID cell)
                const actionCell = newRow.querySelectorAll("td")[1];
                if (actionCell) {
                    actionCell.innerHTML = `
                    <div class="d-flex flex-column gap-2">
                        <button type="button" class="btn-staff" onclick="addStaffRow(this)">
                            <i class="bi bi-plus-circle"></i> ADD
                        </button>
                        <button type="button" class="btn-cancel ms-1" onclick="cancelStaffRow(this)" style="display: block;">
                            <i class="bi bi-x-circle"></i> CANCEL
                        </button>
                    </div>
                `;
                }

                // Append the new row to the table
                table.appendChild(newRow);

                // Attach validation for new row
                attachValidationToNewRow(newRow);
            }

            // ===== CANCEL STAFF ROW =====
            function cancelStaffRow(btn) {
                btn.closest("tr").remove();
            }

            // ===== SUBMIT STAFF ROW =====
            function submitStaffRow(btn) {
                const row = btn.closest("tr");

                // Validate Name - using more flexible selector
                const nameInput = row.querySelector("input[id*='txtStaffName'], input[name*='staffName']");
                if (!nameInput || nameInput.value.trim() === "") {
                    alert("Please enter Staff Name");
                    return;
                }

                // Validate Email
                const emailInput = row.querySelector("input[type='email']");
                if (emailInput && emailInput.value.trim() !== "") {
                    if (!validateEmail(emailInput)) {
                        alert("Please enter a valid email before submitting.");
                        return;
                    }
                }

                // Validate contact number
                const contactInput = row.querySelector(".sync-contact");
                if (contactInput && contactInput.value.trim() !== "") {
                    if (!validateContact(contactInput)) return;
                }

                // Get staff data from row
                const staffIDField = row.querySelector("input[id*='hdnStaffID']");
                const staffID = staffIDField ? staffIDField.value : "0";
                const title = row.querySelector("select[id*='ddlStaffTitle']")?.value || "Mr";
                const name = nameInput.value.trim();
                const role = row.querySelector("select[id*='ddlStaffRole']")?.value || "";
                const contact = contactInput?.value.trim() || "";
                const whatsapp = row.querySelector(".sync-whatsapp")?.value.trim() || "";
                const email = emailInput?.value.trim() || "";
                const isCity = row.querySelector("input[id*='chkStaffCity']")?.checked || false;
                const isWater = row.querySelector("input[id*='chkStaffWater']")?.checked || false;
                const isGeneral = row.querySelector("input[id*='chkStaffGeneral']")?.checked || false;

                // Set form fields to hidden inputs
                document.getElementById('<%= staffName.ClientID %>').value = name;
                document.getElementById('<%= staffTitle.ClientID %>').value = title;
                document.getElementById('<%= staffRole.ClientID %>').value = role;
                document.getElementById('<%= staffContact.ClientID %>').value = contact;
                document.getElementById('<%= staffWhatsapp.ClientID %>').value = whatsapp;
                document.getElementById('<%= staffEmail.ClientID %>').value = email;
                document.getElementById('<%= staffCity.ClientID %>').value = isCity ? 'true' : 'false';
                document.getElementById('<%= staffWater.ClientID %>').value = isWater ? 'true' : 'false';
                document.getElementById('<%= staffGeneral.ClientID %>').value = isGeneral ? 'true' : 'false';
                document.getElementById('<%= staffStaffID.ClientID %>').value = staffID;

                // Disable buttons to prevent double submission
                const submitBtn = row.querySelector(".btn-staff");
                const cancelBtn = row.querySelector(".btn-cancel");
                if (submitBtn) submitBtn.disabled = true;
                if (cancelBtn) cancelBtn.disabled = true;

                // Trigger the hidden button click to send email
                const btnSubmit = document.getElementById('<%= btnEditStaffSubmit.ClientID %>');
                if (btnSubmit) {
                    btnSubmit.click();
                } else {
                    alert('Error: Submit button not found');
                }
            }
        </script>
        <script>
            // ===== NOMINEE VALIDATION =====
            function validateNomineeModal(modalId) {
                const modal = document.getElementById(modalId);
                let isValid = true;

                // Remove existing error messages
                modal.querySelectorAll(".error-msg").forEach(el => el.remove());

                // Determine which modal we're validating to use correct selectors
                let nameSelector, contactSelector, whatsappSelector, emailSelector, altEmailSelector;
                if (modalId === 'editNomineeModal') {
                    nameSelector = "input[name='editNomineeName']";
                    contactSelector = "input[name='editNomineeContact']";
                    whatsappSelector = "input[name='editNomineeWhatsapp']";
                    emailSelector = "input[name='editNomineeEmail']";
                    altEmailSelector = "input[name='editNomineeAltEmail']";
                } else {
                    nameSelector = "input[name='addNomineeName']";
                    contactSelector = "input[name='addNomineeContact']";
                    whatsappSelector = "input[name='addNomineeWhatsapp']";
                    emailSelector = "input[name='addNomineeEmail']";
                    altEmailSelector = "input[name='addNomineeAltEmail']";
                }

                // Name validation
                const nameInput = modal.querySelector(nameSelector);
                if (nameInput && nameInput.value.trim() === "") {
                    showError(nameInput, "Name cannot be empty");
                    isValid = false;
                }

                // Contact number validation
                const contactInput = modal.querySelector(contactSelector);
                if (contactInput && !validateContact(contactInput)) isValid = false;

                // WhatsApp validation (optional)
                const whatsappInput = modal.querySelector(whatsappSelector);
                if (whatsappInput && whatsappInput.value.trim() !== "" && !validateContact(whatsappInput)) {
                    isValid = false;
                }

                // Email validation
                const emailInput = modal.querySelector(emailSelector);
                if (emailInput && emailInput.value.trim() !== "" && !validateEmail(emailInput)) {
                    showError(emailInput, "Enter a valid email");
                    isValid = false;
                }

                // Alternate Email validation
                const altEmailInput = modal.querySelector(altEmailSelector);
                if (altEmailInput && altEmailInput.value.trim() !== "" && !validateEmail(altEmailInput)) {
                    showError(altEmailInput, "Enter a valid alternate email");
                    isValid = false;
                }

                return isValid;
            }

            // ===== HELPER: SHOW ERROR BELOW INPUT =====
            function showError(input, message) {
                // Check if error message already exists
                const existingError = input.parentNode.querySelector('.error-msg');
                if (existingError) {
                    // Update existing message instead of creating new one
                    existingError.innerText = message;
                    return;
                }

                // Create new error message only if none exists
                const error = document.createElement("div");
                error.className = "error-msg text-danger small mt-1";
                error.innerText = message;
                input.after(error);
                input.classList.add("is-invalid");
            }

            // ===== CONTACT NUMBER CHECK =====
            function validateContact(input) {
                const regex = /^[0-9]{10}$/;
                const value = input.value.trim();

                // Clear any existing error messages first
                const existingErrors = input.parentNode.querySelectorAll('.error-msg');
                existingErrors.forEach(error => error.remove());
                input.classList.remove("is-invalid");

                if (!regex.test(value)) {
                    showError(input, "Enter a valid 10-digit number");
                    return false;
                }
                // Valid input - no action needed as we already cleared errors above
                return true;
            }

            // ===== EMAIL CHECK =====
            function validateEmail(input) {
                const regex = /^\S+@\S+\.\S+$/;

                // Clear any existing error messages first
                const existingErrors = input.parentNode.querySelectorAll('.error-msg');
                existingErrors.forEach(error => error.remove());
                input.classList.remove("is-invalid");

                if (!regex.test(input.value.trim())) {
                    input.classList.add("is-invalid");
                    return false;
                }
                // Valid input - no action needed as we already cleared errors above
                return true;
            }

            // ===== SUBMIT FUNCTIONS FOR MODALS =====

            // ===== PREFILL EDIT NOMINEE MODAL WITH EXISTING DATA =====
            function prefillEditNomineeModal(btn) {
                const row = btn.closest("tr");

                // Set the NomID in the hidden field for submission
                const nomID = row.querySelector("input[id*='hdnNomID']")?.value || "";
                document.getElementById('<%= nomineeID.ClientID %>').value = nomID;

                // Get data from the repeater row (adjusting for hidden field at index 0)
                const title = row.querySelectorAll("td")[2].textContent.trim();
                const name = row.querySelectorAll("td")[3].textContent.trim();
                const relationship = row.querySelectorAll("td")[4].textContent.trim();
                const contact = row.querySelectorAll("td")[5].textContent.trim();
                const whatsapp = row.querySelectorAll("td")[6].textContent.trim();
                const email = row.querySelectorAll("td")[7].textContent.trim();
                const altEmail = row.querySelectorAll("td")[8].textContent.trim();
                const isCity = row.querySelectorAll("td")[9].textContent.trim().toLowerCase() === "yes";
                const isWater = row.querySelectorAll("td")[10].textContent.trim().toLowerCase() === "yes";
                const isGeneral = row.querySelectorAll("td")[11].textContent.trim().toLowerCase() === "yes";

                // Fill the edit modal form
                const modal = document.getElementById('editNomineeModal');

                // Set select values
                const titleSelect = modal.querySelector(".modal-body select:nth-of-type(1)");
                if (titleSelect) {
                    titleSelect.value = title || "Mr";
                }

                // Set text inputs more explicitly by name
                const nameInput = modal.querySelector("input[name='editNomineeName']");
                const contactInput = modal.querySelector("input[name='editNomineeContact']");
                const whatsappInput = modal.querySelector("input[name='editNomineeWhatsapp']");

                if (nameInput) nameInput.value = name;
                if (contactInput) contactInput.value = contact;
                if (whatsappInput) whatsappInput.value = whatsapp;

                // Email
                const emailInputs = modal.querySelectorAll("input[type='email']");
                if (emailInputs.length > 0) emailInputs[0].value = email;
                if (emailInputs.length > 1) emailInputs[1].value = altEmail;

                // Set relationship select
                const relationshipSelect = modal.querySelector(".modal-body select:nth-of-type(2)");
                if (relationshipSelect) {
                    relationshipSelect.value = relationship || "Spouse";
                }

                // Set checkboxes for communication preferences
                const checkboxes = modal.querySelectorAll(".modal-body input[type='checkbox']");
                if (checkboxes.length >= 3) {
                    checkboxes[0].checked = isCity;
                    checkboxes[1].checked = isWater;
                    checkboxes[2].checked = isGeneral;

                    // Update Yes/No labels
                    checkboxes.forEach(cb => {
                        const label = cb.nextElementSibling;
                        if (label && label.classList.contains("slider")) {
                            const yesNoLabel = cb.parentElement.querySelector(".yes-no");
                            if (yesNoLabel) {
                                yesNoLabel.textContent = cb.checked ? "Yes" : "No";
                            }
                        }
                    });
                }
            }

            function submitEditNominee() {
                if (!validateNomineeModal("editNomineeModal")) return;

                // Get form values from the edit modal
                const modal = document.getElementById('editNomineeModal');
                const title = modal.querySelector("select[name='editNomineeTitle']").value;
                const name = modal.querySelector("input[name='editNomineeName']").value;
                const relationship = modal.querySelector("select[name='editNomineeRelationship']").value;
                const contact = modal.querySelector("input[name='editNomineeContact']").value;
                const whatsapp = modal.querySelector("input[name='editNomineeWhatsapp']").value;
                const email = modal.querySelector("input[name='editNomineeEmail']").value;
                const altEmail = modal.querySelector("input[name='editNomineeAltEmail']").value;
                const city = modal.querySelector("input[name='editNomineeCity']").checked;
                const water = modal.querySelector("input[name='editNomineeWater']").checked;
                const general = modal.querySelector("input[name='editNomineeGeneral']").checked;

                // Set form fields to hidden inputs or directly populate form
                document.getElementById('<%= nomineeName.ClientID %>').value = name;
                document.getElementById('<%= nomineeTitle.ClientID %>').value = title;
                document.getElementById('<%= nomineeRelationship.ClientID %>').value = relationship;
                document.getElementById('<%= nomineeContact.ClientID %>').value = contact;
                document.getElementById('<%= nomineeWhatsapp.ClientID %>').value = whatsapp;
                document.getElementById('<%= nomineeEmail.ClientID %>').value = email;
                document.getElementById('<%= nomineeAltEmail.ClientID %>').value = altEmail;
                document.getElementById('<%= nomineeCity.ClientID %>').value = city ? 'true' : 'false';
                document.getElementById('<%= nomineeWater.ClientID %>').value = water ? 'true' : 'false';
                document.getElementById('<%= nomineeGeneral.ClientID %>').value = general ? 'true' : 'false';

                // Trigger the hidden button click
                const btnEdit = document.getElementById('<%= btnEditNomineeSubmit.ClientID %>');
                if (btnEdit) {
                    btnEdit.click();
                } else {
                    alert('Error: Submit button not found');
                }
            }

            function submitAddNominee() {
                if (!validateNomineeModal("addNomineeModal")) return;

                // Get form values from the add modal
                const modal = document.getElementById('addNomineeModal');
                const title = modal.querySelector("select[name='addNomineeTitle']").value;
                const name = modal.querySelector("input[name='addNomineeName']").value;
                const relationship = modal.querySelector("select[name='addNomineeRelationship']").value;
                const contact = modal.querySelector("input[name='addNomineeContact']").value;
                const whatsapp = modal.querySelector("input[name='addNomineeWhatsapp']").value;
                const email = modal.querySelector("input[name='addNomineeEmail']").value;
                const altEmail = modal.querySelector("input[name='addNomineeAltEmail']").value;
                const city = modal.querySelector("input[name='addNomineeCity']").checked;
                const water = modal.querySelector("input[name='addNomineeWater']").checked;
                const general = modal.querySelector("input[name='addNomineeGeneral']").checked;

                // Set form fields to hidden inputs or directly populate form
                document.getElementById('<%= nomineeName.ClientID %>').value = name;
                document.getElementById('<%= nomineeTitle.ClientID %>').value = title;
                document.getElementById('<%= nomineeRelationship.ClientID %>').value = relationship;
                document.getElementById('<%= nomineeContact.ClientID %>').value = contact;
                document.getElementById('<%= nomineeWhatsapp.ClientID %>').value = whatsapp;
                document.getElementById('<%= nomineeEmail.ClientID %>').value = email;
                document.getElementById('<%= nomineeAltEmail.ClientID %>').value = altEmail;
                document.getElementById('<%= nomineeCity.ClientID %>').value = city ? 'true' : 'false';
                document.getElementById('<%= nomineeWater.ClientID %>').value = water ? 'true' : 'false';
                document.getElementById('<%= nomineeGeneral.ClientID %>').value = general ? 'true' : 'false';

                // Trigger the hidden button click
                const btnAdd = document.getElementById('<%= btnAddNomineeSubmit.ClientID %>');
                if (btnAdd) {
                    btnAdd.click();
                } else {
                    alert('Error: Submit button not found');
                }
            }

            function submitDeleteNominee(btn) {
                const row = btn.closest("tr");
                const name = row.querySelectorAll("td")[3].textContent.trim();

                if (!confirm(`Are you sure you want to request deletion for nominee: ${name}?`)) {
                    return;
                }

                // Get data from the repeater row
                const nomID = row.querySelector("input[id*='hdnNomID']")?.value || "";
                const title = row.querySelectorAll("td")[2].textContent.trim();
                const relationship = row.querySelectorAll("td")[4].textContent.trim();
                const contact = row.querySelectorAll("td")[5].textContent.trim();
                const whatsapp = row.querySelectorAll("td")[6].textContent.trim();
                const email = row.querySelectorAll("td")[7].textContent.trim();
                const altEmail = row.querySelectorAll("td")[8].textContent.trim();
                const isCity = row.querySelectorAll("td")[9].textContent.trim().toLowerCase() === "yes";
                const isWater = row.querySelectorAll("td")[10].textContent.trim().toLowerCase() === "yes";
                const isGeneral = row.querySelectorAll("td")[11].textContent.trim().toLowerCase() === "yes";

                // Set form fields to hidden inputs
                document.getElementById('<%= nomineeName.ClientID %>').value = name;
                document.getElementById('<%= nomineeTitle.ClientID %>').value = title;
                document.getElementById('<%= nomineeRelationship.ClientID %>').value = relationship;
                document.getElementById('<%= nomineeContact.ClientID %>').value = contact;
                document.getElementById('<%= nomineeWhatsapp.ClientID %>').value = whatsapp;
                document.getElementById('<%= nomineeEmail.ClientID %>').value = email;
                document.getElementById('<%= nomineeAltEmail.ClientID %>').value = altEmail;
                document.getElementById('<%= nomineeCity.ClientID %>').value = isCity ? 'true' : 'false';
                document.getElementById('<%= nomineeWater.ClientID %>').value = isWater ? 'true' : 'false';
                document.getElementById('<%= nomineeGeneral.ClientID %>').value = isGeneral ? 'true' : 'false';
                document.getElementById('<%= nomineeID.ClientID %>').value = nomID;

                // Trigger the hidden delete button click
                const btnDelete = document.getElementById('<%= btnDeleteNomineeSubmit.ClientID %>');
                if (btnDelete) {
                    btnDelete.click();
                } else {
                    alert('Error: Delete request button not found');
                }
            }

            function submitNomineeRow(btn) {
                const row = btn.closest("tr");
                const name = row.querySelectorAll("td")[3].textContent.trim();

                if (!confirm(`Send an update/verification request for nominee: ${name}?`)) {
                    return;
                }

                // Get data directly from the row cells
                const nomID = row.querySelector("input[id*='hdnNomID']")?.value || "";
                const title = row.querySelectorAll("td")[2].textContent.trim();
                const relationship = row.querySelectorAll("td")[4].textContent.trim();
                const contact = row.querySelectorAll("td")[5].textContent.trim();
                const whatsapp = row.querySelectorAll("td")[6].textContent.trim();
                const email = row.querySelectorAll("td")[7].textContent.trim();
                const altEmail = row.querySelectorAll("td")[8].textContent.trim();
                const isCity = row.querySelectorAll("td")[9].textContent.trim().toLowerCase() === "yes";
                const isWater = row.querySelectorAll("td")[10].textContent.trim().toLowerCase() === "yes";
                const isGeneral = row.querySelectorAll("td")[11].textContent.trim().toLowerCase() === "yes";

                // Set form fields to hidden inputs
                document.getElementById('<%= nomineeName.ClientID %>').value = name;
                document.getElementById('<%= nomineeTitle.ClientID %>').value = title;
                document.getElementById('<%= nomineeRelationship.ClientID %>').value = relationship;
                document.getElementById('<%= nomineeContact.ClientID %>').value = contact;
                document.getElementById('<%= nomineeWhatsapp.ClientID %>').value = whatsapp;
                document.getElementById('<%= nomineeEmail.ClientID %>').value = email;
                document.getElementById('<%= nomineeAltEmail.ClientID %>').value = altEmail;
                document.getElementById('<%= nomineeCity.ClientID %>').value = isCity ? 'true' : 'false';
                document.getElementById('<%= nomineeWater.ClientID %>').value = isWater ? 'true' : 'false';
                document.getElementById('<%= nomineeGeneral.ClientID %>').value = isGeneral ? 'true' : 'false';
                document.getElementById('<%= nomineeID.ClientID %>').value = nomID;

                // Trigger the hidden edit button click
                const btnEdit = document.getElementById('<%= btnEditNomineeSubmit.ClientID %>');
                if (btnEdit) {
                    btnEdit.click();
                } else {
                    alert('Error: Submit button not found');
                }
            }

            // Helper function to get URL parameters
            function getParameterByName(name) {
                const urlParams = new URLSearchParams(window.location.search);
                return urlParams.get(name);
            }
        </script>

    </body>

    </html>