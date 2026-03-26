using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ecportal
{
    public partial class emaster : System.Web.UI.MasterPage
    {
        public bool HideNavbar = false;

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

        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            if (HideNavbar)
            {
                phNavbar.Visible = false;
                phFooter.Visible = false;
                masterBody.Attributes["class"] = "navbar-hidden";
            }
        }
    }
}