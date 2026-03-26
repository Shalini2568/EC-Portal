using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ecportal
{
    public partial class ndc : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Fields are left empty by default to allow users to select their own range
            }
        }
       











        protected void btnFilter_Click(object sender, EventArgs e)
        {
            BindInvoiceList();
        }

        private void BindInvoiceList()
        {
            // Read network base path from Web.config
            string baseNetworkPath = System.Configuration.ConfigurationManager.AppSettings["NDCBasePath"]
                                   ?? @"\\10.4.1.18\Invoices \NDC Invoices\";

            List<object> fileList = new List<object>();
            lblDebugStatus.Visible = false;
            lblDebugStatus.Text = "<b>Debug Log:</b><br/>";
            lblDebugStatus.Text += "Base Path: " + baseNetworkPath + "<br/>";
            lblDebugStatus.ForeColor = System.Drawing.Color.Red;

            string cpid = Request.QueryString["cpid"];
            string plot = Request.QueryString["plot"];
            
            if (!string.IsNullOrEmpty(plot) || !string.IsNullOrEmpty(cpid))
            {
                lblCPIDInfo.Text = "Displaying NDC invoices for the selected date.";
                lblCPIDInfo.Visible = true;
               

            }
            else
            {
                lblCPIDInfo.Visible = false;
            }

            if (!string.IsNullOrEmpty(txtDateFrom.Text) && !string.IsNullOrEmpty(txtDateTo.Text))
            {
                // Use TryParseExact to ensure we get the correct year and month from 'yyyy-MM-01'
                DateTime fromDate, toDate;
                bool isFromValid = DateTime.TryParseExact(txtDateFrom.Text + "-01", "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out fromDate);
                bool isToValid = DateTime.TryParseExact(txtDateTo.Text + "-01", "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out toDate);

                if (isFromValid && isToValid)
                {


                    // If user selected 'To' date before 'From' date, swap them
                    if (toDate < fromDate)
                    {
                        DateTime temp = fromDate;
                        fromDate = toDate;
                        toDate = temp;
                    }

                    lblDebugStatus.Text += "Searching Range: " + fromDate.ToString("MMMM yyyy") + " to " + toDate.ToString("MMMM yyyy") + "<br/>";

                    // Loop through each month from start to end (inclusive)
                    for (DateTime date = fromDate; date <= toDate; date = date.AddMonths(1))
                    {
                        // Try multiple folder formats just in case
                        string[] possibleFolderFormats = { "MMM-yyyy", "MMMM-yyyy", "MMM yyyy", "MMMM yyyy" };
                        bool folderFoundForMonth = false;

                        foreach (string format in possibleFolderFormats)
                        {
                            string folderName = date.ToString(format, System.Globalization.CultureInfo.InvariantCulture).ToLower();
                            string networkPath = System.IO.Path.Combine(baseNetworkPath, folderName);

                            if (System.IO.Directory.Exists(networkPath))
                            {
                                folderFoundForMonth = true;
                                lblDebugStatus.Text += "Checking folder: " + folderName + " ... <b>FOUND</b><br/>";
                                
                                var directoryInfo = new System.IO.DirectoryInfo(networkPath);
                                string cpidValue = Request.QueryString["cpid"];
                                string plotValue = Request.QueryString["plot"];

                                // Filter for PDF only, exclude hidden items
                                var query = directoryInfo.GetFiles("*.pdf")
                                    .Where(f => (f.Attributes & System.IO.FileAttributes.Hidden) == 0
                                             && (f.Attributes & System.IO.FileAttributes.System) == 0);

                                // Apply CPID and Plot filter if provided in URL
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
                                    ViewUrl = ResolveUrl("~/FileHandler.ashx?file=" + HttpUtility.UrlEncode(f.Name) + "&folder=" + HttpUtility.UrlEncode(folderName) + "&type=ndc"),
                                    DownloadUrl = ResolveUrl("~/FileHandler.ashx?file=" + HttpUtility.UrlEncode(f.Name) + "&folder=" + HttpUtility.UrlEncode(folderName) + "&type=ndc&download=1"),
                                    DisplayMonth = date.ToString("MMMM yyyy"),
                                    SortDate = f.LastWriteTime
                                });
                                fileList.AddRange(files.Cast<object>());
                                break; // Found a folder for this month, move to next date
                            }
                        }

                        if (!folderFoundForMonth)
                        {
                            lblDebugStatus.Text += "Checking month: " + date.ToString("MMMM yyyy") + " ... NOT FOUND<br/>";
                        }
                    }
                }
                else
                {
                    lblDebugStatus.Text += "Invalid date range. Source values: From=" + txtDateFrom.Text + ", To=" + txtDateTo.Text + "<br/>";
                }
            }
            else
            {
                lblDebugStatus.Text += "Please select both Start and End months.";
            }

            // Display "Total Files = X" prominently
            lblTotalFiles.Text = "Total PDF Files Found = " + fileList.Count;
            lblTotalFiles.Visible = true;

            if (fileList.Count > 0)
            {
                lblDebugStatus.Visible = false;
            }
            else
            {
                lblDebugStatus.Visible = false;
            }

            // Bind the gathered files, ordered by date
            rptInvoices.DataSource = fileList.OrderByDescending(f => ((dynamic)f).SortDate).ToList();
            rptInvoices.DataBind();

            // Show "no results" message only when there are truly zero PDFs found
            if (fileList.Count == 0)
            {
                phEmpty.Visible = true;
                litEmptyMsg.Text = "<p style='font-size: 1.1em; margin: 0; font-weight: 600;'>No invoices found.</p>" +
                                   "<p style='font-size: 0.9em; margin: 6px 0 0; color: #888;'>No PDFs were found for the selected date range. Please try a different period or check back once invoices are generated.</p>";
            }
            else
            {
                phEmpty.Visible = false;
            }
        }
    }
}