using System;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace janmatbharat.Admin
{
    public partial class VoterRegistry : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Protect admin page
            if (Session["Role"] == null || Session["Role"].ToString() != "Admin")
            {
                Response.Redirect("~/Admin/AdminLogin.aspx");
                return;
            }

            if (!IsPostBack)
            {
                BindVoters();
            }
        }

        protected void rptVoters_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int userId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "ToggleStatus")
            {
                // Toggle voter status between Active and Blocked
                string sql = @"UPDATE Users
                               SET Status = CASE WHEN Status = 'Active' THEN 'Blocked' ELSE 'Active' END
                               WHERE UserId = @id";
                Db.ExecuteNonQuery(sql, new SqlParameter("@id", userId));
            }
            else if (e.CommandName == "DeleteUser")
            {
                // Delete voter's vote first (FK constraint), then delete the user
                Db.ExecuteNonQuery("DELETE FROM Votes WHERE UserId = @id", new SqlParameter("@id", userId));
                Db.ExecuteNonQuery("DELETE FROM Users WHERE UserId = @id", new SqlParameter("@id", userId));
            }

            BindVoters();
        }

        private void BindVoters()
        {
            string sql = @"SELECT u.UserId, u.FullName, u.Email, u.VoterIdNumber, u.Status,
                                  ISNULL(p.ShortName, 'Not Voted') AS VotedFor
                           FROM Users u
                           INNER JOIN Roles r ON u.RoleId = r.RoleId
                           LEFT JOIN Votes v ON u.UserId = v.UserId
                           LEFT JOIN Parties p ON v.PartyId = p.PartyId
                           WHERE r.RoleName = 'Voter'
                           ORDER BY u.CreatedAt DESC";

            rptVoters.DataSource = Db.GetTable(sql);
            rptVoters.DataBind();
        }
    }
}
