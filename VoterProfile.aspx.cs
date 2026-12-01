using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace janmatbharat
{
    public partial class VoterProfile : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Protect page: require logged-in user
            if (Session["UserId"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                int userId = Convert.ToInt32(Session["UserId"]);
                DataTable dt = Db.GetTable(
                    "SELECT FullName, Email, VoterIdNumber, State, DateOfBirth FROM Users WHERE UserId = @id",
                    new SqlParameter("@id", userId)
                );

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    lblName.Text = row["FullName"].ToString();
                    lblEmail.Text = row["Email"].ToString();
                    lblVoterId.Text = row["VoterIdNumber"].ToString();
                    lblState.Text = row["State"].ToString();
                    lblDob.Text = row["DateOfBirth"] != DBNull.Value
                        ? Convert.ToDateTime(row["DateOfBirth"]).ToString("dd/MM/yyyy")
                        : "";
                }
            }
        }
    }
}
