using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ecportal
{
    public partial class Payment : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["PMSConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["cpid"] != null)
                {
                    string cpidStr = Request.QueryString["cpid"].ToString().Replace(" ", "+");
                    string decryptedCpid = Decrypt(cpidStr);

                    // If decryption fails (e.g. they pass plain text like "34"), we'll use the plain text
                    // User explicitly wants to allow direct CPID access (e.g. ?cpid=31)
                    if (string.IsNullOrEmpty(decryptedCpid))
                    {
                        decryptedCpid = cpidStr;
                    }

                    LoadCustomerData(decryptedCpid);
                }
                else
                {
                    ShowMsg("Invalid Customer", true);
                }
            }
        }

        private string Decrypt(string base64EncodedData)
        {
            try
            {
                var base64EncodedBytes = System.Convert.FromBase64String(base64EncodedData);
                return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
            }
            catch { return ""; }
        }

        private void LoadCustomerData(string search)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    string query = @"
                        DECLARE @CPID NVARCHAR(50);
                        SELECT TOP 1 @CPID = CPID FROM [PMS].[dbo].[CP_tblPlotCustomerAssignment] 
                        WHERE (CPID = @Search OR PlotNo = @Search) AND CPIDStatus = 1;

                        IF @CPID IS NOT NULL
                        BEGIN
                            -- 1. Basic Info
                            SELECT TOP 1 PCA.CPID, PCA.CustomerName, PCA.PlotNo, ISNULL(PM.Zone, 'N/A') AS Zone
                            FROM [PMS].[dbo].[CP_tblPlotCustomerAssignment] PCA
                            LEFT JOIN [PMS].[dbo].[PR_PlotMaster] PM ON PCA.PlotNo = PM.PlotNo
                            WHERE PCA.CPID = @CPID;

                            -- 2. Maintenance & Disconnection Check
                            SELECT 
                                (SELECT COUNT(*) FROM [PMS].[dbo].[PY_ECPaymentLink] WHERE CPID = @CPID AND IsDisconnected = 1) as IsDisconnectedCount,
                                (SELECT COUNT(*) FROM [PMS].[dbo].[PY_ECPaymentLink] WHERE CPID = @CPID AND CAST(GETDATE() AS DATE) BETWEEN CAST(MaintFromDate AS DATE) AND CAST(MaintToDate AS DATE)) as IsMaintCount;

                            -- 3. Water Outstanding
                            SELECT 
                                (SELECT TOP (1) [PayableAmount] FROM [WaterBilling ].[dbo].[tblWaterMonthlyInvoice] WHERE CPID = @CPID ORDER BY DebitNote DESC) as LastWaterPayable,
                                (SELECT ISNULL(SUM(chequeAmount), 0) FROM [PMS].[dbo].[CMO_Water_Payment] WHERE cpId = @CPID AND CheckStatus = 1) as TotalWaterPaid;

                            -- 4. CMO Outstanding
                            SELECT 
                                (SELECT TOP (1) [PayableAmt] FROM [PMS].[dbo].[CMO_MonthlyInvoice] WHERE CPID = @CPID ORDER BY BillForMonthYear DESC) as LastCMOPayable,
                                (SELECT ISNULL(SUM(chequeAmount), 0) FROM [PMS].[dbo].[CMO_CMPayment] WHERE cpId = @CPID AND isDeleted = 0) as TotalCMOPaid;
                        END";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Search", search);
                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    // 1. Basic Info
                    if (dr.Read())
                    {
                        string cpid = dr["CPID"].ToString();
                        litCPID.Text = cpid;
                        litCustomerName.Text = dr["CustomerName"].ToString();
                        litPlotNo.Text = dr["PlotNo"].ToString();
                        litZone.Text = dr["Zone"].ToString();

                        // 2. Checks
                        if (dr.NextResult() && dr.Read())
                        {
                            int disconnected = Convert.ToInt32(dr["IsDisconnectedCount"]);
                            int maintenance = Convert.ToInt32(dr["IsMaintCount"]);

                            if (disconnected > 0)
                            {
                                pnlDetails.Visible = false;
                                ShowMsg("<div class='alert alert-danger p-3 mt-4 mb-0'><h5 class='fw-bold mb-1'><i class='fas fa-exclamation-triangle me-2'></i>Service Disconnected</h5><p class='small mb-0'>Online payment is unavailable for this account. Please contact helpdesk.</p></div>", false);
                                return;
                            }

                            if (maintenance > 0)
                            {
                                pnlDetails.Visible = false;
                                ShowMsg("<div class='alert alert-info p-3 mt-4 mb-0'><h5 class='fw-bold mb-1'><i class='fas fa-tools me-2'></i>Maintenance Mode</h5><p class='small mb-0'>Scheduled maintenance is in progress. Please try again later.</p></div>", false);
                                return;
                            }
                        }

                        // 3. Water Outstanding
                        if (dr.NextResult() && dr.Read())
                        {
                            decimal payable = dr["LastWaterPayable"] != DBNull.Value ? Convert.ToDecimal(dr["LastWaterPayable"]) : 0;
                            decimal paid = dr["TotalWaterPaid"] != DBNull.Value ? Convert.ToDecimal(dr["TotalWaterPaid"]) : 0;
                            litWaterOS.Text = (payable - paid).ToString("0.00");
                        }

                        // 4. CMO Outstanding
                        if (dr.NextResult() && dr.Read())
                        {
                            decimal payable = dr["LastCMOPayable"] != DBNull.Value ? Convert.ToDecimal(dr["LastCMOPayable"]) : 0;
                            decimal paid = dr["TotalCMOPaid"] != DBNull.Value ? Convert.ToDecimal(dr["TotalCMOPaid"]) : 0;
                            litCMOOS.Text = (payable - paid).ToString("0.00");
                        }

                        pnlDetails.Visible = true;
                        lblMsg.Text = "";
                    }
                    else
                    {
                        pnlDetails.Visible = false;
                        ShowMsg("Customer not found or inactive.", true);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMsg("Error: " + ex.Message, true);
            }
        }

        protected void btnPayNow_Click(object sender, EventArgs e)
        {
            decimal waterAmt = 0, cmoAmt = 0;
            decimal.TryParse(txtWaterPay.Text, out waterAmt);
            decimal.TryParse(txtCMOPay.Text, out cmoAmt);

            // SECURITY: Individual amounts must be non-negative to prevent sum-manipulation
            if (waterAmt < 0 || cmoAmt < 0)
            {
                ShowMsg("Invalid payment amounts entered.", true);
                return;
            }

            decimal total = waterAmt + cmoAmt;

            if (total <= 0)
            {
                ShowMsg("Total amount must be greater than zero.", true);
                return;
            }

            string txnid = "WP-" + litCPID.Text + "-" + DateTime.Now.Ticks;

            // Save to Log
            SavePaymentLog(txnid, waterAmt, cmoAmt, total);

            // Fetch Customer Contacts for Easebuzz
            string email = "softwareteam@aambyvalley.com";
            string phone = "9876543210";
            string firstName = litCustomerName.Text.Split(' ')[0];
            if (string.IsNullOrEmpty(firstName)) firstName = "Customer";
            firstName = System.Text.RegularExpressions.Regex.Replace(firstName, @"[^a-zA-Z0-9]", "");

            using (SqlConnection con = new SqlConnection(connStr))
            {
                string contactQuery = "SELECT TOP 1 CustomerEmail, CustomerMobile FROM CP_tblPlotCustomerAssignment WHERE CPID = @CPID";
                SqlCommand cmd = new SqlCommand(contactQuery, con);
                cmd.Parameters.AddWithValue("@CPID", litCPID.Text);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    string dbEmail = dr["CustomerEmail"]?.ToString().Trim();
                    if (!string.IsNullOrEmpty(dbEmail)) email = dbEmail.Split(';', ',')[0];

                    string dbPhone = dr["CustomerMobile"]?.ToString().Trim();
                    if (!string.IsNullOrEmpty(dbPhone))
                    {
                        phone = System.Text.RegularExpressions.Regex.Replace(dbPhone, @"[^\d]", "");
                        if (phone.Length > 10) phone = phone.Substring(phone.Length - 10);
                        if (phone.Length < 10) phone = "9876543210";
                    }
                }
                dr.Close();
            }

            // Easebuzz Integration
            string merchantKey = ConfigurationManager.AppSettings["Easebuzz_MerchantKey"];
            string salt = ConfigurationManager.AppSettings["Easebuzz_Salt"];
            string envUrl = ConfigurationManager.AppSettings["Easebuzz_Env"];
            string surl = ConfigurationManager.AppSettings["Easebuzz_SURL"];
            string furl = ConfigurationManager.AppSettings["Easebuzz_FURL"];

            // For this specific page, we want it to redirect back to our new Success page if we can, 
            // but the system has a global SURL/FURL. Let's see if we can override or if we should use the global one.
            // The user wants a custom Success Page redirect after transaction.

            string productInfo = $"Water CMO Payment Plot {litPlotNo.Text}";
            productInfo = System.Text.RegularExpressions.Regex.Replace(productInfo, @"[^a-zA-Z0-9\s\-]", "");
            if (productInfo.Length > 45) productInfo = productInfo.Substring(0, 45);

            // Hash Sequence: key|txnid|amount|productinfo|firstname|email|udf1|udf2|udf3|udf4|udf5|udf6|udf7|udf8|udf9|udf10|salt
            string hashSequence = $"{merchantKey}|{txnid}|{total:0.00}|{productInfo}|{firstName}|{email}|||||||||||{salt}";
            string hash = GenerateSHA512(hashSequence);

            // Prepare Auto-Post Form to Easebuzz
            // Note: Standard Easebuzz pay API uses /payment/initiateLink (for access keys) 
            // OR direct post to https://pay.easebuzz.in/pay/ (for seamless)
            // Existing logic uses InitiateEasebuzzPayment which gets an access key.

            try
            {
                InitiateDirectPayment(merchantKey, txnid, total, productInfo, firstName, email, phone, surl, furl, hash, envUrl);
            }
            catch (Exception ex)
            {
                ShowMsg("Easebuzz Error: " + ex.Message, true);
            }
        }

        private void InitiateDirectPayment(string key, string txnid, decimal amount, string product, string name, string email, string phone, string surl, string furl, string hash, string envUrl)
        {
            // Generate POST Data
            var postParams = new System.Collections.Specialized.NameValueCollection();
            postParams.Add("key", key);
            postParams.Add("txnid", txnid);
            postParams.Add("amount", amount.ToString("0.00"));
            postParams.Add("productinfo", product);
            postParams.Add("firstname", name);
            postParams.Add("phone", phone);
            postParams.Add("email", email);
            postParams.Add("surl", surl);
            postParams.Add("furl", furl);
            postParams.Add("hash", hash);

            StringBuilder postDataBuilder = new StringBuilder();
            foreach (string k in postParams.Keys)
            {
                if (postDataBuilder.Length > 0) postDataBuilder.Append("&");
                postDataBuilder.Append(HttpUtility.UrlEncode(k) + "=" + HttpUtility.UrlEncode(postParams[k]));
            }
            string postData = postDataBuilder.ToString();

            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
            System.Net.HttpWebRequest request = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(envUrl.TrimEnd('/') + "/payment/initiateLink");
            request.Method = "POST";
            request.ContentType = "application/x-www-form-urlencoded";

            using (System.IO.StreamWriter writer = new System.IO.StreamWriter(request.GetRequestStream()))
            {
                writer.Write(postData);
            }

            string accessKey = "";
            using (System.Net.HttpWebResponse response = (System.Net.HttpWebResponse)request.GetResponse())
            {
                using (System.IO.StreamReader reader = new System.IO.StreamReader(response.GetResponseStream()))
                {
                    string jsonResponse = reader.ReadToEnd();
                    if (jsonResponse.Contains("\"status\":1") || jsonResponse.Contains("\"status\": 1"))
                    {
                        int start = jsonResponse.IndexOf("\"data\":\"") + 8;
                        if (start < 8) start = jsonResponse.IndexOf("\"data\": \"") + 9;

                        int end = jsonResponse.IndexOf("\"", start);
                        accessKey = jsonResponse.Substring(start, end - start);
                    }
                    else
                    {
                        throw new Exception("Easebuzz API Error: " + jsonResponse);
                    }
                }
            }

            if (!string.IsNullOrEmpty(accessKey))
            {
                string finalRedirectUrl = envUrl.TrimEnd('/') + "/pay/" + accessKey;
                Response.Redirect(finalRedirectUrl, false);
                Context.ApplicationInstance.CompleteRequest();
            }
        }

        private void SavePaymentLog(string txnid, decimal water, decimal cmo, decimal total)
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = @"INSERT INTO CMO_OnlinePaymentLog 
                    (TransactionId, CPID, PlotNo, WaterAmount, CMOAmount, TotalAmount, PaymentStatus)
                    VALUES (@TxnID, @CPID, @Plot, @Water, @CMO, @Total, 'INITIATED')";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@TxnID", txnid);
                cmd.Parameters.AddWithValue("@CPID", litCPID.Text);
                cmd.Parameters.AddWithValue("@Plot", litPlotNo.Text);
                cmd.Parameters.AddWithValue("@Water", water);
                cmd.Parameters.AddWithValue("@CMO", cmo);
                cmd.Parameters.AddWithValue("@Total", total);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private string GenerateSHA512(string text)
        {
            using (SHA512 sha512 = SHA512.Create())
            {
                byte[] bytes = sha512.ComputeHash(Encoding.UTF8.GetBytes(text));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                    builder.Append(bytes[i].ToString("x2"));
                return builder.ToString();
            }
        }

        private void ShowMsg(string msg, bool isError)
        {
            lblMsg.Text = msg;
            lblMsg.CssClass = isError ? "mt-3 d-block text-center fw-bold text-danger mb-3" : "mt-3 d-block text-center fw-bold text-success mb-3";
        }
    }
}
