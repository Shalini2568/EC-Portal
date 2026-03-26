using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Configuration;

namespace ecportal
{

    public partial class landing : System.Web.UI.Page
    {
        public string CurrentCPID
        {
            get
            {
                string cpid = Request.QueryString["cpid"];
                return string.IsNullOrEmpty(cpid) ? "" : "?cpid=" + HttpUtility.UrlEncode(cpid);
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string cpidRaw = Request.QueryString["cpid"]?.Trim();
                if (!string.IsNullOrEmpty(cpidRaw))
                {
                    string cpid = Decrypt(cpidRaw.Replace(" ", "+"));
                    if (string.IsNullOrEmpty(cpid)) cpid = cpidRaw;

                    if (!IsActiveCPID(cpid))
                    {
                        lblWelcomeOwner.Text = "No Customer Available";
                        pnlOwnerPhoto.Style["display"] = "none";
                        lblDBError.Text = "Please ensure the CPID is correct and active.";
                        lblDBError.Visible = true;
                        return;
                    }

                    LoadOwnerInfo(cpid);
                    pnlOwnerPhoto.Style["display"] = "flex";
                    
                    // Show NDC card only if eligible
                    pnlNDCCard.Visible = IsNDCEligible(cpid);
                }
                LoadAdvertising();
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

        private void LoadOwnerInfo(string cpid)
        {
            try
            {
                string connString = ConfigurationManager.ConnectionStrings["PMSConnection"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();

                    // 1. Fetch Customer Name - JOIN with CustomerMaster as fallback for Name
                    string nameQuery = @"
                        SELECT TOP 1 ISNULL(NULLIF(PCA.CustomerName, ''), CM.CustomerName) as ResolvedName 
                        FROM PMS.DBO.CP_tblPlotCustomerAssignment PCA
                        LEFT JOIN PMS.DBO.CP_CustomerMaster CM ON PCA.CustomerId = CM.CustomerId
                        WHERE PCA.CPID = @CPID AND PCA.CPIDStatus = 1";
                    
                    using (SqlCommand cmd = new SqlCommand(nameQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@CPID", cpid);
                        object result = cmd.ExecuteScalar();
                        if (result != null && !string.IsNullOrEmpty(result.ToString().Trim()))
                        {
                            System.Globalization.TextInfo textInfo = new System.Globalization.CultureInfo("en-US", false).TextInfo;
                            lblWelcomeOwner.Text = "Welcome, " + textInfo.ToTitleCase(result.ToString().ToLower().Trim());
                        }
                        else
                        {
                            // Clear name if not found to ensure default shows
                            lblWelcomeOwner.Text = "Welcome Citizen";
                            lblDBError.Text = $"Lookup failed for: {cpid}";
                            lblDBError.Visible = true;
                        }
                    }

                    // 2. Fetch Owner Image Path - Look up strictly under OWNER relation
                    string photoQuery = "SELECT TOP 1 ImagePath FROM [PMS].[dbo].[PR_Nominee] WHERE CPID = @CPID AND Relation in ('Self','owner') ORDER BY NomID DESC";

                    
                    using (SqlCommand cmd = new SqlCommand(photoQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@CPID", cpid);
                        object result = cmd.ExecuteScalar();

                        if (result != null && !string.IsNullOrEmpty(result.ToString()))
                        {
                            string imagePath = result.ToString();
                            string fileName = System.IO.Path.GetFileName(imagePath);
                            imgOwnerPhoto.ImageUrl = ResolveUrl($"~/FileHandler.ashx?file={HttpUtility.UrlEncode(fileName)}&folder=.&type=nominee");
                        }
                        else
                        {
                            // No owner photo found - do not show nominee photo
                            imgOwnerPhoto.Visible = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Fallback: Show generic welcome if name lookup failed
                if (string.IsNullOrEmpty(lblWelcomeOwner.Text))
                {
                    lblWelcomeOwner.Text = "Welcome Citizen";
                }
                
                // Hide the photo container entirely on error, rather than showing a nominee photo
                pnlOwnerPhoto.Style["display"] = "none";
                
                lblDBError.Text = "DB Error: " + ex.Message;
                lblDBError.Visible = true;
                System.Diagnostics.Debug.WriteLine("DB Error: " + ex.Message);
            }
        }

        protected void btnSupport_Click(object sender, EventArgs e)
        {
            Response.Redirect("Contact.aspx");
        }

        private void LoadAdvertising()
        {
            try
            {
                string connString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    // Simplified query to target the Advertising table in the default database (PMS)
                    string query = @"SELECT [name], [tag], [fromdate], [todate] FROM Advertising 
                                   WHERE isactive = 1 AND CAST(GETDATE() AS DATE) BETWEEN CAST(fromdate AS DATE) AND CAST(todate AS DATE)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            string adHtml = "";
                            while (dr.Read())
                            {
                                string name = dr["name"].ToString();
                                string tag = dr["tag"].ToString();
                                string fromStr = dr["fromdate"] != DBNull.Value ? Convert.ToDateTime(dr["fromdate"]).ToString("dd MMM") : "";
                                string toStr = dr["todate"] != DBNull.Value ? Convert.ToDateTime(dr["todate"]).ToString("dd MMM") : "";
                                string dateInfo = (!string.IsNullOrEmpty(fromStr) && !string.IsNullOrEmpty(toStr)) ? $" <span class='ad-dates'>({fromStr} - {toStr})</span>" : "";

                                adHtml += $@"<div class='ad-item'><span class='ad-bullet'>•</span><span class='ad-badge'>{name}</span> {tag}{dateInfo}</div>";
                            }

                            if (!string.IsNullOrEmpty(adHtml))
                            {
                                litAdContent.Text = adHtml;
                                litAdContentRepeat.Text = adHtml; // Double for loop
                                pnlAdTicker.Visible = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Surface error to help identify if the table is missing
                lblDBError.Text = "Ad Loader: " + ex.Message;
                lblDBError.Visible = true;
            }
        }

        private bool IsNDCEligible(string cpid)
        {
            try
            {
                string connString = ConfigurationManager.ConnectionStrings["PMSConnection"].ConnectionString;
                using (SqlConnection con = new SqlConnection(connString))
                {
                    // User query condition: StatusofNDCCharge = 1 and [CPIDStatus] = 1
                    string sql = "SELECT COUNT(1) FROM [PMS].[dbo].[CP_tblPlotCustomerAssignment] WHERE CPID = @CPID AND CPIDStatus = 1 AND StatusofNDCCharge = 1";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@CPID", cpid);
                        con.Open();
                        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                    }
                }
            }
            catch { return false; }
        }

        private bool IsActiveCPID(string cpid)
        {
            try
            {
                string connString = ConfigurationManager.ConnectionStrings["PMSConnection"].ConnectionString;
                using (SqlConnection con = new SqlConnection(connString))
                {
                    string sql = "SELECT COUNT(1) FROM [PMS].[dbo].[CP_tblPlotCustomerAssignment] WHERE CPID = @CPID AND CPIDStatus = 1";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@CPID", cpid);
                        con.Open();
                        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                    }
                }
            }
            catch { return false; }
        }
    }
}
