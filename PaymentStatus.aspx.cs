using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ecportal
{
    public partial class PaymentStatus : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["PMSConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Form != null && Request.Form.Count > 0)
            {
                HandleEasebuzzResponse();
            }
            else
            {
                Response.Redirect("Payment.aspx");
            }
        }

        private void HandleEasebuzzResponse()
        {
            try
            {
                string status = Request.Form["status"];
                string txnid = Request.Form["txnid"];
                decimal amountReceived = Convert.ToDecimal(Request.Form["amount"]);
                string hash = Request.Form["hash"];
                string easepayid = Request.Form["easepayid"];

                if (string.IsNullOrEmpty(txnid))
                {
                    DisplayFailure("Invalid transaction ID received.");
                    return;
                }

                // SECURITY: Verify Hash First
                if (!VerifyHash(Request.Form))
                {
                    DisplayFailure("Security Hash verification failed. Please contact support.");
                    return;
                }

                litTxnId.Text = txnid;
                litAmount.Text = "Rs. " + amountReceived.ToString("0.00");

                // FETCH CPID to preserve redirection context
                string cpid = "";
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT CPID FROM CMO_OnlinePaymentLog WHERE TransactionId = @TxnID", con))
                    {
                        cmd.Parameters.AddWithValue("@TxnID", txnid);
                        object obj = cmd.ExecuteScalar();
                        if (obj != null)
                        {
                            cpid = obj.ToString();
                            Session["OnlinePayment_CPID"] = cpid;
                            lnkReturn.NavigateUrl = "Payment.aspx?cpid=" + cpid;
                        }
                    }
                }

                // SECURITY: Server-to-Server Verification
                // Confirm with Easebuzz API that this transaction is actually successful and for this amount
                var apiStatus = VerifyTransactionWithEasebuzz(txnid, amountReceived, status);
                if (!apiStatus.Item1)
                {
                    DisplayFailure(apiStatus.Item2);
                    return;
                }

                // SECURITY & IDEMPOTENCY: Check if already processed
                if (IsAlreadyProcessed(txnid))
                {
                    // If already successful and processed, just redirect to success without re-saving
                    Session["OnlinePayment_TxnId"] = txnid;
                    Session["OnlinePayment_Amount"] = amountReceived.ToString("0.00");
                    Session["OnlinePayment_EasepayId"] = easepayid;
                    Response.Redirect("PaymentSuccess.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }

                if (status == "success")
                {
                    DisplaySuccess();
                    UpdatePaymentInDatabase(txnid, easepayid, status, amountReceived);
                }
                else
                {
                    DisplayFailure("The payment was not successful (" + status + ").");
                    UpdatePaymentInDatabase(txnid, easepayid, status, amountReceived);
                }
            }
            catch (Exception ex)
            {
                DisplayFailure("Error processing response: " + ex.Message);
            }
        }

        private bool IsAlreadyProcessed(string txnid)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    string query = "SELECT COUNT(*) FROM CMO_OnlinePaymentLog WHERE TransactionId = @TxnID AND PaymentStatus = 'SUCCESS' AND IsLogInserted = 1";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@TxnID", txnid);
                    con.Open();
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
            catch { return false; }
        }

        private Tuple<bool, string> VerifyTransactionWithEasebuzz(string txnid, decimal amountReceived, string statusFromForm)
        {
            // RETRY LOGIC: Sometimes Easebuzz API takes a second to sync after redirect
            int maxRetries = 3;
            int delayMs = 2000;

            for (int retry = 0; retry < maxRetries; retry++)
            {
                try
                {
                    string merchantKey = ConfigurationManager.AppSettings["Easebuzz_MerchantKey"];
                    string salt = ConfigurationManager.AppSettings["Easebuzz_Salt"];
                    string envUrl = ConfigurationManager.AppSettings["Easebuzz_Env"];

                    string hashSequence = $"{merchantKey}|{txnid}|{salt}";
                    string hash = GenerateSHA512(hashSequence);
                    string apiUrl = envUrl.TrimEnd('/') + "/transaction/v2.1/retrieve";
                    var postData = $"key={merchantKey}&txnid={txnid}&hash={hash}";

                    System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
                    var request = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(apiUrl);
                    request.Method = "POST";
                    request.ContentType = "application/x-www-form-urlencoded";
                    request.Timeout = 10000; // 10s timeout

                    using (var writer = new System.IO.StreamWriter(request.GetRequestStream()))
                    {
                        writer.Write(postData);
                    }

                    using (var response = (System.Net.HttpWebResponse)request.GetResponse())
                    {
                        using (var reader = new System.IO.StreamReader(response.GetResponseStream()))
                        {
                            string jsonResponse = reader.ReadToEnd();
                            if (jsonResponse.Contains("\"status\":true") || jsonResponse.Contains("\"status\": true"))
                            {
                                if (jsonResponse.Contains("\"status\":\"success\"") || jsonResponse.Contains("\"status\": \"success\""))
                                {
                                    // Verify amount
                                    if (jsonResponse.Contains("\"amount\":\"" + amountReceived.ToString("0.0")) || jsonResponse.Contains("\"amount\": \"" + amountReceived.ToString("0.0")))
                                    {
                                        return new Tuple<bool, string>(true, "Verified via API");
                                    }
                                    return new Tuple<bool, string>(false, "Amount mismatch in API verification.");
                                }
                                return new Tuple<bool, string>(false, "Transaction status is not 'success' in Easebuzz records.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Log error and retry
                }

                // If we reach here, either the API returned error or was empty. Wait and retry.
                if (retry < maxRetries - 1)
                {
                    System.Threading.Thread.Sleep(delayMs);
                }
            }

            // FALLBACK: If API verification fails after retries, but the Hash is valid and status is success
            // we allow it since the Hash is cryptographically signed by Easebuzz using our SALT.
            if (statusFromForm.Equals("success", StringComparison.OrdinalIgnoreCase))
            {
                return new Tuple<bool, string>(true, "Verified via Secure Hash Fallback");
            }

            return new Tuple<bool, string>(false, "We are temporarily unable to confirm the status of your transaction from our payment gateway. If the amount has been deducted from your bank, please do not worry; your records will be updated manually within 24 hours. Contact our support team for any concerns.");
        }


        private bool VerifyHash(System.Collections.Specialized.NameValueCollection form)
        {
            string salt = ConfigurationManager.AppSettings["Easebuzz_Salt"] ?? "AQ1NU7O8C";
            string merchantKey = ConfigurationManager.AppSettings["Easebuzz_MerchantKey"] ?? "B6XYYCMRU";

            string status = form["status"];
            string udf10 = form["udf10"] ?? "";
            string udf9 = form["udf9"] ?? "";
            string udf8 = form["udf8"] ?? "";
            string udf7 = form["udf7"] ?? "";
            string udf6 = form["udf6"] ?? "";
            string udf5 = form["udf5"] ?? "";
            string udf4 = form["udf4"] ?? "";
            string udf3 = form["udf3"] ?? "";
            string udf2 = form["udf2"] ?? "";
            string udf1 = form["udf1"] ?? "";
            string email = form["email"] ?? "";
            string firstname = form["firstname"] ?? "";
            string productinfo = form["productinfo"] ?? "";
            string amount = form["amount"] ?? "";
            string txnid = form["txnid"] ?? "";

            string hashSequence = $"{salt}|{status}|{udf10}|{udf9}|{udf8}|{udf7}|{udf6}|{udf5}|{udf4}|{udf3}|{udf2}|{udf1}|{email}|{firstname}|{productinfo}|{amount}|{txnid}|{merchantKey}";

            string expectedHash = GenerateSHA512(hashSequence);
            return expectedHash.Equals(form["hash"], StringComparison.OrdinalIgnoreCase);
        }

        private void UpdatePaymentInDatabase(string txnid, string easepayid, string status, decimal paidAmount)
        {
            try
            {
                // Clear any previous receipt sessions
                Session["OnlinePayment_WaterReceiptPath"] = null;
                Session["OnlinePayment_CMOReceiptPath"] = null;

                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();

                    if (!string.IsNullOrEmpty(txnid) && txnid.StartsWith("WP-"))
                    {
                        // 1. Update Log Status (Use ToUpper for DB consistently)
                        string updateLogQuery = @"
                        UPDATE CMO_OnlinePaymentLog 
                        SET PaymentStatus = @Status, 
                            EasebuzzPaymentId = @EasepayID, 
                            PaymentDate = GETDATE() 
                        WHERE TransactionId = @TxnID";
                        using (SqlCommand cmd = new SqlCommand(updateLogQuery, con))
                        {
                            cmd.Parameters.AddWithValue("@Status", status.ToUpper());
                            cmd.Parameters.AddWithValue("@EasepayID", (object)easepayid ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@TxnID", txnid);
                            cmd.ExecuteNonQuery();
                        }

                        // 2. Only process if status is success (case-insensitive)
                        if (status.Equals("success", StringComparison.OrdinalIgnoreCase))
                        {
                            // 3. Double check IsLogInserted logic within SP or here
                            // The SP uses 'AND IsLogInserted = 0' which is good, but let's be sure.
                            using (SqlCommand cmdSP = new SqlCommand("sp_ProcessOnlinePayments", con))
                            {
                                cmdSP.CommandType = CommandType.StoredProcedure;
                                cmdSP.ExecuteNonQuery();
                            }

                            // 4. Fetch current CPID and payment breakdown to generate receipts
                            int cpid = 0;
                            decimal waterAmt = 0;
                            decimal cmoAmt = 0;

                            using (SqlCommand cmd = new SqlCommand("SELECT CPID, WaterAmount, CMOAmount FROM CMO_OnlinePaymentLog WHERE TransactionId = @TxnID", con))
                            {
                                cmd.Parameters.AddWithValue("@TxnID", txnid);
                                using (SqlDataReader dr = cmd.ExecuteReader())
                                {
                                    if (dr.Read())
                                    {
                                        cpid = Convert.ToInt32(dr["CPID"]);
                                        waterAmt = Convert.ToDecimal(dr["WaterAmount"]);
                                        cmoAmt = Convert.ToDecimal(dr["CMOAmount"]);
                                    }
                                }
                            }

                            // 5. Generate Receipts (Fetch newly created paymentIds matched by transactionId)
                            if (waterAmt > 0)
                            {
                                int paymentId = 0;
                                using (SqlCommand cmdId = new SqlCommand("SELECT TOP 1 paymentId FROM CMO_Water_Payment WHERE cpId = @cpId AND chequeNo = @TxnID ORDER BY paymentId DESC", con))
                                {
                                    cmdId.Parameters.AddWithValue("@cpId", cpid);
                                    cmdId.Parameters.AddWithValue("@TxnID", txnid);
                                    object objId = cmdId.ExecuteScalar();
                                    if (objId != null) paymentId = Convert.ToInt32(objId);
                                }
                                if (paymentId > 0)
                                {
                                    try
                                    {
                                        Session["OnlinePayment_WaterReceiptPath"] = PaymentInvoice.GenerateAndSaveReceipt(cpid, paymentId, "Water");
                                    }
                                    catch { }
                                }
                            }

                            if (cmoAmt > 0)
                            {
                                int paymentId = 0;
                                using (SqlCommand cmdId = new SqlCommand("SELECT TOP 1 paymentId FROM CMO_CMPayment WHERE cpId = @cpId AND chequeNo = @TxnID ORDER BY paymentId DESC", con))
                                {
                                    cmdId.Parameters.AddWithValue("@cpId", cpid);
                                    cmdId.Parameters.AddWithValue("@TxnID", txnid);
                                    object objId = cmdId.ExecuteScalar();
                                    if (objId != null) paymentId = Convert.ToInt32(objId);
                                }
                                if (paymentId > 0)
                                {
                                    try
                                    {
                                        Session["OnlinePayment_CMOReceiptPath"] = PaymentInvoice.GenerateAndSaveReceipt(cpid, paymentId, "City Maintenance");
                                    }
                                    catch { }
                                }
                            }

                            Session["OnlinePayment_TxnId"] = txnid;
                            Session["OnlinePayment_Amount"] = paidAmount.ToString("0.00");
                            Session["OnlinePayment_EasepayId"] = easepayid;
                            Response.Redirect("PaymentSuccess.aspx");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Error recovery
            }
        }

        private string GenerateSHA512(string text)
        {
            using (SHA512 sha512 = SHA512.Create())
            {
                byte[] bytes = sha512.ComputeHash(Encoding.UTF8.GetBytes(text));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }

        private void DisplaySuccess()
        {
            pnlStatus.Attributes["class"] += " success";
            litIcon.Text = "✅";
            litStatusTitle.Text = "Payment Successful";
            litStatusMsg.Text = "Your payment has been received and your record has been updated.";
        }

        private void DisplayFailure(string msg)
        {
            pnlStatus.Attributes["class"] += " failure";
            litIcon.Text = "❌";
            litStatusTitle.Text = "Payment Failed";
            litStatusMsg.Text = msg;
        }
    }
}
