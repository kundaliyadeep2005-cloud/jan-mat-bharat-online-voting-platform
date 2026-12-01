using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace janmatbharat
{
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                // Verify voter credentials against Users and Roles tables
                string sql = @"SELECT u.UserId, u.FullName, u.Status, r.RoleName
                               FROM Users u
                               INNER JOIN Roles r ON u.RoleId = r.RoleId
                               WHERE u.Email = @Email AND u.Password = @Password AND r.RoleName = 'Voter'";

                DataTable dt = Db.GetTable(
                    sql,
                    new SqlParameter("@Email", txtEmail.Text.Trim()),
                    new SqlParameter("@Password", txtPassword.Text)
                );

                if (dt.Rows.Count > 0)
                {
                    // Reject blocked users
                    if (dt.Rows[0]["Status"].ToString() == "Blocked")
                    {
                        lblError.Text = "Your account is blocked. Contact support.";
                        return;
                    }

                    // Store user details in Session and redirect to Home
                    Session["UserId"] = dt.Rows[0]["UserId"];
                    Session["FullName"] = dt.Rows[0]["FullName"].ToString();
                    Session["Role"] = "Voter";
                    Response.Redirect("Default.aspx");
                }
                else
                {
                    lblError.Text = "Invalid email or password";
                }
            }
        }
    }
}
