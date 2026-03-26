using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using System.IO;

namespace ecportal
{
    public partial class PMSMaster : System.Web.UI.MasterPage
    {
       

            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["PMSConnection"].ConnectionString;
            protected void Page_Load(object sender, EventArgs e)
            {
                if (Session["UserName"] == null)
                {
                    Response.Redirect("LoginPage.aspx");
                }

                // Check if Profile session exists before using it
                if (Session["Profile"] != null)
                {
                    string profile = Session["Profile"].ToString();

                    // Get the current page name
                    string requestedPage = Path.GetFileName(Request.Path);

                    // Check if user has permission to access this page
                    // Skip check for HomePage to prevent infinite redirect loop
                    if (!requestedPage.Equals("HP_frmHomePage.aspx", StringComparison.OrdinalIgnoreCase) &&
                        !requestedPage.Equals("ChangePassword.aspx", StringComparison.OrdinalIgnoreCase) &&
                        !HasPageAccess(profile, requestedPage))
                    {
                        // Redirect to home page if user doesn't have access
                        Response.Redirect("HP_frmHomePage.aspx");
                        return;
                    }

                    string query = $"select * from AZ_tblFormMaster Where [{profile}]= 1";
                    SqlConnection conn = new SqlConnection(connectionString);
                    SqlCommand cmd = new SqlCommand(query, conn);
                    conn.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (profile == "Admin")
                    {
                        AdminZone.Visible = true;
                    }
                    else
                    {
                        AdminZone.Visible = false;
                    }

                    while (dr.Read())
                    {
                        string formname = dr["FormName"].ToString();
                        System.Web.UI.HtmlControls.HtmlGenericControl control = FindControl(formname) as System.Web.UI.HtmlControls.HtmlGenericControl;

                        if (control != null)
                        {
                            control.Visible = true;
                        }
                    }
                    dr.Close();
                    conn.Close();

                    // Dynamic Master Dropdown Filtering
                    string[] allMasterItems = { "CP_frmCityMaster", "BankMaster", "PR_frmPlotMaster", "PR_frmPlotTypeMaster", "PR_frmCompanyMaster", "CP_frmCustomerMaster", "CP_frmCustomerClassMaster", "PR_frmZoneMaster", "PR_frmPR_GutMaster", "PR_frmLitigationTypeMaster", "CP_frmCustomerTypeMaster" };

                    // Define item groups to ensure consistency across related pages
                    string[] plotGroupItems = { "PR_frmPlotMaster", "PR_frmCompanyMaster", "PR_frmGutMaster", "PR_frmPlotTypeMaster", "PR_frmLitigationTypeMaster", "PR_frmZoneMaster" };
                    string[] customerGroupItems = { "CP_frmCustomerMaster", "CP_frmCustomerTypeMaster", "CP_frmCustomerClassMaster", "CP_frmCityMaster" };

                    // Define rules: PageName -> Allowed Items
                    // For each page, specify which items from the 'allMasterItems' list should remain visible.
                    var masterDropdownRules = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
                {
                    // Plot Registration Group
                    { "PR_frmPlotRegistration.aspx", plotGroupItems },
                    { "PRS_frmPlotReleasedForSales.aspx", plotGroupItems },
                    { "PR_PlotMaster.aspx", plotGroupItems },
                    { "PR_CompanyMaster.aspx", plotGroupItems },
                    { "PR_GutMaster.aspx", plotGroupItems },
                    { "PR_PlotTypeMaster.aspx", plotGroupItems },
                    { "PR_LitigationTypeMaster.aspx", plotGroupItems },
                    { "PR_ZoneMaster.aspx", plotGroupItems },

                    // Customer Profile Group
                    { "CP_frmCreateCustomerProfile.aspx", customerGroupItems },
                    { "CP_CustomerMaster.aspx", customerGroupItems },
                    { "CP_CustomerClassMaster.aspx", customerGroupItems },
                    { "CP_CityMaster.aspx", customerGroupItems },
                    { "CP_CustomerTypeMaster.aspx", customerGroupItems },

                };

                    // Check if the current page has a rule defined
                    if (masterDropdownRules.ContainsKey(requestedPage))
                    {
                        // Get the allowed items for the current page
                        string[] allowedItems = masterDropdownRules[requestedPage];

                        foreach (string itemId in allMasterItems)
                        {
                            // If the item is NOT in the allowed list, hide it
                            if (!allowedItems.Contains(itemId))
                            {
                                System.Web.UI.HtmlControls.HtmlGenericControl item = FindControl(itemId) as System.Web.UI.HtmlControls.HtmlGenericControl;
                                if (item != null)
                                {
                                    item.Visible = false;
                                }
                            }
                        }
                    }

                    // Dynamic Reports Dropdown Filtering
                    string[] allReportItems = { "PR_frmPlotList", "CP_frmCustomerList" };

                    // Define allowed reports per page group
                    var reportDropdownRules = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
                {
                    // Plot Registration Group
                    { "PR_frmPlotRegistration.aspx", new[] { "PR_frmPlotList" } },
                    { "PRS_frmPlotReleasedForSales.aspx", new[] { "PR_frmPlotList" } },
                    { "PR_PlotMaster.aspx", new[] { "PR_frmPlotList" } },
                    { "PR_CompanyMaster.aspx", new[] { "PR_frmPlotList" } },
                    { "PR_GutMaster.aspx", new[] { "PR_frmPlotList" } },
                    { "PR_PlotTypeMaster.aspx", new[] { "PR_frmPlotList" } },
                    { "PR_LitigationTypeMaster.aspx", new[] { "PR_frmPlotList" } },
                    { "PR_ZoneMaster.aspx", new[] { "PR_frmPlotList" } },
                    { "PlotList.aspx", new[] { "PR_frmPlotList" } }, // Self

                    // Customer Profile Group
                    { "CP_frmCreateCustomerProfile.aspx", new[] { "CP_frmCustomerList" } },
                    { "CP_CustomerMaster.aspx", new[] { "CP_frmCustomerList" } },
                    { "CP_CustomerClassMaster.aspx", new[] { "CP_frmCustomerList" } },
                    { "CP_CityMaster.aspx", new[] { "CP_frmCustomerList" } },
                    { "CP_CustomerTypeMaster.aspx", new[] { "CP_frmCustomerList" } },
                    { "CustomerList.aspx", new[] { "CP_frmCustomerList" } } // Self
                };

                    if (reportDropdownRules.ContainsKey(requestedPage))
                    {
                        string[] allowedReports = reportDropdownRules[requestedPage];
                        foreach (string itemId in allReportItems)
                        {
                            if (!allowedReports.Contains(itemId))
                            {
                                System.Web.UI.HtmlControls.HtmlGenericControl item = FindControl(itemId) as System.Web.UI.HtmlControls.HtmlGenericControl;
                                if (item != null)
                                {
                                    item.Visible = false;
                                }
                            }
                        }
                    }
                }

                // Get list of pages where navigation should be visible from database
                List<string> pagesWithNav = GetPagesWithNavigation();

                // Get the current page name
                string currentPage = Path.GetFileName(Request.Path);

                // Check if current page is in the list
                bool showNav = pagesWithNav.Contains(currentPage);

                // Set navigation visibility
                if (navLinks != null)
                {
                    navLinks.Visible = showNav;
                }

                // Hide dropdowns on HomePage
                if (currentPage.Equals("HP_frmHomePage.aspx", StringComparison.OrdinalIgnoreCase))
                {
                    if (MasterDropdownLi != null) MasterDropdownLi.Visible = false;
                    // ReportsDropdownLi might not be generated in the designer file yet if we just added it, 
                    // but assuming normal flow it should be available. 
                    // If compilation fails, we might need to use FindControl.
                    if (ReportsDropdownLi != null) ReportsDropdownLi.Visible = false;
                }
            }

