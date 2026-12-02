using System;
using System.Web.UI;

namespace janmatbharat
{
    // OOP Inheritance & Polymorphism: base class for protected pages
    public class BasePage : Page
    {
        // Virtual method overridden by derived pages
        public virtual void CheckAccess()
        {
        }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            CheckAccess();
        }
    }

    // Derived class for Voter-protected pages
    public class VoterBasePage : BasePage
    {
        // Polymorphism: override CheckAccess for voters
        public override void CheckAccess()
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
        }
    }

    // Derived class for Admin-protected pages
    public class AdminBasePage : BasePage
    {
        // Polymorphism: override CheckAccess for admins
        public override void CheckAccess()
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Admin")
            {
                Response.Redirect("~/Admin/AdminLogin.aspx");
            }
        }
    }
}
