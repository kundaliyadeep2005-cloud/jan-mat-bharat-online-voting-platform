using System;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace janmatbharat
{
    public partial class Register : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void cvDob_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (DateTime.TryParse(args.Value, out DateTime dob))
            {
                DateTime today = DateTime.Today;
                int age = today.Year - dob.Year;
                if (dob.Date > today.AddYears(-age)) age--;
                args.IsValid = (age >= 18);
            }
            else
            {
                args.IsValid = false;
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                string email = txtEmail.Text.Trim();
                string voterId = txtVoterId.Text.Trim().ToUpper();

                // Check if Email or Voter ID already exists
                string checkSql = "SELECT COUNT(*) FROM Users WHERE Email = @Email OR VoterIdNumber = @VoterIdNumber";
                int existingCount = Convert.ToInt32(Db.ExecuteScalar(
                    checkSql,
                    new SqlParameter("@Email", email),
                    new SqlParameter("@VoterIdNumber", voterId)
                ));

                if (existingCount > 0)
                {
                    lblError.Text = "An account with this Email or Voter ID already exists.";
                    return;
                }

                // Insert new voter into Users table
                string insertSql = @"INSERT INTO Users (FullName, Email, VoterIdNumber, DateOfBirth, State, Password, RoleId)
                                     VALUES (@FullName, @Email, @VoterIdNumber, @DateOfBirth, @State, @Password,
                                     (SELECT RoleId FROM Roles WHERE RoleName = 'Voter'))";

                Db.ExecuteNonQuery(
                    insertSql,
                    new SqlParameter("@FullName", txtFullName.Text.Trim()),
                    new SqlParameter("@Email", email),
                    new SqlParameter("@VoterIdNumber", voterId),
                    new SqlParameter("@DateOfBirth", DateTime.Parse(txtDob.Text.Trim())),
                    new SqlParameter("@State", ddlState.SelectedItem.Text),
                    new SqlParameter("@Password", txtPassword.Text)
                );

                // Registration successful; redirect to Login page
                Response.Redirect("Login.aspx");
            }
        }
    }
}
