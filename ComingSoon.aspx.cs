using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ecportal
{
    public partial class ComingSoon : System.Web.UI.Page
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
            // Set the page title for the browser tab
            Page.Title = "Under Development";
        }
    }
}