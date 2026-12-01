using System;
using System.Web.UI;

namespace janmatbharat
{
    public partial class AdminMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnSignOut_Click(object sender, EventArgs e)
        {
            // Clear session and redirect to admin login
            Session.Abandon();
            Response.Redirect("~/Admin/AdminLogin.aspx");
        }
    }
}
