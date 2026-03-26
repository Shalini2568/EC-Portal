using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ecportal
{
    public partial class kyc : System.Web.UI.Page
        {
        string conStringPaytrack = ConfigurationManager.ConnectionStrings["Paytrack"].ConnectionString;
        private const string PRIMARY_OWNER = "PRIMARY";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && Request.QueryString["cpid"] != null)
            {
                string rawCpid = Request.QueryString["cpid"];
                string cpid = DecodeCPID(rawCpid);

                // Validate if CPID is fully active (CPIDStatus = 1) before loading anything
                if (!IsValidCPIDForKYC(cpid))
                {
                    this.Form.Visible = false;
                    Response.Write("<h3 style='text-align:center; color:#d9534f; margin-top:50px; font-family:Arial, sans-serif;'>Customer Record Not Found.<br/><small style='color:#777; font-size:16px;'>Please ensure the CPID is correct and active.</small></h3>");
                    Response.End();
                    return;
                }

                ViewState["CPID"] = cpid;

                LoadMainGrid(cpid);
                LoadOwnerGridFromView(cpid);
                LoadNomineeGrid(cpid);
                LoadStaffGrid(cpid);
                PopulateCIFFields(cpid);

                // Register JS to show modal after page load
                // Use ScriptManager if you have UpdatePanel, otherwise ClientScript
                if (ScriptManager.GetCurrent(this) != null)
                {
                    ScriptManager.RegisterStartupScript(
                        this, this.GetType(), "ShowAdvisoryModal",
                        "showAdvisoryModal('advisoryModal');", true);
                }
                else
                {
                    ClientScript.RegisterStartupScript(
                        this.GetType(), "ShowAdvisoryModal",
                        "showAdvisoryModal('advisoryModal');", true);
                }
            }
        }

        private bool IsValidCPIDForKYC(string cpid)
        {
            using (SqlConnection con = new SqlConnection(conStringPaytrack))
            {
                string sql = "SELECT COUNT(1) FROM [PMS].[dbo].[CP_tblPlotCustomerAssignment] WHERE CPID = @CPID AND IsActive = 1";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@CPID", cpid);
                    con.Open();
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
        }

        private string DecodeCPID(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;

            // Check if it's already just a number (backwards compatibility for unencrypted links)
            if (input.All(char.IsDigit)) return input;

            try
            {
                // Handle standard Base64 variants safely
                string base64 = input.Replace('-', '+').Replace('_', '/');
                switch (base64.Length % 4)
                {
                    case 2: base64 += "=="; break;
                    case 3: base64 += "="; break;
                }

                byte[] bytes = Convert.FromBase64String(base64);
                return Encoding.UTF8.GetString(bytes);
            }
            catch
            {
                return input; // Fallback if decoding fails
            }
        }



        protected void Application_Start(object sender, EventArgs e)
        {
            // Register jQuery for UnobtrusiveValidation
            ScriptManager.ScriptResourceMapping.AddDefinition(
                "jquery",
                new ScriptResourceDefinition
                {
                    Path = "~/Scripts/jquery-3.6.0.min.js",   // your local jQuery path
                    DebugPath = "~/Scripts/jquery-3.6.0.js",
                    CdnPath = "https://ajax.googleapis.com/ajax/libs/jquery/3.6.0/jquery.min.js",
                    CdnDebugPath = "https://ajax.googleapis.com/ajax/libs/jquery/3.6.0/jquery.js",
                    CdnSupportsSecureConnection = true,
                    LoadSuccessExpression = "window.jQuery"
                }
            );
        }

        #region OWNER GRID

        private void LoadMainGrid(string cpid)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(conStringPaytrack))
            {
                string sql = @"
        SELECT DISTINCT
            a.CPID,
            ISNULL(k.Name, a.CustomerName) as Name,
            ISNULL(ISNULL(k.PAddress1,'') + ' ' + ISNULL(k.PAddress2,''), '') AS FullAddress,
            a.PlotNo,
            pm.Zone
        FROM [PMS].[dbo].[CP_tblPlotCustomerAssignment] a
        LEFT JOIN vwGetKYCDetails k ON a.CPID = k.CPID
        LEFT JOIN [PMS].[dbo].[PR_PlotMaster] pm ON a.PlotID = pm.PlotID
        WHERE a.CPID = @CPID
        AND a.IsActive = 1";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@CPID", cpid);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            rptMain.DataSource = dt;
            rptMain.DataBind();
        }



        private void LoadNomineeGridFromView(string cpid)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(conStringPaytrack))
            {
                string sql = @"SELECT 
                    NomID,
                    CPID,
                    Name,
                    Relation,
                    Mobile,
                    Email,
                    Address1,
                    Address2,
                    CityID,
                    Pin,
                    Tel1,
                    Tel2,
                    FoodPref,
                    DOM,
                    DOB,
                    Type,
                    Remarks
                    FROM [PMS].[dbo].[PR_Nominee]
                    WHERE CPID=@CPID";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@CPID", cpid);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            // Store in ViewState for later use
            ViewState["NomineeData"] = dt;
        }

        private void LoadOwnerGridFromView(string cpid)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(conStringPaytrack))
            {
                string sql = @"SELECT 
                    OwnerID,
                    CPID,
                    PlotNo,
                    Title,
                    OwnerName as Name,
                    EmailID as PEmail,
                    [Alternate EmailID] as CEmail,
                    PMobile,
                    [Whatsapp Number] as Whatsapp,
                    [Relationship],
                    IsCMO_Inv_Pay as IsCity,
                    IsWater_Inv_Pay as IsWater,
                    IsGeneralComu as IsGeneral,
                    isOTPVerify
                    FROM [PMS].[dbo].[CP_OwnerMaster]
                    WHERE CPID=@CPID";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@CPID", cpid);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            // Ensure boolean columns exist with proper data types
            if (!dt.Columns.Contains("IsCity"))
                dt.Columns.Add("IsCity", typeof(bool));
            if (!dt.Columns.Contains("IsWater"))
                dt.Columns.Add("IsWater", typeof(bool));
            if (!dt.Columns.Contains("IsGeneral"))
                dt.Columns.Add("IsGeneral", typeof(bool));

            foreach (DataRow r in dt.Rows)
            {
                // Handle potential null values for Title and Relationship
                if (r["Title"] == DBNull.Value || string.IsNullOrEmpty(r["Title"].ToString()))
                    r["Title"] = "Mr";
                if (r["Relationship"] == DBNull.Value || string.IsNullOrEmpty(r["Relationship"].ToString()))
                    r["Relationship"] = "Self";

                // Handle potential null values for boolean fields
                if (r["IsCity"] == DBNull.Value)
                    r["IsCity"] = false;
                if (r["IsWater"] == DBNull.Value)
                    r["IsWater"] = false;
                if (r["IsGeneral"] == DBNull.Value)
                    r["IsGeneral"] = false;

                // Set defaults if values are null
                if (r["Whatsapp"] == DBNull.Value || string.IsNullOrEmpty(r["Whatsapp"].ToString()))
                    r["Whatsapp"] = r["PMobile"];

                // Handle isOTPVerify field - ensure it exists and has proper value
                if (r["isOTPVerify"] == DBNull.Value)
                    r["isOTPVerify"] = false;
            }

            rptOwners.DataSource = dt;
            rptOwners.DataBind();

            // Set visibility of cancel buttons for existing rows and add verification status
            foreach (RepeaterItem item in rptOwners.Items)
            {
                if (item.ItemType == ListItemType.Item || item.ItemType == ListItemType.AlternatingItem)
                {
                    HiddenField hdnOwnerID = (HiddenField)item.FindControl("hdnOwnerID");
                    System.Web.UI.HtmlControls.HtmlButton btnCancel =
     (System.Web.UI.HtmlControls.HtmlButton)item.FindControl("btnCancelOwner");

                    if (btnCancel != null)
                    {
                        // Show cancel button only for new rows (rows without OwnerID)
                        if (string.IsNullOrEmpty(hdnOwnerID?.Value))
                        {
                            btnCancel.Visible = true;
                        }
                        else
                        {
                            btnCancel.Visible = false;
                        }
                    }

                    // Add verification status to the owner name textbox
                    TextBox txtOwnerName = (TextBox)item.FindControl("txtOwnerName");
                    if (txtOwnerName != null && dt.Rows[item.ItemIndex]["isOTPVerify"] != DBNull.Value)
                    {
                        bool isVerified = Convert.ToBoolean(dt.Rows[item.ItemIndex]["isOTPVerify"]);
                        txtOwnerName.Attributes["data-is-verified"] = isVerified.ToString().ToLower();

                        // Also add the verification status to the row itself
                        HtmlTableRow row = (HtmlTableRow)item.FindControl("ownerRow");
                        if (row != null)
                        {
                            row.Attributes["data-is-verified"] = isVerified.ToString().ToLower();
                        }
                    }
                }
            }
        }

        #endregion

        #region MOBILE OTP LOGIC

        private string GetOwnerType() => PRIMARY_OWNER;

        private string GenerateOTP()
        {
            Random random = new Random();
            return random.Next(100000, 999999).ToString();
        }

        private bool SendWhatsAppOTP(string mobile, string otp, string customerName = "Customer")
        {
            try
            {
                var client = new RestClient("https://app.11za.in/apis/template/sendTemplate/");
                var request = new RestRequest()
                {
                    Method = Method.Post,
                    AlwaysMultipartFormData = true
                };

                // Format the OTP message
                string otpMessage =
                    $"Your ECS KYC Verification OTP is: *{otp}*\n\n" +
                    $"This OTP is valid for 15 minutes. Please do not share this OTP with anyone.\n\n" +
                    $"For assistance, contact our support team.\n\n" +
                    $"Warm regards,\nAamby Valley City";

                request.AddParameter("authToken", "U2FsdGVkX1+VEZYKxvEPTx63yisXg8l8EamjbJWmgUQGrC36whtEcmuGlhIlsoWRgFNIa1f07Raj7TwF91LAOH9I+2uTV5Py2FV/oV4A6OpW4s3GWpt2TNAa3+0TYZ8tj5xlfpJ7kRoUTe0HsYt9PrPrBCZD9LFTl6eu51ItXBwXoFYmtwRb4DamTPM3LjTe");
                request.AddParameter("originWebsite", "https://www.aambyvalley.com/");
                // request.AddParameter("sendto", FormatMobileWithCountryCode(mobile));
                // for testing
                request.AddParameter("sendto", FormatMobileWithCountryCode("7887718325"));
                request.AddParameter("templateName", "textonly");
                request.AddParameter("language", "en");
                request.AddParameter("data[0]", customerName);
                request.AddParameter("data[1]", otpMessage);

                var response = client.Execute(request);
                return response.IsSuccessful;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error sending WhatsApp OTP: " + ex.Message);
                return false;
            }
        }

        private void SaveOTPToDatabase(string cpid, string mobile, string otp)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conStringPaytrack))
                {
                    con.Open();
                    string insert = @"INSERT INTO OTPMaster 
                              (CPID, OwnerType, Mobile, MobileOTP, CreateDate, 
                               MobileVerified, AttemptCount, VerifiedDate, ExpiresAt, IsActive) 
                              VALUES 
                              (@CPID, @OwnerType, @Mobile, @MobileOTP, GETDATE(), 
                               0, 0, NULL, @ExpiresAt, 1)";

                    using (SqlCommand cmd = new SqlCommand(insert, con))
                    {
                        cmd.Parameters.AddWithValue("@CPID", cpid);
                        cmd.Parameters.AddWithValue("@OwnerType", GetOwnerType());
                        cmd.Parameters.AddWithValue("@Mobile", mobile);
                        cmd.Parameters.AddWithValue("@MobileOTP", otp);
                        cmd.Parameters.AddWithValue("@ExpiresAt", DateTime.Now.AddMinutes(15)); // 15 minutes expiry
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error saving OTP to database: " + ex.Message);
            }
        }

        private bool VerifyOTPFromDatabase(string cpid, string mobile, string enteredOTP)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conStringPaytrack))
                {
                    con.Open();
                    string query = @"SELECT TOP 1 OTPId, MobileOTP, MobileVerified, ExpiresAt 
                             FROM OTPMaster 
                             WHERE CPID=@CPID AND Mobile=@Mobile AND IsActive=1 
                             ORDER BY OTPId DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@CPID", cpid);
                        cmd.Parameters.AddWithValue("@Mobile", mobile);

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                string storedOtp = dr["MobileOTP"].ToString();
                                DateTime expiry = Convert.ToDateTime(dr["ExpiresAt"]);

                                // Check if OTP is expired
                                if (DateTime.Now > expiry)
                                {
                                    return false; // OTP expired
                                }

                                // Check if OTP matches
                                if (storedOtp == enteredOTP)
                                {
                                    dr.Close();
                                    // Update verification status
                                    string update = "UPDATE OTPMaster SET MobileVerified=1, VerifiedDate=GETDATE() WHERE CPID=@CPID AND Mobile=@Mobile AND MobileOTP=@OTP";
                                    using (SqlCommand cmdUpdate = new SqlCommand(update, con))
                                    {
                                        cmdUpdate.Parameters.AddWithValue("@CPID", cpid);
                                        cmdUpdate.Parameters.AddWithValue("@Mobile", mobile);
                                        cmdUpdate.Parameters.AddWithValue("@OTP", enteredOTP);
                                        cmdUpdate.ExecuteNonQuery();
                                    }
                                    return true; // OTP verified successfully
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error verifying OTP: " + ex.Message);
            }
            return false;
        }

        // Static helper methods removed - using server-side postbacks instead

        // Old Repeater Command implementation removed - using AJAX WebMethods instead

        #region SERVER-SIDE OTP HANDLERS

        protected void btnSendOTP_Click(object sender, EventArgs e)
        {
            try
            {
                Button btnSend = (Button)sender;
                RepeaterItem item = (RepeaterItem)btnSend.NamingContainer;

                // Get controls from the repeater item
                TextBox txtContact = (TextBox)item.FindControl("txtOwnerContact");
                TextBox txtOTP = (TextBox)item.FindControl("txtOTP");
                Button btnVerify = (Button)item.FindControl("btnVerifyOTP");
                Label lblStatus = (Label)item.FindControl("lblOTPStatus");

                string mobile = "9354898618"; // Testing fixed mobile number
                string cpid = ViewState["CPID"]?.ToString();

                // Validate mobile number
                if (string.IsNullOrEmpty(mobile))
                {
                    if (lblStatus != null)
                        lblStatus.Text = "Please enter a mobile number first.";
                    return;
                }

                if (mobile.Length != 10 || !mobile.All(char.IsDigit))
                {
                    if (lblStatus != null)
                        lblStatus.Text = "Please enter a valid 10-digit mobile number.";
                    return;
                }

                // Generate OTP
                string otp = GenerateOTP();

                // Save OTP to database
                SaveOTPToDatabase(cpid, mobile, otp);

                // Send OTP via WhatsApp
                bool sent = SendWhatsAppOTP(mobile, otp);

                if (sent)
                {
                    // Show OTP input group using ClientScript
                    string script = $"document.getElementById('otpGroup{item.ItemIndex}').style.display = 'flex';";
                    ClientScript.RegisterStartupScript(this.GetType(), "showOTPGroup" + item.ItemIndex, script, true);

                    // Show success message
                    if (lblStatus != null)
                    {
                        lblStatus.Text = "OTP sent successfully! Please check your WhatsApp.";
                        lblStatus.CssClass = "text-success";
                    }

                    // Change button text
                    btnSend.Text = "Resend OTP";
                }
                else
                {
                    if (lblStatus != null)
                    {
                        lblStatus.Text = "Failed to send OTP. Please try again.";
                        lblStatus.CssClass = "text-danger";
                    }
                }
            }
            catch (Exception ex)
            {
                // Log error
                System.Diagnostics.Debug.WriteLine("Error in btnSendOTP_Click: " + ex.Message);

                // Show error to user
                RepeaterItem item = (RepeaterItem)((Button)sender).NamingContainer;
                Label lblStatus = (Label)item.FindControl("lblOTPStatus");
                if (lblStatus != null)
                {
                    lblStatus.Text = "Error sending OTP. Please try again.";
                    lblStatus.CssClass = "text-danger";
                }
            }
        }

        protected void btnVerifyOTP_Click(object sender, EventArgs e)
        {
            try
            {
                Button btnVerify = (Button)sender;
                RepeaterItem item = (RepeaterItem)btnVerify.NamingContainer;

                // Get controls from the repeater item
                TextBox txtContact = (TextBox)item.FindControl("txtOwnerContact");
                TextBox txtOTP = (TextBox)item.FindControl("txtOTP");
                Button btnSend = (Button)item.FindControl("btnSendOTP");
                Label lblStatus = (Label)item.FindControl("lblOTPStatus");

                string mobile = "9172887602"; // Testing fixed mobile number
                string enteredOTP = txtOTP?.Text.Trim();
                string cpid = ViewState["CPID"]?.ToString();

                // Validate inputs
                if (string.IsNullOrEmpty(enteredOTP))
                {
                    if (lblStatus != null)
                        lblStatus.Text = "Please enter the OTP.";
                    return;
                }

                if (enteredOTP.Length != 6 || !enteredOTP.All(char.IsDigit))
                {
                    if (lblStatus != null)
                        lblStatus.Text = "Please enter a valid 6-digit OTP.";
                    return;
                }

                // Verify OTP
                bool isValid = VerifyOTPFromDatabase(cpid, mobile, enteredOTP);

                if (isValid)
                {
                    // Success - disable inputs and show success message
                    if (txtContact != null) txtContact.ReadOnly = true;
                    if (txtOTP != null) txtOTP.ReadOnly = true;
                    if (btnSend != null) btnSend.Enabled = false;
                    if (btnVerify != null) btnVerify.Enabled = false;

                    if (lblStatus != null)
                    {
                        lblStatus.Text = "Mobile number verified successfully!";
                        lblStatus.CssClass = "text-success";
                    }

                    // Register client script to update UI after postback
                    string script = "var __timer__ = setInterval(function() { if (typeof markOTPVerified !== 'undefined') { clearInterval(__timer__); markOTPVerified(null); } }, 100);";
                    ClientScript.RegisterStartupScript(this.GetType(), "markOTPVerified" + item.ItemIndex, script, true);
                }
                else
                {
                    if (lblStatus != null)
                    {
                        lblStatus.Text = "Invalid or expired OTP. Please try again.";
                        lblStatus.CssClass = "text-danger";
                    }

                    // Clear the OTP field and focus
                    if (txtOTP != null)
                    {
                        txtOTP.Text = "";
                        txtOTP.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                // Log error
                System.Diagnostics.Debug.WriteLine("Error in btnVerifyOTP_Click: " + ex.Message);

                // Show error to user
                RepeaterItem item = (RepeaterItem)((Button)sender).NamingContainer;
                Label lblStatus = (Label)item.FindControl("lblOTPStatus");
                if (lblStatus != null)
                {
                    lblStatus.Text = "Error verifying OTP. Please try again.";
                    lblStatus.CssClass = "text-danger";
                }
            }
        }

        #endregion

        #region EMAIL OTP LOGIC

        private bool SendEmailOTP(string email, string otp)
        {
            try
            {
                System.Net.Mail.MailMessage mailMessage = new System.Net.Mail.MailMessage();
                mailMessage.From = new MailAddress(FromEmailid, "OTP Verification - Aamby Valley");
                mailMessage.To.Add(email);
                mailMessage.Subject = "Your Email Verification OTP";

                StringBuilder emailBody = new StringBuilder();
                emailBody.Append("<html><body style='font-family: Arial, sans-serif;'>");
                emailBody.Append("<p>Dear User,<br/><br/></p>");
                emailBody.Append($"<p>Your ECS KYC Email Verification OTP is: <strong>{otp}</strong></p>");
                emailBody.Append("<p>This OTP is valid for 15 minutes. Please do not share this OTP with anyone.</p><br/>");
                emailBody.Append("<p>For assistance, contact our support team.</p>");
                emailBody.Append("<p>Warm regards,<br/><strong>Team Aamby Valley City</strong></p>");
                emailBody.Append("</body></html>");

                mailMessage.Body = emailBody.ToString();
                mailMessage.IsBodyHtml = true;

                SmtpClient smtp = new SmtpClient();
                smtp.Host = HostAdd;
                smtp.EnableSsl = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                NetworkCredential NetworkCred = new NetworkCredential();
                NetworkCred.UserName = mailMessage.From.Address;
                NetworkCred.Password = Pass;
                smtp.Credentials = NetworkCred;
                smtp.Port = 25;

                smtp.Send(mailMessage);
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error sending Email OTP: " + ex.Message);
                return false;
            }
        }

        private void SaveEmailOTPToDatabase(string cpid, string email, string otp)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conStringPaytrack))
                {
                    con.Open();
                    // Updated to not use 'Email' column since it's missing in OTPMaster
                    string insert = @"INSERT INTO OTPMaster 
                              (CPID, OwnerType, EmailOTP, CreateDate, 
                               EmailVerified, AttemptCount, VerifiedDate, ExpiresAt, IsActive) 
                              VALUES 
                              (@CPID, @OwnerType, @EmailOTP, GETDATE(), 
                               0, 0, NULL, @ExpiresAt, 1)";

                    using (SqlCommand cmd = new SqlCommand(insert, con))
                    {
                        cmd.Parameters.AddWithValue("@CPID", cpid);
                        cmd.Parameters.AddWithValue("@OwnerType", GetOwnerType());
                        cmd.Parameters.AddWithValue("@EmailOTP", otp);
                        cmd.Parameters.AddWithValue("@ExpiresAt", DateTime.Now.AddMinutes(15)); // 15 minutes expiry
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error saving Email OTP to database: " + ex.Message);
            }
        }

        private bool VerifyEmailOTPFromDatabase(string cpid, string email, string enteredOTP)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conStringPaytrack))
                {
                    con.Open();
                    string query = @"SELECT TOP 1 OTPId, EmailOTP, EmailVerified, ExpiresAt 
                             FROM OTPMaster 
                             WHERE CPID=@CPID AND IsActive=1 AND EmailOTP IS NOT NULL
                             ORDER BY OTPId DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@CPID", cpid);

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                string storedOtp = dr["EmailOTP"]?.ToString();
                                DateTime expiry = Convert.ToDateTime(dr["ExpiresAt"]);

                                if (DateTime.Now > expiry)
                                    return false;

                                if (storedOtp == enteredOTP)
                                {
                                    dr.Close();
                                    string update = "UPDATE OTPMaster SET EmailVerified=1, VerifiedDate=GETDATE() WHERE CPID=@CPID AND EmailOTP=@OTP";
                                    using (SqlCommand cmdUpdate = new SqlCommand(update, con))
                                    {
                                        cmdUpdate.Parameters.AddWithValue("@CPID", cpid);
                                        cmdUpdate.Parameters.AddWithValue("@OTP", enteredOTP);
                                        cmdUpdate.ExecuteNonQuery();
                                    }
                                    return true;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error verifying Email OTP: " + ex.Message);
            }
            return false;
        }

        protected void btnSendEmailOTP_Click(object sender, EventArgs e)
        {
            try
            {
                Button btnSend = (Button)sender;
                RepeaterItem item = (RepeaterItem)btnSend.NamingContainer;

                TextBox txtEmail = (TextBox)item.FindControl("txtEmail");
                TextBox txtOTP = (TextBox)item.FindControl("txtEmailOTP");
                Button btnVerify = (Button)item.FindControl("btnVerifyEmailOTP");
                Label lblStatus = (Label)item.FindControl("lblEmailOTPStatus");

                string email = "sudheer.ej@aambyvalley.com"; // Testing fixed email address
                string cpid = ViewState["CPID"]?.ToString();

                if (string.IsNullOrEmpty(email))
                {
                    if (lblStatus != null) lblStatus.Text = "Please enter an email address first.";
                    return;
                }

                string otp = GenerateOTP();

                bool sent = SendEmailOTP(email, otp);

                if (sent)
                {
                    SaveEmailOTPToDatabase(cpid, email, otp);

                    string script = $"document.getElementById('emailOtpGroup{item.ItemIndex}').style.display = 'flex';";
                    ClientScript.RegisterStartupScript(this.GetType(), "showEmailOTPGroup" + item.ItemIndex, script, true);

                    if (lblStatus != null)
                    {
                        lblStatus.Text = "OTP sent successfully! Please check your Email.";
                        lblStatus.CssClass = "text-success";
                    }

                    btnSend.Text = "Resend OTP";
                }
                else
                {
                    if (lblStatus != null)
                    {
                        lblStatus.Text = "Failed to send OTP to email. Please try again.";
                        lblStatus.CssClass = "text-danger";
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in btnSendEmailOTP_Click: " + ex.Message);
                RepeaterItem item = (RepeaterItem)((Button)sender).NamingContainer;
                Label lblStatus = (Label)item.FindControl("lblEmailOTPStatus");
                if (lblStatus != null)
                {
                    lblStatus.Text = "Error sending OTP. Please try again.";
                    lblStatus.CssClass = "text-danger";
                }
            }
        }

        protected void btnVerifyEmailOTP_Click(object sender, EventArgs e)
        {
            try
            {
                Button btnVerify = (Button)sender;
                RepeaterItem item = (RepeaterItem)btnVerify.NamingContainer;

                TextBox txtEmail = (TextBox)item.FindControl("txtEmail");
                TextBox txtOTP = (TextBox)item.FindControl("txtEmailOTP");
                Button btnSend = (Button)item.FindControl("btnSendEmailOTP");
                Label lblStatus = (Label)item.FindControl("lblEmailOTPStatus");

                string email = "smahima470@gmail.com"; // Testing fixed email address
                string enteredOTP = txtOTP?.Text.Trim();
                string cpid = ViewState["CPID"]?.ToString();

                if (string.IsNullOrEmpty(enteredOTP))
                {
                    if (lblStatus != null) lblStatus.Text = "Please enter the OTP.";
                    return;
                }

                if (enteredOTP.Length != 6 || !enteredOTP.All(char.IsDigit))
                {
                    if (lblStatus != null) lblStatus.Text = "Please enter a valid 6-digit OTP.";
                    return;
                }

                bool isValid = VerifyEmailOTPFromDatabase(cpid, email, enteredOTP);

                if (isValid)
                {
                    if (txtEmail != null) txtEmail.ReadOnly = true;
                    if (txtOTP != null) txtOTP.ReadOnly = true;
                    if (btnSend != null) btnSend.Enabled = false;
                    if (btnVerify != null) btnVerify.Enabled = false;

                    if (lblStatus != null)
                    {
                        lblStatus.Text = "Email verified successfully!";
                        lblStatus.CssClass = "text-success";
                    }

                    string script = "var __timer2__ = setInterval(function() { if (typeof markEmailOTPVerified !== 'undefined') { clearInterval(__timer2__); markEmailOTPVerified(null); } }, 100);";
                    ClientScript.RegisterStartupScript(this.GetType(), "markEmailOTPVerified" + item.ItemIndex, script, true);
                }
                else
                {
                    if (lblStatus != null)
                    {
                        lblStatus.Text = "Invalid or expired OTP.";
                        lblStatus.CssClass = "text-danger";
                    }

                    if (txtOTP != null)
                    {
                        txtOTP.Text = "";
                        txtOTP.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in btnVerifyEmailOTP_Click: " + ex.Message);
                RepeaterItem item = (RepeaterItem)((Button)sender).NamingContainer;
                Label lblStatus = (Label)item.FindControl("lblEmailOTPStatus");
                if (lblStatus != null)
                {
                    lblStatus.Text = "Error verifying OTP.";
                    lblStatus.CssClass = "text-danger";
                }
            }
        }

        #endregion

        #endregion
        protected void btnFinalSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                string cpid = ViewState["CPID"]?.ToString();
                if (string.IsNullOrEmpty(cpid))
                    throw new Exception("CPID not found.");

                // Check if at least one Owner or Staff record exists
                if (!HasOwnerOrStaffRecords(cpid))
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "alert",
                        "alert('Please save at least one Owner OR Staff/Internal Contact before final submission.');", true);
                    return;
                }

                // Save all data
                SaveOwners();
                //  SaveNominees();
                //  SaveStaff();

                ClientScript.RegisterStartupScript(this.GetType(), "alert",
                    "alert('All data saved successfully!');", true);
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert",
                    $"alert('Error saving data: {ex.Message}');", true);
            }
        }

        private bool HasOwnerOrStaffRecords(string cpid)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conStringPaytrack))
                {
                    con.Open();

                    // Check if at least one Owner exists
                    string ownerQuery = @"SELECT COUNT(*) FROM [PMS].[dbo].[CP_OwnerMaster] 
                                          WHERE CPID = @CPID";
                    using (SqlCommand cmd = new SqlCommand(ownerQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@CPID", cpid);
                        object ownerCount = cmd.ExecuteScalar();
                        if (ownerCount != null && int.TryParse(ownerCount.ToString(), out int owners) && owners > 0)
                        {
                            return true; // At least one owner exists
                        }
                    }

                    // Check if at least one Staff record exists
                    string staffQuery = @"SELECT COUNT(*) FROM [PMS].[dbo].[CP_StaffMaster] 
                                          WHERE CPID = @CPID";
                    using (SqlCommand cmd = new SqlCommand(staffQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@CPID", cpid);
                        object staffCount = cmd.ExecuteScalar();
                        if (staffCount != null && int.TryParse(staffCount.ToString(), out int staff) && staff > 0)
                        {
                            return true; // At least one staff exists
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error checking owner/staff records: " + ex.Message);
                // If there's an error, we'll be lenient and allow the submission
                return true;
            }

            // Neither owner nor staff records found
            return false;
        }

        protected void btnSaveOwnerSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                // Get values from the hidden fields
                string ownerNameVal = ownerName.Value;
                string ownerTitleVal = ownerTitle.Value;
                string ownerRelationshipVal = ownerRelationship.Value;
                string ownerContactVal = ownerContact.Value;
                string ownerWhatsappVal = ownerWhatsapp.Value;
                string ownerEmailVal = ownerEmail.Value;
                string ownerAltEmailVal = ownerAltEmail.Value;
                bool ownerCityVal = ownerCity.Value == "true";
                bool ownerWaterVal = ownerWater.Value == "true";
                bool ownerGeneralVal = ownerGeneral.Value == "true";
                string ownerIDVal = ownerID.Value;
                string cpid = ViewState["CPID"]?.ToString();

                if (string.IsNullOrEmpty(cpid))
                    throw new Exception("CPID not found. Cannot save owner.");

                // Fetch previous owner data for comparison BEFORE saving
                Dictionary<string, string> previousData = new Dictionary<string, string>();
                bool isNewOwner = string.IsNullOrEmpty(ownerIDVal) || ownerIDVal == "0";

                if (!isNewOwner)
                {
                    previousData = GetPreviousOwnerData(ownerIDVal);
                }

                // Save the owner data to database
                SaveSingleOwner(cpid, ownerIDVal, ownerTitleVal, ownerNameVal, ownerRelationshipVal,
                                ownerContactVal, ownerWhatsappVal, ownerEmailVal, ownerAltEmailVal,
                                ownerCityVal, ownerWaterVal, ownerGeneralVal);

                // Reload the owner grid to show updated data
                LoadOwnerGridFromView(cpid);

                // Send notification emails with previous vs new data comparison
                try
                {
                    SendOwnerNotificationEmails(cpid, ownerIDVal, ownerNameVal, ownerTitleVal, ownerRelationshipVal,
                                              ownerContactVal, ownerWhatsappVal, ownerEmailVal, ownerAltEmailVal,
                                              ownerCityVal, ownerWaterVal, ownerGeneralVal, previousData);
                }
                catch (Exception emailEx)
                {
                    // Log email error but don't fail the save operation
                    System.Diagnostics.Debug.WriteLine("Warning: Email notification failed: " + emailEx.Message);
                }

                // Show success message
                ClientScript.RegisterStartupScript(this.GetType(), "alert",
                    "alert('Owner details saved successfully!');", true);
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert",
                    $"alert('Error saving owner: {ex.Message}');", true);
            }
        }

        #region SAVE METHODS

        private void SaveSingleOwner(string cpid, string ownerID, string title, string name,
                                    string relationship, string contact, string whatsapp,
                                    string email, string altEmail, bool city, bool water, bool general)
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(name))
                throw new Exception("Owner Name is required.");

            if (string.IsNullOrWhiteSpace(title))
                throw new Exception("Title is required.");

            if (string.IsNullOrWhiteSpace(relationship))
                throw new Exception("Relationship is required.");

            if (string.IsNullOrWhiteSpace(contact) || contact.Length != 10 || !contact.All(char.IsDigit))
                throw new Exception("Invalid Contact number. Must be 10 digits.");

            if (!string.IsNullOrWhiteSpace(email))
            {
                try
                {
                    var mail = new System.Net.Mail.MailAddress(email);
                }
                catch
                {
                    throw new Exception("Invalid Email format.");
                }
            }

            if (!string.IsNullOrWhiteSpace(altEmail))
            {
                try
                {
                    var mail = new System.Net.Mail.MailAddress(altEmail);
                }
                catch
                {
                    throw new Exception("Invalid Alternate Email format.");
                }
            }

            // Set default WhatsApp if not provided
            if (string.IsNullOrWhiteSpace(whatsapp))
                whatsapp = contact;

            // Check if this is an update to an existing owner
            bool isExisting = IsExistingOwner(ownerID);

            // For existing owners, check if they were previously verified
            bool wasPreviouslyVerified = false;
            if (isExisting)
            {
                wasPreviouslyVerified = CheckOTPVerificationStatus(cpid, contact);
            }

            // Check OTP verification status
            bool isOTPVerified = CheckOTPVerificationStatus(cpid, contact);

            string sqlQuery;
            bool newVerificationStatus;
            if (IsExistingOwner(ownerID))
            {
                // UPDATE existing record
                // If contact number changed, verification status should be reset
                string contactChangedCheck = @"SELECT PMobile FROM [PMS].[dbo].[CP_OwnerMaster] WHERE OwnerID = @OwnerID";
                string currentContact = "";

                using (SqlConnection conCheck = new SqlConnection(conStringPaytrack))
                {
                    conCheck.Open();
                    using (SqlCommand cmdCheck = new SqlCommand(contactChangedCheck, conCheck))
                    {
                        cmdCheck.Parameters.AddWithValue("@OwnerID", ownerID);
                        object result = cmdCheck.ExecuteScalar();
                        if (result != null)
                        {
                            currentContact = result.ToString();
                        }
                    }
                }

                bool contactChanged = currentContact != contact;
                newVerificationStatus = contactChanged ? false : (wasPreviouslyVerified || isOTPVerified);

                sqlQuery = @"UPDATE [PMS].[dbo].[CP_OwnerMaster] SET
                            OwnerName = @Name,
                            Title = @Title,
                            Relationship = @Relationship,
                            PMobile = @Contact,
                            [Whatsapp Number] = @Whatsapp,
                            EmailID = @Email,
                            [Alternate EmailID] = @AltEmail,
                            IsCMO_Inv_Pay = @City,
                            IsWater_Inv_Pay = @Water,
                            IsGeneralComu = @General,
                            isOTPVerify = @IsOTPVerified
                            WHERE OwnerID = @OwnerID";
            }
            else
            {
                // INSERT new record
                newVerificationStatus = isOTPVerified;
                sqlQuery = @"INSERT INTO [PMS].[dbo].[CP_OwnerMaster]
                            (CPID, PlotNo, OwnerName, Title, Relationship, PMobile, [Whatsapp Number], 
                            EmailID, [Alternate EmailID], IsCMO_Inv_Pay, IsWater_Inv_Pay, IsGeneralComu, isOTPVerify, CreatedDate)
                            VALUES
                            (@CPID, @PlotNo, @Name, @Title, @Relationship, @Contact, @Whatsapp, @Email, @AltEmail, @City, @Water, @General, @IsOTPVerified, GETDATE())";
            }

            using (SqlConnection con = new SqlConnection(conStringPaytrack))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(sqlQuery, con))
                {
                    cmd.Parameters.AddWithValue("@CPID", cpid);
                    cmd.Parameters.AddWithValue("@Title", title);
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Relationship", relationship);
                    cmd.Parameters.AddWithValue("@Contact", contact);
                    cmd.Parameters.AddWithValue("@Whatsapp", whatsapp);
                    cmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(email) ? (object)DBNull.Value : email);
                    cmd.Parameters.AddWithValue("@AltEmail", string.IsNullOrWhiteSpace(altEmail) ? (object)DBNull.Value : altEmail);
                    cmd.Parameters.AddWithValue("@City", city ? 1 : 0);
                    cmd.Parameters.AddWithValue("@Water", water ? 1 : 0);
                    cmd.Parameters.AddWithValue("@General", general ? 1 : 0);
                    cmd.Parameters.AddWithValue("@IsOTPVerified", newVerificationStatus ? 1 : 0);

                    // Get plot number for the CPID
                    string plotNo = GetPlotNoForCPID(cpid);
                    cmd.Parameters.AddWithValue("@PlotNo", string.IsNullOrWhiteSpace(plotNo) ? (object)DBNull.Value : plotNo);

                    // Add OwnerID parameter if updating
                    if (IsExistingOwner(ownerID))
                    {
                        cmd.Parameters.AddWithValue("@OwnerID", ownerID);
                    }

                    cmd.ExecuteNonQuery();
                }
            }
        }

        protected void SaveOwners()
        {
            string cpid = ViewState["CPID"]?.ToString();
            if (string.IsNullOrEmpty(cpid))
                throw new Exception("CPID not found. Cannot save owners.");

            // Process each row in the repeater
            foreach (RepeaterItem item in rptOwners.Items)
            {
                if (item.ItemType == ListItemType.Item || item.ItemType == ListItemType.AlternatingItem)
                {
                    // Get controls from the current row
                    HiddenField hdnOwnerID = (HiddenField)item.FindControl("hdnOwnerID");
                    DropDownList ddlTitle = (DropDownList)item.FindControl("ddlTitle");
                    TextBox txtOwnerName = (TextBox)item.FindControl("txtOwnerName");
                    TextBox txtRelationship = (TextBox)item.FindControl("txtRelationship");
                    TextBox txtOwnerContact = (TextBox)item.FindControl("txtOwnerContact");
                    TextBox txtWhatsapp = (TextBox)item.FindControl("txtWhatsapp");
                    TextBox txtEmail = (TextBox)item.FindControl("txtEmail");
                    TextBox txtAltEmail = (TextBox)item.FindControl("txtAltEmail");
                    CheckBox chkCity = (CheckBox)item.FindControl("chkCity");
                    CheckBox chkWater = (CheckBox)item.FindControl("chkWater");
                    CheckBox chkGeneral = (CheckBox)item.FindControl("chkGeneral");

                    // Get values
                    string ownerId = hdnOwnerID?.Value ?? "";
                    string title = ddlTitle?.SelectedValue ?? "";
                    string name = txtOwnerName?.Text.Trim() ?? "";
                    string relationship = txtRelationship?.Text.Trim() ?? "";
                    string contact = txtOwnerContact?.Text.Trim() ?? "";
                    string whatsapp = txtWhatsapp?.Text.Trim() ?? "";
                    string email = txtEmail?.Text.Trim() ?? "";
                    string altEmail = txtAltEmail?.Text.Trim() ?? "";
                    bool city = chkCity?.Checked == true;
                    bool water = chkWater?.Checked == true;
                    bool general = chkGeneral?.Checked == true;

                    // ----- VALIDATIONS -----
                    if (string.IsNullOrWhiteSpace(name))
                        throw new Exception($"Owner Name is required for row {item.ItemIndex + 1}.");

                    if (string.IsNullOrWhiteSpace(title))
                        throw new Exception($"Title is required for owner {name}.");

                    if (string.IsNullOrWhiteSpace(relationship))
                        throw new Exception($"Relationship is required for owner {name}.");

                    if (string.IsNullOrWhiteSpace(contact)
                        || contact.Length != 10 || !contact.All(char.IsDigit))
                        throw new Exception($"Invalid Contact number for owner {name}. Must be 10 digits.");

                    if (!string.IsNullOrWhiteSpace(email))
                    {
                        try
                        {
                            var mail = new System.Net.Mail.MailAddress(email);
                        }
                        catch
                        {
                            throw new Exception($"Invalid Email format for owner {name}.");
                        }
                    }

                    if (!string.IsNullOrWhiteSpace(altEmail))
                    {
                        try
                        {
                            var mail = new System.Net.Mail.MailAddress(altEmail);
                        }
                        catch
                        {
                            throw new Exception($"Invalid Alternate Email format for owner {name}.");
                        }
                    }

                    // Set default WhatsApp if not provided
                    if (string.IsNullOrWhiteSpace(whatsapp))
                        whatsapp = contact;

                    // Check if this is an update to an existing owner
                    bool isExisting = IsExistingOwner(ownerId);

                    // For existing owners, check if they were previously verified
                    bool wasPreviouslyVerified = false;
                    if (isExisting)
                    {
                        wasPreviouslyVerified = CheckOTPVerificationStatus(cpid, contact);
                    }

                    // Check OTP verification status
                    bool isOTPVerified = CheckOTPVerificationStatus(cpid, contact);

                    // For existing owners, check if contact number changed
                    bool contactChanged = false;
                    if (isExisting)
                    {
                        string contactChangedCheck = @"SELECT PMobile FROM [PMS].[dbo].[CP_OwnerMaster] WHERE OwnerID = @OwnerID";
                        string currentContact = "";

                        using (SqlConnection conCheck = new SqlConnection(conStringPaytrack))
                        {
                            conCheck.Open();
                            using (SqlCommand cmdCheck = new SqlCommand(contactChangedCheck, conCheck))
                            {
                                cmdCheck.Parameters.AddWithValue("@OwnerID", ownerId);
                                object result = cmdCheck.ExecuteScalar();
                                if (result != null)
                                {
                                    currentContact = result.ToString();
                                }
                            }
                        }

                        contactChanged = currentContact != contact;
                    }

                    bool newVerificationStatus = isExisting ? (contactChanged ? false : (wasPreviouslyVerified || isOTPVerified)) : isOTPVerified;

                    // Add isOTPVerify parameter to SQL queries
                    if (IsExistingOwner(ownerId))
                    {
                        // UPDATE existing record
                        sql = @"UPDATE [PMS].[dbo].[CP_OwnerMaster] SET
                                OwnerName = @Name,
                                Title = @Title,
                                Relationship = @Relationship,
                                PMobile = @Contact,
                                [Whatsapp Number] = @Whatsapp,
                                EmailID = @Email,
                                [Alternate EmailID] = @AltEmail,
                                IsCMO_Inv_Pay = @City,
                                IsWater_Inv_Pay = @Water,
                                IsGeneralComu = @General,
                                isOTPVerify = @IsOTPVerified
                                WHERE OwnerID = @OwnerID";
                    }
                    else
                    {
                        // INSERT new record
                        sql = @"INSERT INTO [PMS].[dbo].[CP_OwnerMaster]
                                (CPID, PlotNo, OwnerName, Title, Relationship, PMobile, [Whatsapp Number], 
                                EmailID, [Alternate EmailID], IsCMO_Inv_Pay, IsWater_Inv_Pay, IsGeneralComu, isOTPVerify, CreatedDate)
                                VALUES
                                (@CPID, @PlotNo, @Name, @Title, @Relationship, @Contact, @Whatsapp, @Email, @AltEmail, @City, @Water, @General, @IsOTPVerified, GETDATE())";
                    }

                    using (SqlConnection con = new SqlConnection(conStringPaytrack))
                    {
                        con.Open();
                        using (SqlCommand cmd = new SqlCommand(sql, con))
                        {
                            cmd.Parameters.AddWithValue("@CPID", cpid);
                            cmd.Parameters.AddWithValue("@Title", title);
                            cmd.Parameters.AddWithValue("@Name", name);
                            cmd.Parameters.AddWithValue("@Relationship", relationship);
                            cmd.Parameters.AddWithValue("@Contact", contact);
                            cmd.Parameters.AddWithValue("@Whatsapp", whatsapp);
                            cmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(email) ? (object)DBNull.Value : email);
                            cmd.Parameters.AddWithValue("@AltEmail", string.IsNullOrWhiteSpace(altEmail) ? (object)DBNull.Value : altEmail);
                            cmd.Parameters.AddWithValue("@City", city);
                            cmd.Parameters.AddWithValue("@Water", water);
                            cmd.Parameters.AddWithValue("@General", general);
                            cmd.Parameters.AddWithValue("@IsOTPVerified", newVerificationStatus ? 1 : 0);

                            // Get plot number for the CPID
                            string plotNo = GetPlotNoForCPID(cpid);
                            cmd.Parameters.AddWithValue("@PlotNo", string.IsNullOrWhiteSpace(plotNo) ? (object)DBNull.Value : plotNo);

                            // Add OwnerID parameter if updating
                            if (IsExistingOwner(ownerId))
                            {
                                cmd.Parameters.AddWithValue("@OwnerID", ownerId);
                            }

                            cmd.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Sends notification email to all owners in the CPID showing Previous vs New data comparison
        /// </summary>
        private void SendOwnerNotificationEmails(string cpid, string ownerId, string ownerName, string title,
                                                string relationship, string contact, string whatsapp,
                                                string email, string altEmail, bool city, bool water, bool general,
                                                Dictionary<string, string> previousData)
        {
            try
            {
                // Collect all email addresses from owner details
                List<string> emailAddresses = new List<string>();

                /* Commented out dynamic email fetching for testing
                // Get all owner email IDs (EmailID column only, not Alternate EmailID)
                using (SqlConnection con = new SqlConnection(conStringPaytrack))
                {
                    con.Open();
                    string query = @"SELECT DISTINCT EmailID 
                                     FROM [PMS].[dbo].[CP_OwnerMaster] 
                                     WHERE CPID = @CPID 
                                     AND EmailID IS NOT NULL 
                                     AND EmailID != ''";
                    
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@CPID", cpid);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            //while (reader.Read())
                            //{
                            //    string emailAddr = reader["EmailID"].ToString().Trim();
                            //    if (!string.IsNullOrWhiteSpace(emailAddr) && !emailAddresses.Contains(emailAddr))
                            //    {
                            //        emailAddresses.Add(emailAddr);
                            //    }
                            //}

                        }
                    }
                }
                */

                // Add test email addresses ONLY
                emailAddresses.Add("sudheer.ej@aambyvalley.com");
                emailAddresses.Add("softwareteam@aambyvalley.com");

                // If no emails found, exit silently
                if (emailAddresses.Count == 0)
                {
                    return;
                }

                bool isNewOwner = string.IsNullOrEmpty(ownerId) || ownerId == "0";

                // Build email body with comparison table
                StringBuilder emailBody = new StringBuilder();
                emailBody.Append("<html><body style='font-family: Arial, sans-serif;'>");
                emailBody.Append("<p>Dear Sir/Madam,<br/><br/></p>");

                if (!isNewOwner)
                {
                    emailBody.Append("<h3>Edit Owner Detail - " + ownerName + "</h3>");
                    emailBody.Append("<p>Owner details have been successfully updated for CPID: <strong>" + cpid + "</strong></p>");
                }
                else
                {
                    emailBody.Append("<h3>New Owner Detail - " + ownerName + "</h3>");
                    emailBody.Append("<p>Owner details have been successfully created for CPID: <strong>" + cpid + "</strong></p>");
                }

                emailBody.Append("<p><strong>Timestamp:</strong> " + DateTime.Now.ToString("dd-MMM-yyyy HH:mm:ss") + "</p><br/>");

                // Create comparison table
                emailBody.Append("<table border='1' cellpadding='8' cellspacing='0' style='border-collapse: collapse; width: 100%; margin: 15px 0;'>");
                emailBody.Append("<thead style='background-color: #4CAF50; color: white;'>");
                emailBody.Append("<tr>");
                emailBody.Append("<th style='text-align: left;'><strong>Field Name</strong></th>");
                if (!isNewOwner)
                {
                    emailBody.Append("<th style='text-align: left;'><strong>Previous Value</strong></th>");
                }
                emailBody.Append("<th style='text-align: left;'><strong>Current Value</strong></th>");
                emailBody.Append("</tr>");
                emailBody.Append("</thead>");
                emailBody.Append("<tbody>");

                // Add comparison rows - Aligned with Nominee order and phrasing
                AddTableRow(emailBody, "Name", previousData.ContainsKey("OwnerName") ? previousData["OwnerName"] : "", ownerName, isNewOwner);
                AddTableRow(emailBody, "Title", previousData.ContainsKey("Title") ? previousData["Title"] : "", title, isNewOwner);
                AddTableRow(emailBody, "Relationship", previousData.ContainsKey("Relationship") ? previousData["Relationship"] : "", relationship, isNewOwner);
                AddTableRow(emailBody, "Contact Number", previousData.ContainsKey("PMobile") ? previousData["PMobile"] : "", contact, isNewOwner);
                AddTableRow(emailBody, "WhatsApp Number", previousData.ContainsKey("Whatsapp") ? previousData["Whatsapp"] : "", whatsapp, isNewOwner);
                AddTableRow(emailBody, "Email ID", previousData.ContainsKey("EmailID") ? previousData["EmailID"] : "", email, isNewOwner);
                AddTableRow(emailBody, "Alternate Email", previousData.ContainsKey("AltEmail") ? previousData["AltEmail"] : "", altEmail, isNewOwner);
                AddTableRow(emailBody, "City Maintenance Invoice", previousData.ContainsKey("City") ? (previousData["City"].ToLower() == "true" || previousData["City"] == "1" ? "Yes" : "No") : "", city ? "Yes" : "No", isNewOwner);
                AddTableRow(emailBody, "Water Invoice", previousData.ContainsKey("Water") ? (previousData["Water"].ToLower() == "true" || previousData["Water"] == "1" ? "Yes" : "No") : "", water ? "Yes" : "No", isNewOwner);
                AddTableRow(emailBody, "General Communications", previousData.ContainsKey("General") ? (previousData["General"].ToLower() == "true" || previousData["General"] == "1" ? "Yes" : "No") : "", general ? "Yes" : "No", isNewOwner);

                emailBody.Append("</tbody>");
                emailBody.Append("</table><br/>");

                emailBody.Append("<p>If you did not authorize this update or have any questions, please contact the support team immediately.</p>");
                emailBody.Append("<p>Best regards,<br/><strong>Team Aamby Valley City</strong></p>");
                emailBody.Append("<div style='color: red; font-weight: bold; margin-top: 20px;'>This is a system generated mail, please do not reply.</div>");
                emailBody.Append("</body></html>");

                // Create mail message
                System.Net.Mail.MailMessage mailMessage = new System.Net.Mail.MailMessage();
                mailMessage.From = new MailAddress(FromEmailid, "Owner Details Update - Aamby Valley");
                if (!isNewOwner)
                {
                    mailMessage.Subject = "Edit Owner Detail - " + ownerName + " (CPID: " + cpid + ")";
                }
                else
                {
                    mailMessage.Subject = "New Owner Detail - " + ownerName + " (CPID: " + cpid + ")";
                }
                mailMessage.Body = emailBody.ToString();
                mailMessage.IsBodyHtml = true;

                // Add all recipient emails
                foreach (string emailAddr in emailAddresses)
                {
                    try
                    {
                        mailMessage.To.Add(new MailAddress(emailAddr));
                    }
                    catch
                    {
                        System.Diagnostics.Debug.WriteLine("Skipping invalid email: " + emailAddr);
                    }
                }

                // Configure SMTP
                SmtpClient smtp = new SmtpClient();
                smtp.Host = HostAdd;
                smtp.EnableSsl = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                NetworkCredential NetworkCred = new NetworkCredential();
                NetworkCred.UserName = mailMessage.From.Address;
                NetworkCred.Password = Pass;
                smtp.Credentials = NetworkCred;
                smtp.Port = 25;

                // Send email
                smtp.Send(mailMessage);

                System.Diagnostics.Debug.WriteLine("Owner notification email sent to " + emailAddresses.Count + " recipients.");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error sending owner notification email: " + ex.Message);
                throw new Exception("Error sending owner notification email: " + ex.Message);
            }
        }

        /// <summary>
        /// Fetches previous owner data from database for comparison
        /// </summary>
        private Dictionary<string, string> GetPreviousOwnerData(string ownerId)
        {
            Dictionary<string, string> previousData = new Dictionary<string, string>();
            try
            {
                using (SqlConnection con = new SqlConnection(conStringPaytrack))
                {
                    con.Open();
                    string query = @"SELECT Title, OwnerName, Relationship, PMobile, [Whatsapp Number], 
                                     EmailID, [Alternate EmailID], IsCMO_Inv_Pay, IsWater_Inv_Pay, IsGeneralComu
                                     FROM [PMS].[dbo].[CP_OwnerMaster] WHERE OwnerID = @OwnerID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@OwnerID", ownerId);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                previousData["Title"] = reader["Title"]?.ToString() ?? "";
                                previousData["OwnerName"] = reader["OwnerName"]?.ToString() ?? "";
                                previousData["Relationship"] = reader["Relationship"]?.ToString() ?? "";
                                previousData["PMobile"] = reader["PMobile"]?.ToString() ?? "";
                                previousData["Whatsapp"] = reader["Whatsapp Number"]?.ToString() ?? "";
                                previousData["EmailID"] = reader["EmailID"]?.ToString() ?? "";
                                previousData["AltEmail"] = reader["Alternate EmailID"]?.ToString() ?? "";
                                previousData["City"] = reader["IsCMO_Inv_Pay"]?.ToString() ?? "0";
                                previousData["Water"] = reader["IsWater_Inv_Pay"]?.ToString() ?? "0";
                                previousData["General"] = reader["IsGeneralComu"]?.ToString() ?? "0";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error fetching previous owner data: " + ex.Message);
            }
            return previousData;
        }

        /// <summary>
        /// Adds a table row for email comparison
        /// </summary>
        private void AddTableRow(StringBuilder emailBody, string fieldName, string previousValue, string currentValue, bool isNewRecord)
        {
            string rowColor = "";
            if (!isNewRecord && previousValue != currentValue)
            {
                rowColor = " style='background-color: #FFF3CD;'"; // Highlight changed rows
            }

            emailBody.Append("<tr" + rowColor + ">");
            emailBody.Append("<td><strong>" + fieldName + "</strong></td>");

            if (!isNewRecord)
            {
                emailBody.Append("<td>" + (string.IsNullOrEmpty(previousValue) ? "<em>Not Set</em>" : HtmlEncode(previousValue)) + "</td>");
            }

            emailBody.Append("<td>" + (string.IsNullOrEmpty(currentValue) ? "<em>Not Set</em>" : HtmlEncode(currentValue)) + "</td>");
            emailBody.Append("</tr>");
        }

        /// <summary>
        /// Simple HTML encoding to prevent injection
        /// </summary>
        private string HtmlEncode(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            return System.Web.HttpUtility.HtmlEncode(text);
        }

        /// <summary>
        /// Formats a mobile number by adding '91' prefix if it's 10 digits.
        /// If already 12 digits, returns as is.
        /// </summary>
        private string FormatMobileWithCountryCode(string mobile)
        {
            if (string.IsNullOrEmpty(mobile)) return mobile;

            // Remove non-digit characters
            string cleanMobile = new string(mobile.Where(char.IsDigit).ToArray());

            if (cleanMobile.Length == 10)
            {
                return "91" + cleanMobile;
            }
            else if (cleanMobile.Length == 12)
            {
                return cleanMobile;
            }

            return cleanMobile;
        }

        private bool IsExistingOwner(string ownerId)
        {
            // Check if OwnerID exists and is not empty/null
            return !string.IsNullOrEmpty(ownerId) && ownerId != "0" && ownerId != "";
        }

        private bool CheckOTPVerificationStatus(string cpid, string mobile)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conStringPaytrack))
                {
                    con.Open();
                    string query = @"SELECT TOP 1 isOTPVerify 
                                     FROM [PMS].[dbo].[CP_OwnerMaster] 
                                     WHERE CPID = @CPID AND PMobile = @Mobile 
                                     ORDER BY CreatedDate DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@CPID", cpid);
                        cmd.Parameters.AddWithValue("@Mobile", mobile);

                        object result = cmd.ExecuteScalar();
                        return result != null && Convert.ToInt32(result) == 1;
                    }
                }
            }
            catch
            {
                // If there's any error checking OTP status, assume not verified
                return false;
            }
        }

        private bool CheckOTPVerificationStatusForOwner(string ownerId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conStringPaytrack))
                {
                    con.Open();
                    string query = @"SELECT isOTPVerify 
                                     FROM [PMS].[dbo].[CP_OwnerMaster] 
                                     WHERE OwnerID = @OwnerID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@OwnerID", ownerId);

                        object result = cmd.ExecuteScalar();
                        return result != null && Convert.ToInt32(result) == 1;
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        private void UpdateOTPVerificationStatus(string ownerId, bool isVerified)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conStringPaytrack))
                {
                    con.Open();
                    string query = @"UPDATE [PMS].[dbo].[CP_OwnerMaster] 
                                     SET isOTPVerify = @IsVerified 
                                     WHERE OwnerID = @OwnerID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@OwnerID", ownerId);
                        cmd.Parameters.AddWithValue("@IsVerified", isVerified ? 1 : 0);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                // Log error but don't throw to avoid breaking the main flow
                System.Diagnostics.Debug.WriteLine("Error updating OTP verification status: " + ex.Message);
            }
        }

        private string GetPlotNoForCPID(string cpid)
        {
            using (SqlConnection con = new SqlConnection(conStringPaytrack))
            {
                string sql = "SELECT PlotNo FROM [PMS].[dbo].[CP_OwnerMaster] WHERE CPID = @CPID";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@CPID", cpid);
                    con.Open();
                    object result = cmd.ExecuteScalar();
                    return result?.ToString();
                }
            }
        }

        #endregion

        // Email configuration variables
        private string FromEmailid = "no_reply@aambyvalley.com";
        private string HostAdd = "mail.aambyvalley.com";
        private string Pass = "Sahara@123";
        private string sql;

        /// <summary>
        /// Sends email notification for nominee request (Edit or New)
        /// </summary>
        private void SendNomineeRequestEmail(string nomineeName, string nomineeTitle, string nomineeRelationship,
                                           string nomineeContact, string nomineeWhatsapp, string nomineeEmail,
                                           string nomineeAltEmail, bool nomineeCity, bool nomineeWater, bool nomineeGeneral,
                                           string requestType, string cpid, string nomineeID = "")
        {
            try
            {
                // Fetch previous nominee data for comparison if editing (not for New or Delete)
                Dictionary<string, string> previousData = new Dictionary<string, string>();
                bool isNewNominee = string.IsNullOrEmpty(nomineeID) || nomineeID == "0";
                bool isComparisonNeeded = !isNewNominee && requestType != "Delete";

                if (isComparisonNeeded)
                {
                    previousData = GetPreviousNomineeData(nomineeID);
                }

                // Build email body with comparison table
                StringBuilder emailBody = new StringBuilder();
                emailBody.Append("<html><body style='font-family: Arial, sans-serif;'>");
                emailBody.Append("<p>Dear Admin,<br/><br/></p>");

                if (requestType == "Edit")
                {
                    emailBody.Append("<h3>Edit EC Card Holder Detail Request - " + nomineeName + "</h3>");
                    emailBody.Append("<p>A request has been submitted to edit EC Card Holder details for CPID: <strong>" + cpid + "</strong></p>");
                }
                else if (requestType == "Delete")
                {
                    emailBody.Append("<h3>Delete previous EC Card Holder Detail Request - " + nomineeName + "</h3>");
                    emailBody.Append("<p>A request has been submitted to delete EC Card Holder details for CPID: <strong>" + cpid + "</strong></p>");
                }
                else // New
                {
                    emailBody.Append("<h3>New EC Card Holder Request - " + nomineeName + "</h3>");
                    emailBody.Append("<p>A request has been submitted to add a new EC Card Holder for CPID: <strong>" + cpid + "</strong></p>");
                }

                emailBody.Append("<p><strong>Timestamp:</strong> " + DateTime.Now.ToString("dd-MMM-yyyy HH:mm:ss") + "</p><br/>");

                // Create comparison table (hides previous column if not needed)
                emailBody.Append("<table border='1' cellpadding='8' cellspacing='0' style='border-collapse: collapse; width: 100%; margin: 15px 0;'>");
                emailBody.Append("<thead style='background-color: #4CAF50; color: white;'>");
                emailBody.Append("<tr>");
                emailBody.Append("<th style='text-align: left;'><strong>Field Name</strong></th>");
                if (isComparisonNeeded)
                {
                    emailBody.Append("<th style='text-align: left;'><strong>Previous Value</strong></th>");
                }
                emailBody.Append("<th style='text-align: left;'><strong>Current Value</strong></th>");
                emailBody.Append("</tr>");
                emailBody.Append("</thead>");
                emailBody.Append("<tbody>");

                // Add rows (passing !isComparisonNeeded to AddTableRow hides the previous column)
                bool hidePrevious = !isComparisonNeeded;
                AddTableRow(emailBody, "Name", previousData.ContainsKey("Name") ? previousData["Name"] : "", nomineeName, hidePrevious);
                AddTableRow(emailBody, "Title", previousData.ContainsKey("Title") ? previousData["Title"] : "", nomineeTitle, hidePrevious);
                AddTableRow(emailBody, "Relationship", previousData.ContainsKey("Relation") ? previousData["Relation"] : "", nomineeRelationship, hidePrevious);
                AddTableRow(emailBody, "Contact Number", previousData.ContainsKey("Mobile") ? previousData["Mobile"] : "", nomineeContact, hidePrevious);
                AddTableRow(emailBody, "WhatsApp Number", previousData.ContainsKey("WhatsApp") ? previousData["WhatsApp"] : "", nomineeWhatsapp, hidePrevious);
                AddTableRow(emailBody, "Email ID", previousData.ContainsKey("Email") ? previousData["Email"] : "", nomineeEmail, hidePrevious);
                AddTableRow(emailBody, "Alternate Email", previousData.ContainsKey("AltEmail") ? previousData["AltEmail"] : "", nomineeAltEmail, hidePrevious);
                AddTableRow(emailBody, "City Maintenance Invoice", previousData.ContainsKey("City") ? (previousData["City"] == "1" || previousData["City"].ToLower() == "true" ? "Yes" : "No") : "", nomineeCity ? "Yes" : "No", hidePrevious);
                AddTableRow(emailBody, "Water Invoice", previousData.ContainsKey("Water") ? (previousData["Water"] == "1" || previousData["Water"].ToLower() == "true" ? "Yes" : "No") : "", nomineeWater ? "Yes" : "No", hidePrevious);
                AddTableRow(emailBody, "General Communications", previousData.ContainsKey("General") ? (previousData["General"] == "1" || previousData["General"].ToLower() == "true" ? "Yes" : "No") : "", nomineeGeneral ? "Yes" : "No", hidePrevious);

                emailBody.Append("</tbody>");
                emailBody.Append("</table><br/>");

                if (requestType == "Delete")
                {
                    emailBody.Append("<p style='color: #D32F2F; font-weight: bold;'>REASON FOR DELETION REQUEST:</p>");
                    emailBody.Append("<p style='padding: 10px; background-color: #FFEBEE; border-left: 5px solid #D32F2F;'>");
                    emailBody.Append("This EC Card Holder Detail is requested to be removed/deleted from the records.");
                    emailBody.Append("</p>");
                }

                emailBody.Append("<p>Please review and process this EC Card Holder Detail request accordingly.</p>\n");
                emailBody.Append("<p>Best regards,<br/><strong>Team Aamby Valley City</strong></p>\n");
                emailBody.Append("<div style='color: red; font-weight: bold; margin-top: 20px;'>This is a system generated mail, please do not reply.</div>\n");
                emailBody.Append("</body></html>");

                // Create mail message
                System.Net.Mail.MailMessage mailMessage = new System.Net.Mail.MailMessage();
                mailMessage.From = new MailAddress(FromEmailid, "EC Card Holder Detail Request - Aamby Valley");

                if (requestType == "Edit")
                {
                    mailMessage.Subject = "Edit EC Card Holder Detail Request - " + nomineeName + " (CPID: " + cpid + ")";
                }
                else if (requestType == "Delete")
                {
                    mailMessage.Subject = "Request for Deletion of previous EC Card Holder - " + nomineeName + " (CPID: " + cpid + ")";
                }
                else // New
                {
                    mailMessage.Subject = "New EC Card Holder Detail Request - " + nomineeName + " (CPID: " + cpid + ")";
                }

                mailMessage.Body = emailBody.ToString();
                mailMessage.IsBodyHtml = true;

                // Send to test email addresses
                mailMessage.To.Add("sudheer.ej@aambyvalley.com");
                mailMessage.To.Add("softwareteam@aambyvalley.com");

                // Configure SMTP
                SmtpClient smtp = new SmtpClient();
                smtp.Host = HostAdd;
                smtp.EnableSsl = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                NetworkCredential NetworkCred = new NetworkCredential();
                NetworkCred.UserName = mailMessage.From.Address;
                NetworkCred.Password = Pass;
                smtp.Credentials = NetworkCred;
                smtp.Port = 25;

                // Send email
                smtp.Send(mailMessage);
            }
            catch (Exception ex)
            {
                throw new Exception("Error sending EC Card Holder Detail request email: " + ex.Message);
            }
        }

        /// <summary>
        /// Fetches previous nominee data from database for comparison
        /// </summary>
        private Dictionary<string, string> GetPreviousNomineeData(string nomineeID)
        {
            Dictionary<string, string> previousData = new Dictionary<string, string>();
            try
            {
                using (SqlConnection con = new SqlConnection(conStringPaytrack))
                {
                    con.Open();
                    string query = @"SELECT Name, Relation, Mobile, Email, Type, Tel2, 
                                     AltEmail, IsCMO_Inv_Pay, IsWater_Inv_Pay, IsGeneralComu
                                     FROM [PMS].[dbo].[PR_Nominee] WHERE NomID = @NomID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@NomID", nomineeID);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                previousData["Name"] = reader["Name"]?.ToString() ?? "";
                                previousData["Title"] = reader["Type"]?.ToString() ?? "";
                                previousData["Relation"] = reader["Relation"]?.ToString() ?? "";
                                previousData["Mobile"] = reader["Mobile"]?.ToString() ?? "";
                                previousData["WhatsApp"] = reader["Tel2"]?.ToString() ?? "";
                                previousData["Email"] = reader["Email"]?.ToString() ?? "";
                                previousData["AltEmail"] = reader["AltEmail"]?.ToString() ?? "";
                                previousData["City"] = reader["IsCMO_Inv_Pay"]?.ToString() ?? "0";
                                previousData["Water"] = reader["IsWater_Inv_Pay"]?.ToString() ?? "0";
                                previousData["General"] = reader["IsGeneralComu"]?.ToString() ?? "0";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error fetching previous EC Card Holder data: " + ex.Message);
            }
            return previousData;
        }

        // Event handlers for nominee requests
        protected void btnEditNomineeSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                // Get values from the hidden fields
                string nomineeNameVal = nomineeName.Value;
                string nomineeTitleVal = nomineeTitle.Value;
                string nomineeRelationshipVal = nomineeRelationship.Value;
                string nomineeContactVal = nomineeContact.Value;
                string nomineeWhatsappVal = nomineeWhatsapp.Value;
                string nomineeEmailVal = nomineeEmail.Value;
                string nomineeAltEmailVal = nomineeAltEmail.Value;
                bool nomineeCityVal = nomineeCity.Value == "true";
                bool nomineeWaterVal = nomineeWater.Value == "true";
                bool nomineeGeneralVal = nomineeGeneral.Value == "true";
                string nomineeIDVal = nomineeID.Value;
                string cpid = ViewState["CPID"]?.ToString();

                // Send email notification
                SendNomineeRequestEmail(nomineeNameVal, nomineeTitleVal, nomineeRelationshipVal,
                                      nomineeContactVal, nomineeWhatsappVal, nomineeEmailVal,
                                      nomineeAltEmailVal, nomineeCityVal, nomineeWaterVal, nomineeGeneralVal,
                                      "Edit", cpid, nomineeIDVal);

                // Show success message
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Edit EC Card Holder Detail Request submitted successfully!');", true);
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('Error: {ex.Message}');", true);
            }
        }

        protected void btnAddNomineeSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                // Get values from the hidden fields
                string nomineeNameVal = nomineeName.Value;
                string nomineeTitleVal = nomineeTitle.Value;
                string nomineeRelationshipVal = nomineeRelationship.Value;
                string nomineeContactVal = nomineeContact.Value;
                string nomineeWhatsappVal = nomineeWhatsapp.Value;
                string nomineeEmailVal = nomineeEmail.Value;
                string nomineeAltEmailVal = nomineeAltEmail.Value;
                bool nomineeCityVal = nomineeCity.Value == "true";
                bool nomineeWaterVal = nomineeWater.Value == "true";
                bool nomineeGeneralVal = nomineeGeneral.Value == "true";
                string cpid = ViewState["CPID"]?.ToString();

                // Send email notification
                SendNomineeRequestEmail(nomineeNameVal, nomineeTitleVal, nomineeRelationshipVal,
                                      nomineeContactVal, nomineeWhatsappVal, nomineeEmailVal,
                                      nomineeAltEmailVal, nomineeCityVal, nomineeWaterVal, nomineeGeneralVal,
                                      "New", cpid);

                // Show success message
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('New EC Card Holder Request submitted successfully!');", true);
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('Error: {ex.Message}');", true);
            }
        }

        protected void btnDeleteNomineeSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                // Get values from the hidden fields
                string nomineeNameVal = nomineeName.Value;
                string nomineeTitleVal = nomineeTitle.Value;
                string nomineeRelationshipVal = nomineeRelationship.Value;
                string nomineeContactVal = nomineeContact.Value;
                string nomineeWhatsappVal = nomineeWhatsapp.Value;
                string nomineeEmailVal = nomineeEmail.Value;
                string nomineeAltEmailVal = nomineeAltEmail.Value;
                bool nomineeCityVal = nomineeCity.Value == "true";
                bool nomineeWaterVal = nomineeWater.Value == "true";
                bool nomineeGeneralVal = nomineeGeneral.Value == "true";
                string nomineeIDVal = nomineeID.Value;
                string cpid = ViewState["CPID"]?.ToString();

                // Send email notification with requestType "Delete"
                SendNomineeRequestEmail(nomineeNameVal, nomineeTitleVal, nomineeRelationshipVal,
                                      nomineeContactVal, nomineeWhatsappVal, nomineeEmailVal,
                                      nomineeAltEmailVal, nomineeCityVal, nomineeWaterVal, nomineeGeneralVal,
                                      "Delete", cpid, nomineeIDVal);

                // Show success message
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('EC Card Holder Deletion Request submitted successfully!');", true);
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('Error: {ex.Message}');", true);
            }
        }

        #region Staff Methods



        /// <summary>
        /// Fetches previous staff data from database for comparison
        /// </summary>
        private Dictionary<string, string> GetPreviousStaffData(string staffID)
        {
            Dictionary<string, string> previousData = new Dictionary<string, string>();
            try
            {
                using (SqlConnection con = new SqlConnection(conStringPaytrack))
                {
                    con.Open();
                    string query = @"SELECT Title, Name, Role, Contact, WhatsappNo, Email, 
                                     [City Maintenance Invoice], [Water Invoice], [General Communication]
                                     FROM [PMS].[dbo].[StaffTable] WHERE kycRefID = @StaffID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@StaffID", staffID);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                previousData["Title"] = reader["Title"]?.ToString() ?? "";
                                previousData["Name"] = reader["Name"]?.ToString() ?? "";
                                previousData["Role"] = reader["Role"]?.ToString() ?? "";
                                previousData["Contact"] = reader["Contact"]?.ToString() ?? "";
                                previousData["Whatsapp"] = reader["WhatsappNo"]?.ToString() ?? "";
                                previousData["Email"] = reader["Email"]?.ToString() ?? "";
                                previousData["City"] = reader["City Maintenance Invoice"]?.ToString() ?? "0";
                                previousData["Water"] = reader["Water Invoice"]?.ToString() ?? "0";
                                previousData["General"] = reader["General Communication"]?.ToString() ?? "0";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error fetching previous staff data: " + ex.Message);
            }
            return previousData;
        }

        private void SaveStaffToDatabase(string staffName, string staffTitle, string staffRole,
                                       string staffContact, string staffWhatsapp, string staffEmail,
                                       bool staffCity, bool staffWater, bool staffGeneral,
                                       string cpid, string staffID = "")
        {
            try
            {
                // Sanitize numeric inputs (remove any non-digit chars)
                string sanitizedContact = new string(staffContact.Where(char.IsDigit).ToArray());
                string sanitizedWhatsapp = new string(staffWhatsapp.Where(char.IsDigit).ToArray());

                using (SqlConnection con = new SqlConnection(conStringPaytrack))
                {
                    con.Open();

                    string sql;
                    bool isUpdate = !string.IsNullOrEmpty(staffID) && staffID != "0";

                    if (!isUpdate)
                    {
                        sql = @"INSERT INTO [PMS].[dbo].[StaffTable] 
                                (CPID, Title, Name, Role, Contact, WhatsappNo, Email, 
                                 [City Maintenance Invoice], [Water Invoice], [General Communication])
                                VALUES (@CPID, @Title, @Name, @Role, @Contact, @WhatsappNo, @Email, 
                                        @CityMaintenance, @WaterInvoice, @GeneralCommunication)";
                    }
                    else
                    {
                        sql = @"UPDATE [PMS].[dbo].[StaffTable] 
                                SET Title = @Title, Name = @Name, Role = @Role, 
                                    Contact = @Contact, WhatsappNo = @WhatsappNo, Email = @Email,
                                    [City Maintenance Invoice] = @CityMaintenance,
                                    [Water Invoice] = @WaterInvoice,
                                    [General Communication] = @GeneralCommunication
                                WHERE kycRefID = @StaffID AND CPID = @CPID";
                    }

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        // Mandatory mapping to database types:

                        // CPID is nvarchar(50)
                        cmd.Parameters.Add("@CPID", SqlDbType.NVarChar, 50).Value = string.IsNullOrWhiteSpace(cpid) ? DBNull.Value : (object)cpid;

                        // Title, Name, Role, Email are nvarchar(50)
                        cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 50).Value = string.IsNullOrWhiteSpace(staffTitle) ? DBNull.Value : (object)staffTitle;
                        cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 50).Value = string.IsNullOrWhiteSpace(staffName) ? DBNull.Value : (object)staffName;
                        cmd.Parameters.Add("@Role", SqlDbType.NVarChar, 50).Value = string.IsNullOrWhiteSpace(staffRole) ? DBNull.Value : (object)staffRole;
                        cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 50).Value = string.IsNullOrWhiteSpace(staffEmail) ? DBNull.Value : (object)staffEmail;

                        // Contact & WhatsappNo are numeric(18, 0)
                        decimal contactDec, whatsappDec;

                        if (decimal.TryParse(sanitizedContact, out contactDec))
                            cmd.Parameters.Add("@Contact", SqlDbType.Decimal).Value = contactDec;
                        else
                            cmd.Parameters.Add("@Contact", SqlDbType.Decimal).Value = DBNull.Value;

                        if (decimal.TryParse(sanitizedWhatsapp, out whatsappDec))
                            cmd.Parameters.Add("@WhatsappNo", SqlDbType.Decimal).Value = whatsappDec;
                        else
                            cmd.Parameters.Add("@WhatsappNo", SqlDbType.Decimal).Value = DBNull.Value;

                        // Checkboxes are bit
                        cmd.Parameters.Add("@CityMaintenance", SqlDbType.Bit).Value = staffCity;
                        cmd.Parameters.Add("@WaterInvoice", SqlDbType.Bit).Value = staffWater;
                        cmd.Parameters.Add("@GeneralCommunication", SqlDbType.Bit).Value = staffGeneral;

                        if (isUpdate)
                        {
                            int idInt;
                            if (int.TryParse(staffID, out idInt))
                                cmd.Parameters.Add("@StaffID", SqlDbType.Int).Value = idInt;
                            else
                                cmd.Parameters.Add("@StaffID", SqlDbType.Int).Value = DBNull.Value;
                        }

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error saving staff data to database: " + ex.Message);
            }
        }

        private void SendStaffConfirmationEmail(string staffName, string staffTitle, string staffRole,
                                              string staffContact, string staffWhatsapp, string staffEmail,
                                              bool staffCity, bool staffWater, bool staffGeneral,
                                              string cpid, string staffID = "")
        {
            try
            {
                // Fetch previous staff data for comparison if updating
                Dictionary<string, string> previousData = new Dictionary<string, string>();
                bool isNewStaff = string.IsNullOrEmpty(staffID) || staffID == "0";

                if (!isNewStaff)
                {
                    previousData = GetPreviousStaffData(staffID);
                }

                // Build confirmation email body with comparison
                StringBuilder emailBody = new StringBuilder();
                emailBody.Append("<html><body style='font-family: Arial, sans-serif;'>");
                emailBody.Append("<p>Dear User,<br/><br/></p>");
                emailBody.Append("<h3>Staff/Internal Contact Details " + (isNewStaff ? "Created" : "Updated") + " Confirmation</h3>");
                emailBody.Append("<p>Your staff/internal contact details have been successfully " + (isNewStaff ? "created" : "updated") + " for CPID: <strong>" + cpid + "</strong></p>");
                emailBody.Append("<p><strong>Timestamp:</strong> " + DateTime.Now.ToString("dd-MMM-yyyy HH:mm:ss") + "</p><br/>");

                // Create comparison table
                emailBody.Append("<table border='1' cellpadding='8' cellspacing='0' style='border-collapse: collapse; width: 100%; margin: 15px 0;'>");
                emailBody.Append("<thead style='background-color: #4CAF50; color: white;'>");
                emailBody.Append("<tr>");
                emailBody.Append("<th style='text-align: left;'><strong>Field Name</strong></th>");
                if (!isNewStaff)
                {
                    emailBody.Append("<th style='text-align: left;'><strong>Previous Value</strong></th>");
                }
                emailBody.Append("<th style='text-align: left;'><strong>Current Value</strong></th>");
                emailBody.Append("</tr>");
                emailBody.Append("</thead>");
                emailBody.Append("<tbody>");

                // Add comparison rows
                AddTableRow(emailBody, "Name", previousData.ContainsKey("Name") ? previousData["Name"] : "", staffName, isNewStaff);
                AddTableRow(emailBody, "Title", previousData.ContainsKey("Title") ? previousData["Title"] : "", staffTitle, isNewStaff);
                AddTableRow(emailBody, "Role", previousData.ContainsKey("Role") ? previousData["Role"] : "", staffRole, isNewStaff);
                AddTableRow(emailBody, "Contact Number", previousData.ContainsKey("Contact") ? previousData["Contact"] : "", staffContact, isNewStaff);
                AddTableRow(emailBody, "WhatsApp Number", previousData.ContainsKey("Whatsapp") ? previousData["Whatsapp"] : "", staffWhatsapp, isNewStaff);
                AddTableRow(emailBody, "Email ID", previousData.ContainsKey("Email") ? previousData["Email"] : "", staffEmail, isNewStaff);
                AddTableRow(emailBody, "City Maintenance Invoice", previousData.ContainsKey("City") ? (previousData["City"] == "1" ? "Yes" : "No") : "", staffCity ? "Yes" : "No", isNewStaff);
                AddTableRow(emailBody, "Water Invoice", previousData.ContainsKey("Water") ? (previousData["Water"] == "1" ? "Yes" : "No") : "", staffWater ? "Yes" : "No", isNewStaff);
                AddTableRow(emailBody, "General Communications", previousData.ContainsKey("General") ? (previousData["General"] == "1" ? "Yes" : "No") : "", staffGeneral ? "Yes" : "No", isNewStaff);

                emailBody.Append("</tbody>");
                emailBody.Append("</table><br/>");

                if (staffRole.Trim().Equals("Caretaker", StringComparison.OrdinalIgnoreCase))
                {
                    emailBody.Append("<p><strong>Documentation Required for Caretaker Pass:</strong></p>");
                    emailBody.Append("<ul>");
                    emailBody.Append("<li>Police Verification Certificate (mandatory).</li>");
                    emailBody.Append("<li>Aadhaar Card copy</li>");
                    emailBody.Append("<li>Mobile number</li>");
                    emailBody.Append("<li>Two passport-size photographs</li>");
                    emailBody.Append("<li>In case Police Verification is not available, the caretaker must submit:");
                    emailBody.Append("<ul><li>An undertaking on stamp paper</li></ul></li>");
                    emailBody.Append("</ul><br/>");
                }

                emailBody.Append("<p>Thank you for updating your staff/internal contact information.<br/><br/></p>");
                emailBody.Append("<p>Best regards,<br/><strong>Aamby Valley Team</strong></p>");
                emailBody.Append("<div style='color: red; font-weight: bold; margin-top: 20px;'>This is a system generated mail, please do not reply.</div>");
                emailBody.Append("</body></html>");

                // Send email
                System.Net.Mail.MailMessage mailMessage = new System.Net.Mail.MailMessage();
                mailMessage.From = new MailAddress(FromEmailid, "Staff Details Confirmation - Aamby Valley");
                // mailMessage.To.Add(staffEmail); // Disabled for testing

                mailMessage.To.Add("sudheer.ej@aambyvalley.com");
                mailMessage.To.Add("softwareteam@aambyvalley.com");
                mailMessage.Subject = "Staff/Internal Contact Details " + (isNewStaff ? "Created" : "Updated") + " - CPID: " + cpid;
                mailMessage.Body = emailBody.ToString();
                mailMessage.IsBodyHtml = true;

                System.Net.Mail.SmtpClient smtp = new System.Net.Mail.SmtpClient();
                smtp.Host = HostAdd;
                smtp.EnableSsl = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                System.Net.NetworkCredential NetworkCred = new System.Net.NetworkCredential();
                NetworkCred.UserName = mailMessage.From.Address;
                NetworkCred.Password = Pass;
                smtp.Credentials = NetworkCred;
                smtp.Port = 25;

                // Send email
                smtp.Send(mailMessage);
            }
            catch (Exception ex)
            {
                throw new Exception("Error sending staff confirmation email: " + ex.Message);
            }
        }

        // Event handlers for staff requests
        protected void btnEditStaffSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                // Get values from the hidden fields
                string staffNameVal = staffName.Value;
                string staffTitleVal = staffTitle.Value;
                string staffRoleVal = staffRole.Value;
                string staffContactVal = staffContact.Value;
                string staffWhatsappVal = staffWhatsapp.Value;
                string staffEmailVal = staffEmail.Value;
                bool staffCityVal = staffCity.Value == "true";
                bool staffWaterVal = staffWater.Value == "true";
                bool staffGeneralVal = staffGeneral.Value == "true";
                string staffIDVal = staffStaffID.Value;
                string cpid = ViewState["CPID"]?.ToString();

                // Save to database
                SaveStaffToDatabase(staffNameVal, staffTitleVal, staffRoleVal,
                                  staffContactVal, staffWhatsappVal, staffEmailVal,
                                  staffCityVal, staffWaterVal, staffGeneralVal,
                                  cpid, staffIDVal);

                // Send confirmation email with previous vs new data comparison
                SendStaffConfirmationEmail(staffNameVal, staffTitleVal, staffRoleVal,
                                         staffContactVal, staffWhatsappVal, staffEmailVal,
                                         staffCityVal, staffWaterVal, staffGeneralVal,
                                         cpid, staffIDVal);

                // Show success message
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Staff details saved successfully!');", true);
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('Error: {ex.Message}');", true);
            }
        }

        private void LoadStaffGrid(string cpid)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(conStringPaytrack))
            {
                // Query the correct StaffTable with correct column names
                string sql = @"SELECT 
                    ISNULL(kycRefID, 0) as StaffID,
                    CPID,
                    ISNULL(Title, 'Mr') as Title,
                    Name,
                    Role,
                    CAST(ISNULL(Contact, 0) AS VARCHAR(20)) as Contact,
                    CAST(ISNULL(WhatsappNo, 0) AS VARCHAR(20)) as Whatsapp,
                    Email,
                    ISNULL(AltEmail, '') as AltEmail,
                    ISNULL([City Maintenance Invoice], 0) as IsCity,
                    ISNULL([Water Invoice], 0) as IsWater,
                    ISNULL([General Communication], 0) as IsGeneral
                    FROM [PMS].[dbo].[StaffTable]
                    WHERE CPID=@CPID";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@CPID", cpid);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            // Add computed columns if needed
            if (!dt.Columns.Contains("StaffID"))
                dt.Columns.Add("StaffID", typeof(int));
            if (!dt.Columns.Contains("CPID"))
                dt.Columns.Add("CPID", typeof(string));
            if (!dt.Columns.Contains("Title"))
                dt.Columns.Add("Title", typeof(string));
            if (!dt.Columns.Contains("Name"))
                dt.Columns.Add("Name", typeof(string));
            if (!dt.Columns.Contains("Role"))
                dt.Columns.Add("Role", typeof(string));
            if (!dt.Columns.Contains("Contact"))
                dt.Columns.Add("Contact", typeof(string));
            if (!dt.Columns.Contains("Whatsapp"))
                dt.Columns.Add("Whatsapp", typeof(string));
            if (!dt.Columns.Contains("Email"))
                dt.Columns.Add("Email", typeof(string));
            if (!dt.Columns.Contains("AltEmail"))
                dt.Columns.Add("AltEmail", typeof(string));
            if (!dt.Columns.Contains("IsCity"))
                dt.Columns.Add("IsCity", typeof(bool));
            if (!dt.Columns.Contains("IsWater"))
                dt.Columns.Add("IsWater", typeof(bool));
            if (!dt.Columns.Contains("IsGeneral"))
                dt.Columns.Add("IsGeneral", typeof(bool));

            // If no records exist, add a blank row for adding new staff
            if (dt.Rows.Count == 0)
            {
                DataRow blankRow = dt.NewRow();
                blankRow["StaffID"] = 0;
                blankRow["CPID"] = cpid;
                blankRow["Title"] = "Mr";
                blankRow["Name"] = "";
                blankRow["Role"] = "";
                blankRow["Contact"] = "";
                blankRow["Whatsapp"] = "";
                blankRow["Email"] = "";
                blankRow["AltEmail"] = "";
                blankRow["IsCity"] = false;
                blankRow["IsWater"] = false;
                blankRow["IsGeneral"] = false;
                dt.Rows.Add(blankRow);
            }

            // Process each row to set default values
            foreach (DataRow row in dt.Rows)
            {
                // Set Title default if empty
                if (row["Title"] == DBNull.Value || string.IsNullOrEmpty(row["Title"].ToString()))
                    row["Title"] = "Mr";

                // Set Role default if empty or null
                if (row["Role"] == DBNull.Value || string.IsNullOrEmpty(row["Role"].ToString()))
                    row["Role"] = "";

                // Set boolean defaults
                if (row["IsCity"] == DBNull.Value)
                    row["IsCity"] = false;
                if (row["IsWater"] == DBNull.Value)
                    row["IsWater"] = false;
                if (row["IsGeneral"] == DBNull.Value)
                    row["IsGeneral"] = false;
            }

            rptStaff.DataSource = dt;
            rptStaff.DataBind();

            // Set visibility of cancel buttons for existing rows
            foreach (RepeaterItem item in rptStaff.Items)
            {
                if (item.ItemType == ListItemType.Item || item.ItemType == ListItemType.AlternatingItem)
                {
                    HiddenField hdnStaffID = (HiddenField)item.FindControl("hdnStaffID");
                    System.Web.UI.HtmlControls.HtmlButton btnCancel =
                        (System.Web.UI.HtmlControls.HtmlButton)item.FindControl("btnCancelStaff");

                    if (btnCancel != null)
                    {
                        // Show cancel button only for new rows (rows without StaffID or StaffID = 0)
                        if (string.IsNullOrEmpty(hdnStaffID?.Value) || hdnStaffID?.Value == "0")
                        {
                            btnCancel.Style["display"] = "block";
                        }
                        else
                        {
                            btnCancel.Style["display"] = "none";
                        }
                    }
                }
            }
        }

        #endregion

        #region Nominee Methods

        private void LoadNomineeGrid(string cpid)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(conStringPaytrack))
            {
                string sql = @"SELECT 
                    NomID,
                    CPID,
                    CustID,
                    NomCode,
                    Name,
                    Address1,
                    Address2,
                    CityID,
                    Pin,
                    Tel1,
                    Tel2,
                    Mobile,
                    Email,
                    AltEmail,
                    IsCMO_Inv_Pay,
                    IsWater_Inv_Pay,
                    IsGeneralComu,
                    FoodPref,
                    DOM,
                    DOMYear,
                    DOB,
                    DOBYear,
                    Relation,
                    DOIssue,
                    Issueyear,
                    Type,
                    Remarks,
                    NomineePhoto,
                    ImagePath,
                    GolfNominee
                    FROM [PMS].[dbo].[PR_Nominee]
                    WHERE CPID=@CPID";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@CPID", cpid);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            // Process each row to set default values
            foreach (DataRow row in dt.Rows)
            {
                // Set Title from Type or default to "Mr"
                if (!dt.Columns.Contains("Title"))
                {
                    dt.Columns.Add("Title");
                }
                if (row["Title"] == DBNull.Value || string.IsNullOrEmpty(row["Title"].ToString()))
                    row["Title"] = row["Type"]?.ToString() ?? "Mr";

                // Map database columns to the expected View Field names if they differ
                if (!dt.Columns.Contains("EmailAlt")) dt.Columns.Add("EmailAlt");
                row["EmailAlt"] = row["AltEmail"]?.ToString() ?? "";

                if (!dt.Columns.Contains("IsCity")) dt.Columns.Add("IsCity", typeof(bool));
                row["IsCity"] = row["IsCMO_Inv_Pay"] != DBNull.Value ? Convert.ToBoolean(row["IsCMO_Inv_Pay"]) : false;

                if (!dt.Columns.Contains("IsWater")) dt.Columns.Add("IsWater", typeof(bool));
                row["IsWater"] = row["IsWater_Inv_Pay"] != DBNull.Value ? Convert.ToBoolean(row["IsWater_Inv_Pay"]) : false;

                if (!dt.Columns.Contains("IsGeneral")) dt.Columns.Add("IsGeneral", typeof(bool));
                row["IsGeneral"] = row["IsGeneralComu"] != DBNull.Value ? Convert.ToBoolean(row["IsGeneralComu"]) : false;
            }

            rptNominees.DataSource = dt;
            rptNominees.DataBind();
        }

        private void PopulateCIFFields(string cpid)
        {
            try
            {
                lblCIFDate.Text = DateTime.Now.ToString("dd / MMM / yyyy");
                lblCIFECCode.Text = cpid;
                lblCIFPlotNo.Text = GetPlotNoForCPID(cpid);

                using (SqlConnection con = new SqlConnection(conStringPaytrack))
                {
                    con.Open();

                    // Property labels are removed from UI, so we stop populating them.

                    // 2. Fetch Nominees and Golf Info
                    string nomineeSql = @"SELECT 
                                            Name, 
                                            Relation, 
                                            DOB, 
                                            DOM, 
                                            Mobile, 
                                            Email, 
                                            Tel1 as FaxNo,
                                            GolfNominee
                                          FROM [PMS].[dbo].[PR_Nominee]
                                          WHERE CPID = @CPID";

                    DataTable dtNominees = new DataTable();
                    using (SqlCommand cmd = new SqlCommand(nomineeSql, con))
                    {
                        cmd.Parameters.AddWithValue("@CPID", cpid);
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dtNominees);
                        }
                    }

                    // Process nominee counts and mapping
                    if (!dtNominees.Columns.Contains("GolfUsage"))
                        dtNominees.Columns.Add("GolfUsage", typeof(string));

                    int golfCount = 0;
                    foreach (DataRow row in dtNominees.Rows)
                    {
                        string gValue = row["GolfNominee"]?.ToString()?.Trim()?.ToUpper() ?? "";
                        if (gValue == "1" || gValue == "Y" || gValue == "YES" || gValue == "TRUE")
                        {
                            golfCount++;
                            row["GolfUsage"] = "Y";
                        }
                        else
                        {
                            row["GolfUsage"] = "N";
                        }
                    }

                    lblCIFTotalNominees.Text = dtNominees.Rows.Count.ToString();
                    lblCIFGolfNominees.Text = golfCount.ToString();

                    if (dtNominees.Rows.Count > 0)
                    {
                        rptCIFNominees.DataSource = dtNominees;
                        rptCIFNominees.DataBind();
                    }
                    else
                    {
                        rptCIFNominees.DataSource = null;
                        rptCIFNominees.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                // In ASP.NET, sometimes errors are swallowed. Let's make sure it's at least visible in the page title or a label if needed for debugging.
                lblCIFDate.Text += " (Error Loading Data)";
                System.Diagnostics.Debug.WriteLine("CIF Data Error: " + ex.ToString());
            }
        }

        protected void btnSubmitCIFRequest_Click(object sender, EventArgs e)
        {
            try
            {
                string cpid = ViewState["CPID"]?.ToString() ?? "";
                string name = txtCIFNewNomineeName.Text.Trim();
                string title = ddlCIFNewNomineeTitle.SelectedValue;
                string relation = ddlCIFNewNomineeRelation.SelectedValue;
                string contact = txtCIFNewNomineeContact.Text.Trim();
                string whatsapp = txtCIFNewNomineeWhatsApp.Text.Trim();
                string email = txtCIFNewNomineeEmail.Text.Trim();
                string dob = txtCIFNewNomineeDOB.Text;

                // New Profile Fields
                string company = txtCIFNewNomineeCompany.Text.Trim();
                string designation = txtCIFNewNomineeDesignation.Text.Trim();
                string education = txtCIFNewNomineeEducation.Text.Trim();
                string business = txtCIFNewNomineeBusiness.Text.Trim();
                string religion = txtCIFNewNomineeReligion.Text.Trim();
                string maritalStatus = ddlCIFNewNomineeMarital.SelectedValue;
                string residentialAddress = txtCIFNewNomineeResidence.Text.Trim();

                if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(contact) || string.IsNullOrEmpty(email))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please fill all mandatory fields (*)');", true);
                    return;
                }

                if (!fuCIFNewAadhaar.HasFile || !fuCIFNewPAN.HasFile || !fuCIFNewPhoto.HasFile)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please attach all required documents (Aadhaar Card, PAN Card, and Passport Photo).');", true);
                    return;
                }

                // File validation
                string[] allowedExtensions = { ".pdf", ".jpg", ".jpeg", ".png" };
                FileUpload[] uploads = { fuCIFNewAadhaar, fuCIFNewPAN, fuCIFNewPhoto };
                string[] docNames = { "Aadhaar", "PAN", "Photo" };

                for (int i = 0; i < uploads.Length; i++)
                {
                    string ext = System.IO.Path.GetExtension(uploads[i].FileName).ToLower();
                    if (!allowedExtensions.Contains(ext))
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", $"alert('Invalid file format for {docNames[i]}. Only PDF, JPG, and PNG are allowed.');", true);
                        return;
                    }
                    if (uploads[i].PostedFile.ContentLength > 5 * 1024 * 1024)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", $"alert('File size for {docNames[i]} exceeds 5MB limit.');", true);
                        return;
                    }
                }

                string plotNo = GetPlotNoForCPID(cpid);
                string ownerName = "N/A";
                string fullAddress = "N/A";

                using (SqlConnection con = new SqlConnection(conStringPaytrack))
                {
                    con.Open();
                    string sql = "SELECT TOP 1 Name, ISNULL(PAddress1,'') + ' ' + ISNULL(PAddress2,'') as FullAddress FROM vwGetKYCDetails WHERE CPID = @CPID";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@CPID", cpid);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                ownerName = reader["Name"]?.ToString() ?? "N/A";
                                fullAddress = reader["FullAddress"]?.ToString() ?? "N/A";
                            }
                        }
                    }
                }

                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(FromEmailid, "CIF New Nominee Request");
                mail.To.Add("softwareteam@aambyvalley.com");
                mail.To.Add("sudheer.ej@aambyvalley.com");
                mail.Subject = $"NEW EC CARD HOLDER REQUEST - Plot: {plotNo} (CPID: {cpid}) - {name}";

                StringBuilder sb = new StringBuilder();
                sb.Append("<html><body style='font-family: Arial, sans-serif; color: #333;'>");
                sb.Append("<div style='padding: 20px; border: 1px solid #e2e8f0; border-radius: 8px;'>");
                sb.Append("<h2 style='color: #1e40af; border-bottom: 2px solid #1e40af; padding-bottom: 10px;'>New EC Card Holder Request</h2>");
                sb.Append("<p>Dear Sir/Madam,</p>");
                sb.Append("<p>I hope this email finds you well.</p>");
                sb.Append("<p>Please find below the details for a new EC Card Holder request submitted through the E-KYC portal:</p>");

                sb.Append("<table border='1' cellpadding='10' cellspacing='0' style='border-collapse: collapse; width: 100%; max-width: 650px; margin: 20px 0;'>");
                sb.Append("<tr style='background-color: #1e40af; color: white;'><th colspan='2' align='left'>Primary Property Details</th></tr>");
                sb.Append($"<tr><td style='background-color: #f1f5f9; width: 180px;'><strong>CPID</strong></td><td>{cpid}</td></tr>");
                sb.Append($"<tr><td style='background-color: #f1f5f9;'><strong>Plot No</strong></td><td>{plotNo}</td></tr>");
                sb.Append($"<tr><td style='background-color: #f1f5f9;'><strong>Owner Name</strong></td><td>{ownerName} (Reference)</td></tr>");

                sb.Append("<tr style='background-color: #1e40af; color: white;'><th colspan='2' align='left'>New Card Holder Particulars</th></tr>");
                sb.Append($"<tr><td style='background-color: #f1f5f9;'><strong>Title</strong></td><td>{title}</td></tr>");
                sb.Append($"<tr><td style='background-color: #f1f5f9;'><strong>Full Name</strong></td><td>{name}</td></tr>");
                sb.Append($"<tr><td style='background-color: #f1f5f9;'><strong>Relationship</strong></td><td>{relation}</td></tr>");
                sb.Append($"<tr><td style='background-color: #f1f5f9;'><strong>Contact No</strong></td><td>{contact}</td></tr>");
                sb.Append($"<tr><td style='background-color: #f1f5f9;'><strong>WhatsApp No</strong></td><td>{whatsapp}</td></tr>");
                sb.Append($"<tr><td style='background-color: #f1f5f9;'><strong>Email ID</strong></td><td>{email}</td></tr>");
                sb.Append($"<tr><td style='background-color: #f1f5f9;'><strong>Date of Birth</strong></td><td>{(string.IsNullOrEmpty(dob) ? "N/A" : dob)}</td></tr>");

                // Detailed Profile for New Person
                sb.Append("<tr style='background-color: #1e40af; color: white;'><th colspan='2' align='left'>New Card Holder Profile</th></tr>");
                sb.Append($"<tr><td style='background-color: #f1f5f9;'><strong>Company Name</strong></td><td>{(string.IsNullOrEmpty(company) ? "N/A" : company)}</td></tr>");
                sb.Append($"<tr><td style='background-color: #f1f5f9;'><strong>Designation</strong></td><td>{(string.IsNullOrEmpty(designation) ? "N/A" : designation)}</td></tr>");
                sb.Append($"<tr><td style='background-color: #f1f5f9;'><strong>Education</strong></td><td>{(string.IsNullOrEmpty(education) ? "N/A" : education)}</td></tr>");
                sb.Append($"<tr><td style='background-color: #f1f5f9;'><strong>Business Type</strong></td><td>{(string.IsNullOrEmpty(business) ? "N/A" : business)}</td></tr>");
                sb.Append($"<tr><td style='background-color: #f1f5f9;'><strong>Religion</strong></td><td>{(string.IsNullOrEmpty(religion) ? "N/A" : religion)}</td></tr>");
                sb.Append($"<tr><td style='background-color: #f1f5f9;'><strong>Marital Status</strong></td><td>{maritalStatus}</td></tr>");
                sb.Append($"<tr><td style='background-color: #f1f5f9;'><strong>Residential Address</strong></td><td>{(string.IsNullOrEmpty(residentialAddress) ? "N/A" : residentialAddress)}</td></tr>");

                sb.Append("<tr style='background-color: #1e40af; color: white;'><th colspan='2' align='left'>Reference Context</th></tr>");
                sb.Append($"<tr><td style='background-color: #f1f5f9;'><strong>Property Address</strong></td><td>{fullAddress}</td></tr>");
                sb.Append("</table>");

                sb.Append("<p>The required identification documents (Aadhaar Card, PAN Card, and Photograph) have been attached to this email for your verification and record.</p>");
                sb.Append("<p style='font-style: italic;'>Please process this request at your earliest convenience.</p>");
                sb.Append("<br/><p>Warm regards,<br/><strong>E-KYC Support Team</strong><br/>Aamby Valley City</p>");
                sb.Append("<div style='margin-top: 30px; font-size: 11px; color: #64748b; border-top: 1px solid #e2e8f0; padding-top: 10px;'>This is an automated notification. For assistance, please contact the IT department.</div>");
                sb.Append("</div></body></html>");

                mail.Body = sb.ToString();
                mail.IsBodyHtml = true;

                // Attach files
                if (fuCIFNewAadhaar.HasFile)
                {
                    string fileName = "Aadhaar_" + cpid + "_" + fuCIFNewAadhaar.FileName;
                    mail.Attachments.Add(new Attachment(fuCIFNewAadhaar.PostedFile.InputStream, fileName));
                }
                if (fuCIFNewPAN.HasFile)
                {
                    string fileName = "PAN_" + cpid + "_" + fuCIFNewPAN.FileName;
                    mail.Attachments.Add(new Attachment(fuCIFNewPAN.PostedFile.InputStream, fileName));
                }
                if (fuCIFNewPhoto.HasFile)
                {
                    string fileName = "Photo_" + cpid + "_" + fuCIFNewPhoto.FileName;
                    mail.Attachments.Add(new Attachment(fuCIFNewPhoto.PostedFile.InputStream, fileName));
                }

                SmtpClient smtp = new SmtpClient();
                smtp.Host = HostAdd;
                smtp.EnableSsl = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                NetworkCredential cred = new NetworkCredential(FromEmailid, Pass);
                smtp.Credentials = cred;
                smtp.Port = 25;

                smtp.Send(mail);

                // Success message and hide modal
                string js = "alert('The request has been submitted successfully to the membership department.'); $('#cifDocumentModal').modal('hide');";
                ScriptManager.RegisterStartupScript(this, GetType(), "success", js, true);

                // Clear fields
                txtCIFNewNomineeName.Text = "";
                txtCIFNewNomineeContact.Text = "";
                txtCIFNewNomineeEmail.Text = "";
                txtCIFNewNomineeWhatsApp.Text = "";
                txtCIFNewNomineeDOB.Text = "";
                txtCIFNewNomineeCompany.Text = "";
                txtCIFNewNomineeDesignation.Text = "";
                txtCIFNewNomineeEducation.Text = "";
                txtCIFNewNomineeBusiness.Text = "";
                txtCIFNewNomineeReligion.Text = "";
                txtCIFNewNomineeResidence.Text = "";
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "error", $"alert('Error submitting request: {ex.Message}');", true);
            }
        }

        #endregion
    }
}
