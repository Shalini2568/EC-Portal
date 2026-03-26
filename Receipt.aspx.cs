using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ecportal
{
    public partial class Receipt : System.Web.UI.Page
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
                // Initialize labels
                lblDebugStatus.Visible = false;
                lblTotalFiles.Visible = false;

                // Initialize years
                PopulateYears();

                // Auto-bind if CPID is provided in URL
                if (!string.IsNullOrEmpty(Request.QueryString["cpid"]))
                {
                    // Default to Water receipt type and bind automatically
                    if (ddlReceiptType.Items.FindByValue("Water") != null)
                    {
                        ddlReceiptType.SelectedValue = "Water";
                    }
                    BindReceiptList();
                }
            }
        }



        public void btnShowResults_Click(object sender, EventArgs e)
        {
            BindReceiptList();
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

            // Set 2026 as the default selected year
            if (ddlYear.Items.FindByValue("2026") != null)
            {
                ddlYear.SelectedValue = "2026";
            }
        }

        private void BindReceiptList()
        {
            string selectedType = ddlReceiptType.SelectedValue;
            string cpid = Request.QueryString["cpid"];

            if (!string.IsNullOrEmpty(cpid))
            {
                lblCPIDInfo.Text = "Displaying receipts for the selected date.";
                lblCPIDInfo.Visible = true;
            }
            else
            {
                lblCPIDInfo.Visible = false;
            }

            if (string.IsNullOrEmpty(selectedType))
            {
                rptReceipts.DataSource = null;
                rptReceipts.DataBind();
                phEmpty.Visible = false;
                lblDebugStatus.Visible = false;
                lblTotalFiles.Visible = false;
                return;
            }

            // Determine paths and type for FileHandler
            string configKey = selectedType == "Water" ? "WaterReceiptBasePath" : "CMReceiptBasePath";
            string defaultPath = selectedType == "Water" 
                ? @"\\10.4.1.18\Invoices\Water Payment Receipt\"
                : @"\\10.4.1.18\Invoices\CM Payment Receipt\";
        
            string fileHandlerType = selectedType == "Water" ? "water_receipt" : "cm_receipt";

            string baseNetworkPath = System.Configuration.ConfigurationManager.AppSettings[configKey] ?? defaultPath;
            List<object> receiptList = new List<object>();

            string selectedYear = ddlYear.SelectedValue;
            string selectedMonth = ddlMonth.SelectedValue;

            lblDebugStatus.Visible = true;
            lblDebugStatus.Text = "<b>Scanning for receipts...</b><br/>";
            lblDebugStatus.ForeColor = System.Drawing.Color.Blue;
            lblTotalFiles.Visible = false;
            phEmpty.Visible = false;

            try
            {
                if (System.IO.Directory.Exists(baseNetworkPath))
                {
                    var rootDir = new System.IO.DirectoryInfo(baseNetworkPath);
                    
                    // Filter for PDF files
                    var pdfFilesQuery = rootDir.GetFiles("*.pdf", System.IO.SearchOption.AllDirectories)
                        .Where(f => (f.Attributes & System.IO.FileAttributes.Hidden) == 0);

                    // Apply CPID filter if provided
                    if (!string.IsNullOrEmpty(cpid))
                    {
                        pdfFilesQuery = pdfFilesQuery.Where(f => f.Name.StartsWith(cpid + "_") || f.Name.StartsWith(cpid + "-"));
                    }

                    foreach (var f in pdfFilesQuery)
                    {
                        // Get the relative path from the root directory to check for Year/Month in any parent folder
                        string relativePath = f.FullName.Replace(rootDir.FullName, "").ToUpper();
                        string fileYear = f.LastWriteTime.ToString("yyyy");
                        string fileMonth = f.LastWriteTime.ToString("MM");
                        
                        bool matchesFilters = true;
                        
                        // Filter by Year
                        if (!string.IsNullOrEmpty(selectedYear))
                        {
                            // Match if year is in path OR matches the file's modified year
                            if (!relativePath.Contains(selectedYear) && fileYear != selectedYear) 
                                matchesFilters = false;
                        }
                        
                        // Filter by Month
                        if (matchesFilters && !string.IsNullOrEmpty(selectedMonth))
                        {
                            string monthName = GetMonthName(selectedMonth).ToUpper(); // "MARCH"
                            string monthShort = GetMonthShort(selectedMonth).ToUpper(); // "MAR"
                            
                            // Match if month name/short is in path OR matches the file's modified month
                            if (!relativePath.Contains(monthName) && !relativePath.Contains(monthShort) && fileMonth != selectedMonth)
                                matchesFilters = false;
                        }

                        if (matchesFilters)
                        {
                            string folderPart = f.Directory.FullName == rootDir.FullName ? "." : f.Directory.Name;
                            receiptList.Add(new
                            {
                                ReceiptId = f.Name.Split('_')[0].Replace(".pdf", ""),
                                ReceiptMonth = f.Directory.Name.Replace("-", " ").ToUpper(),
                                Amount = "N/A",
                                Date = f.LastWriteTime.ToString("dd-MMM-yyyy"),
                                FileName = f.Name,
                                FilePath = ResolveUrl($"~/FileHandler.ashx?file={HttpUtility.UrlEncode(f.Name)}&folder={HttpUtility.UrlEncode(folderPart)}&type={fileHandlerType}"),
                                DownloadPath = ResolveUrl($"~/FileHandler.ashx?file={HttpUtility.UrlEncode(f.Name)}&folder={HttpUtility.UrlEncode(folderPart)}&type={fileHandlerType}&download=1"),
                                SortDate = f.LastWriteTime
                            });
                        }
                    }
                }
                else
                {
                    lblDebugStatus.Text = $"<b>Directory Not Found:</b> {baseNetworkPath}<br/>Please check network connectivity or configuration.";
                    lblDebugStatus.ForeColor = System.Drawing.Color.Red;
                }
            }
            catch (Exception ex)
            {
                lblDebugStatus.Text = $"<b>Error accessing files:</b> {ex.Message}";
                lblDebugStatus.ForeColor = System.Drawing.Color.Red;
            }

            // Bind to Repeater
            if (receiptList.Count > 0)
            {
                lblDebugStatus.Visible = false;
                lblTotalFiles.Visible = true;
                lblTotalFiles.Text = $"Total Receipts Found: {receiptList.Count}";
                rptReceipts.DataSource = receiptList.OrderByDescending(r => ((dynamic)r).SortDate).ToList();
                phEmpty.Visible = false;
            }
            else
            {
                rptReceipts.DataSource = null;
                phEmpty.Visible = (lblDebugStatus.ForeColor != System.Drawing.Color.Red);
                
                if (lblDebugStatus.ForeColor != System.Drawing.Color.Red)
                {
                    string filterMsg = "";
                    if (!string.IsNullOrEmpty(selectedYear)) filterMsg += $" for Year: {selectedYear}";
                    if (!string.IsNullOrEmpty(selectedMonth)) filterMsg += $" for Month: {GetMonthName(selectedMonth)}";

                    lblDebugStatus.Text = string.IsNullOrEmpty(cpid) 
                        ? $"No receipts found in the specified location{filterMsg}." 
                        : $"No receipts found for CPID: {cpid}{filterMsg}.";
                    lblDebugStatus.ForeColor = System.Drawing.Color.Gray;
                }
            }
            
            rptReceipts.DataBind();
        }

        private string GetMonthName(string monthVal)
        {
            switch(monthVal)
            {
                case "01": return "January";
                case "02": return "February";
                case "03": return "March";
                case "04": return "April";
                case "05": return "May";
                case "06": return "June";
                case "07": return "July";
                case "08": return "August";
                case "09": return "September";
                case "10": return "October";
                case "11": return "November";
                case "12": return "December";
                default: return "";
            }
        }

        private string GetMonthShort(string monthVal)
        {
            switch (monthVal)
            {
                case "01": return "Jan";
                case "02": return "Feb";
                case "03": return "Mar";
                case "04": return "Apr";
                case "05": return "May";
                case "06": return "Jun";
                case "07": return "Jul";
                case "08": return "Aug";
                case "09": return "Sep";
                case "10": return "Oct";
                case "11": return "Nov";
                case "12": return "Dec";
                default: return "";
            }
        }
    }
}