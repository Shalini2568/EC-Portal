using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ecportal
{
    public partial class CreateUserProfile : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Initialize form if needed
            }
        }

        public void btnSubmit_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                // Placeholder for profile creation logic
                string username = txtUsername.Text;
                string password = txtPassword.Text;

                // In a real application, you would save this to a database

                // For now, we'll just show a success message or redirect
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Profile created successfully for " + username + "!'); window.location='landing.aspx';", true);
            }
        }
    }
}