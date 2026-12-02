using System;
using System.Data;
using System.Data.SqlClient;
using janmatbharat.Models;

namespace janmatbharat
{
    // Inheritance: inherits VoterBasePage for automatic voter session check
    public partial class VoterProfile : VoterBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int userId = Convert.ToInt32(Session["UserId"]);
                DataTable dt = Db.GetTable(
                    "SELECT UserId, FullName, Email, VoterIdNumber, State, DateOfBirth, Status FROM Users WHERE UserId = @id",
                    new SqlParameter("@id", userId)
                );

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    DateTime? dob = row["DateOfBirth"] != DBNull.Value
                        ? Convert.ToDateTime(row["DateOfBirth"])
                        : (DateTime?)null;

                    // OOP Encapsulation: load database row into Voter model object
                    Voter voter = new Voter(
                        Convert.ToInt32(row["UserId"]),
                        row["FullName"].ToString(),
                        row["Email"].ToString(),
                        row["VoterIdNumber"].ToString(),
                        row["State"].ToString(),
                        dob,
                        row["Status"].ToString()
                    );

                    lblName.Text = voter.FullName;
                    lblEmail.Text = voter.Email;
                    lblVoterId.Text = voter.VoterIdNumber;
                    lblState.Text = voter.State;
                    lblDob.Text = voter.DateOfBirth.HasValue
                        ? voter.DateOfBirth.Value.ToString("dd/MM/yyyy")
                        : "";
                }
            }
        }
    }
}
