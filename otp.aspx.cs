using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Configuration;
using System.Net;
using System.Collections.Specialized;
using System.Text;

namespace ecportal
{
    public partial class otp : System.Web.UI.Page
    {
        private string connOTP = ConfigurationManager.ConnectionStrings["OTPConnection"].ConnectionString;

        public string RequestedCPID
        {
            get => Request.QueryString["cpid"];
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            ((emaster)this.Master).HideNavbar = true;
            if (!IsPostBack)
            {
                string cpid = RequestedCPID;
                if (string.IsNullOrEmpty(cpid))
                {
                    // No CPID provided: Load the Test/Demo state
                    lblGuestName.Text = "Demo User";
                    ViewState["CustomerMobile"] = "9923869458";
                    txtPhoneNumber.Text = "+91 99******58";
                }
                else
                {
                    LoadCustomerPhone(cpid);
                }
            }
        }

        private void LoadCustomerPhone(string cpid)
        {
            try
            {
                string connString = ConfigurationManager.ConnectionStrings["PMSConnection"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    // Unified query for both Name and Mobile
                    string query = "SELECT TOP 1 CustomerName, CustomerMobile FROM PMS.DBO.CP_tblPlotCustomerAssignment WHERE CPID = @CPID OR PlotNo = @CPID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CPID", cpid);
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                string name = dr["CustomerName"]?.ToString();
                                string phone = dr["CustomerMobile"]?.ToString();

                                lblGuestName.Text = !string.IsNullOrWhiteSpace(name) ? name : "Guest User";
                                
                                if (!string.IsNullOrEmpty(phone))
                                {
                                    // Clean phone number (digits only)
                                    phone = System.Text.RegularExpressions.Regex.Replace(phone, @"[^\d]", "");
                                    if (phone.Length > 10) phone = phone.Substring(phone.Length - 10);
                                    
                                    ViewState["CustomerMobile"] = phone;
                                    
                                    if (phone.Length >= 10)
                                        txtPhoneNumber.Text = "+91 " + phone.Substring(0, 2) + "******" + phone.Substring(phone.Length - 4);
                                    else
                                        txtPhoneNumber.Text = phone;
                                }
                                else
                                {
                                    txtPhoneNumber.Text = "No Mobile Registered";
                                }
                            }
                            else
                            {
                                lblGuestName.Text = "Guest User";
                                txtPhoneNumber.Text = "Customer Not Found";
                            }
                        }
                    }
                }
            }
            catch (Exception ex) 
            { 
                lblGuestName.Text = "Guest User";
                System.Diagnostics.Debug.WriteLine("Fetch Error: " + ex.Message);
            }
        }

        private string GenerateOTP() => new Random().Next(100000, 999999).ToString();

        private bool SendWhatsAppOTP(string mobile, string otp, string name)
        {
            try
            {
                using (var client = new WebClient())
                {
                    var values = new NameValueCollection();
                    values["authToken"] = "U2FsdGVkX1+VEZYKxvEPTx63yisXg8l8EamjbJWmgUQGrC36whtEcmuGlhIlsoWRgFNIa1f07Raj7TwF91LAOH9I+2uTV5Py2FV/oV4A6OpW4s3GWpt2TNAa3+0TYZ8tj5xlfpJ7kRoUTe0HsYt9PrPrBCZD9LFTl6eu51ItXBwXoFYmtwRb4DamTPM3LjTe";
                    values["originWebsite"] = "https://www.aambyvalley.com/";
                    values["sendto"] = "919923869458"; // DEMO OVERRIDE: Always send to user's number for testing
                  //  values["sendto"] = mobile; // DEMO OVERRIDE: Always send to user's number for testing
                    values["templateName"] = "textonly";
                    values["language"] = "en";
                    values["data[0]"] = name;
                    values["data[1]"] = $"Your ECS verification code is: {otp}. Valid for 15 mins. Do not share.";

                    byte[] response = client.UploadValues("https://app.11za.in/apis/template/sendTemplate/", values);
                    string responseString = Encoding.Default.GetString(response);
                    return true; // WebClient throws exception on error, so if we reach here, it's success.
                }
            }
            catch { return false; }
        }

        private string GetConnectionString() => string.IsNullOrEmpty(RequestedCPID) 
            ? ConfigurationManager.ConnectionStrings["OTPConnection"].ConnectionString 
            : ConfigurationManager.ConnectionStrings["PMSConnection"].ConnectionString;

        private void SaveOTP(string cpid, string mobile, string otp, string name)
        {
            string connString = GetConnectionString();
            using (SqlConnection con = new SqlConnection(connString))
            {
                con.Open();
                string sql;
                if (string.IsNullOrEmpty(RequestedCPID))
                {
                    // DEMO MODE: Local database 'otp' and 'OTP_Verification' table
                    sql = "INSERT INTO OTP_Verification (CPID, MobileNumber, OTPCode, GeneratedAt, IsVerified, ExpiresAt) " + 
                          "VALUES (@CPID, @Mobile, @OTP, GETDATE(), 0, DATEADD(hour, 24, GETDATE()))";
                }
                else
                {
                    // LIVE MODE: Production database 'PMS' and 'ECOTP_Verification' table
                    sql = "INSERT INTO ECOTP_Verification (cpid, Name, Mobile, otpcode, createdate, isVerified, resendFlag, flag, expiresAt) " + 
                          "VALUES (@CPID, @Name, @Mobile, @OTP, GETDATE(), 0, 0, 0, DATEADD(hour, 24, GETDATE()))";
                }

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@CPID", cpid);
                    cmd.Parameters.AddWithValue("@Mobile", mobile);
                    cmd.Parameters.AddWithValue("@OTP", otp);
                    
                    // Column 'Name' only exists in the live table
                    if (!string.IsNullOrEmpty(RequestedCPID))
                        cmd.Parameters.AddWithValue("@Name", name);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        protected void btnSendOTP_Click(object sender, EventArgs e)
        {
            try
            {
                // FOR TESTING: Always use the user's provided number 9923869458
                string mobile = "9923869458"; 
                string otp = GenerateOTP();
                
                // Save OTP to database first.
                // The database expects an INT for cpid, so we use 0 for the 'DEMO' scenario or try to parse RequestedCPID
                int cpidVal = 0;
                int.TryParse(RequestedCPID, out cpidVal);

                SaveOTP(cpidVal.ToString(), mobile, otp, lblGuestName.Text);

                if (SendWhatsAppOTP(mobile, otp, lblGuestName.Text))
                {
                    btnSendOTP.Enabled = false;
                    btnSendOTP.CssClass = "btn-send-otp sent-success";
                    btnSendOTP.Text = "<svg width='18' height='18' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='3' stroke-linecap='round' stroke-linejoin='round'><polyline points='20 6 9 17 4 12'></polyline></svg><span>OTP Sent</span>";
                    
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "showToast('OTP sent to your WhatsApp number.');", true);
                }
                else
                {
                    lblError.Text = "Failed to send OTP.";
                    pnlError.Visible = true;
                }
            }
            catch (Exception ex)
            {
                lblError.Text = "Error: " + ex.Message;
                pnlError.Visible = true;
            }
        }

        protected void btnVerify_Click(object sender, EventArgs e)
        {
            string entered = txtOTP.Text.Trim();
            // FOR TESTING: Verify against the fixed mobile number
            string mobile = "9923869458"; 
            string connString = GetConnectionString();
            bool isDemo = string.IsNullOrEmpty(RequestedCPID);
            
            using (SqlConnection con = new SqlConnection(connString))
            {
                con.Open();
                string sqlSelection;
                if (isDemo)
                {
                    sqlSelection = "SELECT TOP 1 Id as rowID, OTPCode, ExpiresAt FROM OTP_Verification WHERE MobileNumber=@Mobile AND IsVerified=0 ORDER BY Id DESC";
                }
                else
                {
                    sqlSelection = "SELECT TOP 1 otpID as rowID, otpcode as OTPCode, expiresAt as ExpiresAt FROM ECOTP_Verification WHERE Mobile=@Mobile AND isVerified=0 ORDER BY otpID DESC";
                }
                
                int? recordId = null;
                string correctCode = null;
                DateTime? expiry = null;

                using (SqlCommand cmd = new SqlCommand(sqlSelection, con))
                {
                    cmd.Parameters.AddWithValue("@Mobile", mobile);
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            recordId = Convert.ToInt32(dr["rowID"]);
                            correctCode = dr["OTPCode"].ToString();
                            expiry = (DateTime)dr["ExpiresAt"];
                        }
                    }
                }

                if (recordId != null)
                {
                    if (correctCode == entered && expiry > DateTime.Now)
                    {
                        string sqlUpdate = isDemo 
                            ? "UPDATE OTP_Verification SET IsVerified=1 WHERE Id=@ID" 
                            : "UPDATE ECOTP_Verification SET isVerified=1, flag=1 WHERE otpID=@ID";
                            
                        using (SqlCommand cmdUpdate = new SqlCommand(sqlUpdate, con))
                        {
                            cmdUpdate.Parameters.AddWithValue("@ID", recordId);
                            cmdUpdate.ExecuteNonQuery();
                        }
                        
                        ClientScript.RegisterStartupScript(this.GetType(), "ok", "showToast('Verification successful!'); setTimeout(() => window.location='landing.aspx', 2000);", true);
                    }
                    else
                    {
                        if (!isDemo)
                        {
                            // Update resendFlag only on live database
                            new SqlCommand("UPDATE ECOTP_Verification SET resendFlag=1 WHERE otpID=" + recordId, con).ExecuteNonQuery();
                        }

                        lblError.Text = "Incorrect OTP entered. Please try again or click resend below.";
                        pnlError.Visible = true;
                    }
                }
                else
                {
                    lblError.Text = "No active OTP found. Please click resend.";
                    pnlError.Visible = true;
                }
            }
        }

        protected void btnResend_Click(object sender, EventArgs e) => btnSendOTP_Click(sender, e);
    }
}