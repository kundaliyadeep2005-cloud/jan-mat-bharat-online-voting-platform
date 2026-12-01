using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace janmatbharat.Admin
{
    public partial class AdminLogin : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnAdminLogin_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                // Verify admin credentials against Users and Roles tables
                string sql = @"SELECT u.UserId, u.FullName, r.RoleName
                               FROM Users u
                               INNER JOIN Roles r ON u.RoleId = r.RoleId
                               WHERE u.Email = @Email AND u.Password = @Password AND r.RoleName = 'Admin'";

                DataTable dt = Db.GetTable(
                    sql,
                    new SqlParameter("@Email", txtAdminEmail.Text.Trim()),
                    new SqlParameter("@Password", txtAdminPassword.Text)
                );

                if (dt.Rows.Count > 0)
                {
                    // Store admin details in Session and redirect to Dashboard
                    Session["UserId"] = dt.Rows[0]["UserId"];
                    Session["FullName"] = dt.Rows[0]["FullName"].ToString();
                    Session["Role"] = "Admin";
                    Response.Redirect("Dashboard.aspx");
                }
                else
                {
                    lblError.Text = "Invalid email or password";
                }
            }
        }
    }
}
