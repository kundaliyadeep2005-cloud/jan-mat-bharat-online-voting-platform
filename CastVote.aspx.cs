using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using janmatbharat.Models;

namespace janmatbharat
{
    // Inheritance: inherits VoterBasePage for automatic voter session check
    public partial class CastVote : VoterBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int userId = Convert.ToInt32(Session["UserId"]);
                try
                {
                    // Check if user has already cast a vote
                    int voteCount = Convert.ToInt32(Db.ExecuteScalar(
                        "SELECT COUNT(*) FROM Votes WHERE UserId = @UserId",
                        new SqlParameter("@UserId", userId)
                    ));

                    if (voteCount > 0)
                    {
                        lblError.Text = "You have already voted.";
                        btnSubmitVote.Enabled = false;
                    }
                }
                catch (Exception)
                {
                    lblError.Text = "Unable to check voting status. Please try again later.";
                }
            }
        }

        protected void cvParty_ServerValidate(object source, ServerValidateEventArgs args)
        {
            args.IsValid = (rbBjp.Checked || rbInc.Checked || rbAap.Checked || rbCpi.Checked || rbTmc.Checked || rbBsp.Checked || rbNota.Checked);
        }

        protected void btnSubmitVote_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                string shortName = GetSelectedPartyShortName();
                if (string.IsNullOrEmpty(shortName))
                {
                    lblError.Text = "Please select a party or NOTA.";
                    return;
                }

                // ViewState: store selected party short name
                ViewState["Party"] = shortName;

                int userId = Convert.ToInt32(Session["UserId"]);
                bool voteSaved = false;

                try
                {
                    // 0. Reject blocked users
                    object statusObj = Db.ExecuteScalar(
                        "SELECT Status FROM Users WHERE UserId = @id",
                        new SqlParameter("@id", userId)
                    );

                    if (statusObj != null && statusObj.ToString() == "Blocked")
                    {
                        lblError.Text = "Your account is blocked. Contact support.";
                        return;
                    }

                    // 1. Verify the entered login password
                    int passwordMatch = Convert.ToInt32(Db.ExecuteScalar(
                        "SELECT COUNT(*) FROM Users WHERE UserId = @id AND Password = @pw",
                        new SqlParameter("@id", userId),
                        new SqlParameter("@pw", txtVotePassword.Text)
                    ));

                    if (passwordMatch == 0)
                    {
                        lblError.Text = "Incorrect password";
                        return;
                    }

                    // 2. Ensure the user has not already voted
                    int alreadyVoted = Convert.ToInt32(Db.ExecuteScalar(
                        "SELECT COUNT(*) FROM Votes WHERE UserId = @id",
                        new SqlParameter("@id", userId)
                    ));

                    if (alreadyVoted > 0)
                    {
                        lblError.Text = "You have already voted";
                        btnSubmitVote.Enabled = false;
                        return;
                    }

                    // 3. Load parties into List<Party> and find selected party with Lambda
                    DataTable dtParties = Db.GetTable("SELECT PartyId, PartyName, ShortName FROM Parties");
                    List<Party> parties = new List<Party>();
                    foreach (DataRow row in dtParties.Rows)
                    {
                        parties.Add(new Party(
                            Convert.ToInt32(row["PartyId"]),
                            row["PartyName"].ToString(),
                            row["ShortName"].ToString()
                        ));
                    }

                    // Lambda expression: find matching Party object
                    Party selectedParty = parties.Find(p => p.ShortName == shortName);
                    if (selectedParty == null)
                    {
                        lblError.Text = "Selected party was not found.";
                        return;
                    }

                    Db.ExecuteNonQuery(
                        "INSERT INTO Votes (UserId, PartyId) VALUES (@u, @p)",
                        new SqlParameter("@u", userId),
                        new SqlParameter("@p", selectedParty.PartyId)
                    );

                    // Lambda Func<string, string>: format confirmation message from ViewState
                    Func<string, string> formatConfirm = p => "Vote recorded for " + p;
                    lblError.Text = formatConfirm(ViewState["Party"].ToString());

                    // Event: notify subscribers (logs vote to App_Data/VoteLog.txt)
                    Db.RaiseVoteCast(userId, selectedParty.ShortName);

                    voteSaved = true;
                }
                catch (Exception)
                {
                    lblError.Text = "An error occurred while submitting your vote. Please try again.";
                }

                if (voteSaved)
                {
                    Response.Redirect("Default.aspx");
                }
            }
        }

        // Maps the checked radio button to its Party ShortName
        private string GetSelectedPartyShortName()
        {
            if (rbBjp.Checked) return "BJP";
            if (rbInc.Checked) return "INC";
            if (rbAap.Checked) return "AAP";
            if (rbCpi.Checked) return "CPI";
            if (rbTmc.Checked) return "TMC";
            if (rbBsp.Checked) return "BSP";
            if (rbNota.Checked) return "NOTA";
            return string.Empty;
        }
    }
}
