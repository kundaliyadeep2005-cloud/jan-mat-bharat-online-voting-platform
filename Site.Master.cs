using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace janmatbharat
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Display logged-in user's name in navbar
            if (Session["FullName"] != null)
            {
                lblNavUser.Text = Session["FullName"].ToString();
            }
        }

        protected void btnSignOut_Click(object sender, EventArgs e)
        {
            // Clear Session only (LastEmail cookie is preserved)
            Session.Abandon();
            Response.Redirect("~/Login.aspx");
        }
    }
}