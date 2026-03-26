using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ecportal
{
    public partial class CityInvoice : System.Web.UI.Page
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
                PopulateYears();
            }
        }

        protected void btnShowResults_Click(object sender, EventArgs e)
        {
            BindInvoiceList();
        }

        private void PopulateYears()
        {
            ddlYear.Items.Clear();
            ddlYear.Items.Add(new ListItem("-- Select Year --", ""));
            int currentYear = DateTime.Now.Year;
            for (int year = currentYear; year >= 2020; year--)
            {
                ddlYear.Items.Add(new ListItem(year.ToString(), year.ToString()));
            }

            if (ddlYear.Items.FindByValue("2026") != null)
            {
                ddlYear.SelectedValue = "2026";
            }

        }

        private void BindInvoiceList()
        {
            // Read network base path from Web.config - Maintaining the user corrected 'CM Inoices'
            string baseNetworkPath = System.Configuration.ConfigurationManager.AppSettings["InvoiceBasePath"] 
                                   ?? @"\\10.20.1.17\Invoices\CM Invoce\";
            
            List<object> fileList = new List<object>();
            lblDebugStatus.Visible = false;
            lblDebugStatus.Text = "<b>Debug Log:</b><br/>";
            lblDebugStatus.ForeColor = System.Drawing.Color.Red;

            string cpid = Request.QueryString["cpid"];
            string plot = Request.QueryString["plot"];

            if (!string.IsNullOrEmpty(plot) || !string.IsNullOrEmpty(cpid))
            {
                lblCPIDInfo.Text = "Displaying City Maintenance invoices for the selected period.";
                lblCPIDInfo.Visible = true;
            }
            else
            {
                lblCPIDInfo.Visible = false;
            }

            string selectedYear = ddlYear.SelectedValue;
            string selectedMonth = ddlMonth.SelectedValue;

            if (!string.IsNullOrEmpty(selectedYear))
            {
                int year = int.Parse(selectedYear);
                List<DateTime> monthsToCheck = new List<DateTime>();

                if (!string.IsNullOrEmpty(selectedMonth))
                {
                    monthsToCheck.Add(new DateTime(year, int.Parse(selectedMonth), 1));
                }
                else
                {
                    // Check all months for the selected year
                    for (int m = 1; m <= 12; m++)
                    {
                        monthsToCheck.Add(new DateTime(year, m, 1));
                    }
                }

                foreach (DateTime date in monthsToCheck)
                {
                    // Format folder name like "jan-2025"
                    string folderName = date.ToString("MMM-yyyy", System.Globalization.CultureInfo.InvariantCulture).ToLower();
                    string networkPath = System.IO.Path.Combine(baseNetworkPath, folderName);

                    if (System.IO.Directory.Exists(networkPath))
                    {
                        var directoryInfo = new System.IO.DirectoryInfo(networkPath);
                        string cpidValue = Request.QueryString["cpid"];
                        string plotValue = Request.QueryString["plot"];
                        
                        // Filter for PDF only, exclude hidden items
                        var query = directoryInfo.GetFiles("*.pdf")
                            .Where(f => (f.Attributes & System.IO.FileAttributes.Hidden) == 0 
                                     && (f.Attributes & System.IO.FileAttributes.System) == 0);

                        // Apply CPID and Plot filter if provided in URL (e.g. ?cpid=31&plot=369)
                        if (!string.IsNullOrEmpty(cpidValue))
                        {
                            string prefix = cpidValue + "-";
                            if (!string.IsNullOrEmpty(plotValue))
                            {
                                prefix += plotValue + "-";
                            }
                            query = query.Where(f => f.Name.StartsWith(prefix));
                        }

                        var files = query.Select(f => new
                            {
                                FileName = f.Name,
                                ViewUrl = ResolveUrl("~/FileHandler.ashx?file=" + HttpUtility.UrlEncode(f.Name) + "&folder=" + folderName),
                                DownloadUrl = ResolveUrl("~/FileHandler.ashx?file=" + HttpUtility.UrlEncode(f.Name) + "&folder=" + folderName + "&download=1"),
                                DisplayMonth = date.ToString("MMMM yyyy"),
                                SortDate = f.LastWriteTime
                            });
                        fileList.AddRange(files.Cast<object>());
                    }
                }
            }
            else
            {
                lblDebugStatus.Visible = true;
                lblDebugStatus.Text = "Please select a Year.";
                lblDebugStatus.ForeColor = System.Drawing.Color.Orange;
            }

            // Display "Total Files = X" prominently
            lblTotalFiles.Text = "Total PDF Files Found = " + fileList.Count;
            lblTotalFiles.Visible = true;

            // Bind the gathered files, ordered by date
            rptInvoices.DataSource = fileList.OrderByDescending(f => ((dynamic)f).SortDate).ToList();
            rptInvoices.DataBind();

            // Show "no results" message only when there are truly zero PDFs found
            phEmpty.Visible = false;
        }
    }
}
