using System;
using System.Data;
using System.Web.UI;

namespace janmatbharat.Admin
{
    public partial class BallotRecords : Page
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
                LoadBallotRecords();
            }
        }

        private void LoadBallotRecords()
        {
            // Total votes cast
            int totalVotes = Convert.ToInt32(Db.ExecuteScalar("SELECT COUNT(*) FROM Votes"));
            lblTotalVotes.Text = totalVotes.ToString();

            // Party results with LEFT JOIN so parties with 0 votes are included
            DataTable dtResults = Db.GetTable(
                @"SELECT p.PartyName, p.ShortName, COUNT(v.VoteId) AS VoteCount
                  FROM Parties p
                  LEFT JOIN Votes v ON p.PartyId = v.PartyId
                  GROUP BY p.PartyId, p.PartyName, p.ShortName
                  ORDER BY VoteCount DESC, p.PartyId ASC"
            );

            // Add Percent and BarColor columns for the progress bars
            dtResults.Columns.Add("Percent", typeof(double));
            dtResults.Columns.Add("BarColor", typeof(string));

            foreach (DataRow row in dtResults.Rows)
            {
                int count = Convert.ToInt32(row["VoteCount"]);
                double pct = totalVotes > 0 ? Math.Round(count * 100.0 / totalVotes, 1) : 0.0;
                row["Percent"] = pct;
                row["BarColor"] = GetPartyColor(row["ShortName"].ToString());
            }

            rptPartyResults.DataSource = dtResults;
            rptPartyResults.DataBind();

            // Individual ballot records without voter identity
            rptBallotStream.DataSource = Db.GetTable(
                @"SELECT v.VoteId, p.ShortName, v.VotedAt
                  FROM Votes v
                  INNER JOIN Parties p ON v.PartyId = p.PartyId
                  ORDER BY v.VotedAt DESC"
            );
            rptBallotStream.DataBind();
        }

        private string GetPartyColor(string shortName)
        {
            switch (shortName.ToUpper())
            {
                case "BJP": return "#FF9933";
                case "NOTA": return "#2563EB";
                case "INC": return "#138808";
                case "BSP": return "#DC2626";
                case "AAP": return "#9333EA";
                case "CPI": return "#E11D48";
                case "TMC": return "#0D9488";
                default: return "#2563EB";
            }
        }
    }
}
