using System;
using System.Web.UI;

namespace janmatbharat.Admin
{
    public partial class Dashboard : Page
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
                LoadDashboardData();
            }
        }

        private void LoadDashboardData()
        {
            // Load stat card counts
            lblTotalVoters.Text = Db.ExecuteScalar(
                "SELECT COUNT(*) FROM Users u INNER JOIN Roles r ON u.RoleId = r.RoleId WHERE r.RoleName = 'Voter'"
            ).ToString();

            lblTotalVotes.Text = Db.ExecuteScalar("SELECT COUNT(*) FROM Votes").ToString();
            lblTotalParties.Text = Db.ExecuteScalar("SELECT COUNT(*) FROM Parties").ToString();

            // Load TOP 5 recent voter registrations
            rptRecentRegistrations.DataSource = Db.GetTable(
                @"SELECT TOP 5 u.FullName, u.Email, u.VoterIdNumber, u.CreatedAt
                  FROM Users u
                  INNER JOIN Roles r ON u.RoleId = r.RoleId
                  WHERE r.RoleName = 'Voter'
                  ORDER BY u.CreatedAt DESC"
            );
            rptRecentRegistrations.DataBind();

            // Load TOP 5 recent votes without voter identity
            rptRecentVotes.DataSource = Db.GetTable(
                @"SELECT TOP 5 p.PartyName, v.VotedAt
                  FROM Votes v
                  INNER JOIN Parties p ON v.PartyId = p.PartyId
                  ORDER BY v.VotedAt DESC"
            );
            rptRecentVotes.DataBind();
        }
    }
}
