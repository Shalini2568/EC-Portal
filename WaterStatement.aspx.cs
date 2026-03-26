using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ecportal
{
    public partial class WaterStatement : System.Web.UI.Page
    {
        public string CurrentCPID
        {
            get
            {
                string cpid = Request.QueryString["cpid"];
                return string.IsNullOrEmpty(cpid) ? "" : "?cpid=" + HttpUtility.UrlEncode(cpid);
            }
        }

        string connStr = ConfigurationManager.ConnectionStrings["PMSConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string cpid = Request.QueryString["cpid"];
                if (!string.IsNullOrEmpty(cpid))
                {
                    lblCPIDDisplay.Text = cpid;
                    
                    // Set default dates to show historical data (including Feb 2026 seen in SSMS)
                    txtFromDate.Text = "2026-01-01";
                    txtToDate.Text = DateTime.Now.ToString("yyyy-MM-dd");

                    LoadCustomerBasicInfo(cpid);
                    LoadStatement(cpid, txtFromDate.Text, txtToDate.Text);
                }
                else
                {
                    lblCPIDDisplay.Text = "Not Provided";
                    btnGenerate.Enabled = false;
                }
                DataBind();
            }
        }

        private void LoadCustomerBasicInfo(string cpid)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    string query = "SELECT CustomerName, PlotNo FROM [PMS].[dbo].[CP_tblPlotCustomerAssignment] WHERE CPID = @CPID";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@CPID", cpid);
                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        lblName.Text = dr["CustomerName"].ToString();
                        lblFlat.Text = dr["PlotNo"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                // Silent fail or log
            }
        }

        private void LoadStatement(string cpid, string fromDate, string toDate)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    SqlCommand cmd = new SqlCommand("[WaterBilling].[dbo].[sp_GetMonthlySummaryReport]", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CPID", string.IsNullOrEmpty(cpid) || cpid == "Not Provided" ? (object)DBNull.Value : cpid);
                    cmd.Parameters.AddWithValue("@FromDate", string.IsNullOrEmpty(fromDate) ? (object)DBNull.Value : fromDate);
                    cmd.Parameters.AddWithValue("@ToDate", string.IsNullOrEmpty(toDate) ? (object)DBNull.Value : toDate);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvStatement.DataSource = dt;
                    gvStatement.DataBind();

                    lblPeriod.Text = $"{DateTime.Parse(fromDate):dd MMM yyyy} to {DateTime.Parse(toDate):dd MMM yyyy}";
                    lblDateIssued.Text = DateTime.Now.ToString("dd MMM yyyy HH:mm");

                    if (dt.Rows.Count > 0)
                    {
                        // The SP is ordered by DebitNote DESC, so the first row is the most recent
                        DataRow latestRow = dt.Rows[0];
                        
                        // Extract Property Type (PlotType)
                        if (dt.Columns.Contains("PlotType"))
                        {
                            lblPlotType.Text = latestRow["PlotType"].ToString();
                        }

                        decimal openingBal = latestRow["PREVOS"] != DBNull.Value ? Convert.ToDecimal(latestRow["PREVOS"]) : 0;
                        decimal currentCharges = 0;
                        decimal payments = 0;
                        decimal netPayable = latestRow["PayableAmount"] != DBNull.Value ? Convert.ToDecimal(latestRow["PayableAmount"]) : 0;

                        // Calculate totals for the selected period
                        foreach (DataRow row in dt.Rows)
                        {
                            if (row["cmpAmount"] != DBNull.Value)
                                currentCharges += Convert.ToDecimal(row["cmpAmount"]);
                            
                            if (row["PaymentMade"] != DBNull.Value)
                                payments += Convert.ToDecimal(row["PaymentMade"]);
                        }

                        lblKPIOpening.Text = "₹" + openingBal.ToString("N2");
                        lblKPICurrent.Text = "₹" + currentCharges.ToString("N2");
                        lblKPIPayments.Text = "₹" + payments.ToString("N2");
                        lblKPINetPayable.Text = "₹" + netPayable.ToString("N2");

                        // Compatibility for old hidden label
                        lblTotalAmount.Text = "₹" + netPayable.ToString("N2");
                        divSummary.Visible = true;
                    }
                    else
                    {
                        lblKPIOpening.Text = "₹0.00";
                        lblKPICurrent.Text = "₹0.00";
                        lblKPIPayments.Text = "₹0.00";
                        lblKPINetPayable.Text = "₹0.00";
                        divSummary.Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "error", $"alert('Error loading report: {ex.Message.Replace("'", "")}');", true);
            }
        }

        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            string cpid = lblCPIDDisplay.Text;
            if (string.IsNullOrEmpty(cpid) || cpid == "Not Provided") return;

            LoadStatement(cpid, txtFromDate.Text, txtToDate.Text);
        }

        protected void btnPayNow_Click(object sender, EventArgs e)
        {
            string cpid = lblCPIDDisplay.Text;
            if (!string.IsNullOrEmpty(cpid) && cpid != "Not Provided")
            {
                // Redirect to the existing Payment page with the CPID
                Response.Redirect("Payment.aspx?cpid=" + HttpUtility.UrlEncode(cpid));
            }
        }
    }
}