            private bool HasPageAccess(string profile, string currentPage)
            {
                try
                {
                    string formName = currentPage.Replace(".aspx", "");
                    string query = $"SELECT COUNT(*) FROM AZ_tblFormMaster WHERE FormName = @FormName AND [{profile}] = 1";

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@FormName", formName);
                            conn.Open();
                            int count = (int)cmd.ExecuteScalar();
                            return count > 0;
                        }
                    }
                }
                catch
                {
                    // If there's an error, deny access for security
                    return false;
                }
            }

            private List<string> GetPagesWithNavigation()
            {
                List<string> pages = new List<string>();

                try
                {
                    // Get all pages except HomePage
                    string query = "SELECT DISTINCT FormName FROM AZ_tblFormMaster WHERE (Admin = 1 OR Test = 1 OR PlotRegistration = 1)";

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            conn.Open();
                            SqlDataReader reader = cmd.ExecuteReader();

                            while (reader.Read())
                            {
                                string formName = reader["FormName"].ToString();
                                pages.Add(formName + ".aspx");
                            }

                            reader.Close();
                        }
                    }
                }
                catch
                {
                    // If there's an error, return empty list
                    return new List<string>();
                }

                return pages;
            }


            protected void lbLogout_Click(object sender, EventArgs e)
            {
                // Clear all session data
                Session.Clear();
                Session.Abandon();

                // Redirect to login page
                Response.Redirect("LoginPage.aspx");
            }
        }
    }
