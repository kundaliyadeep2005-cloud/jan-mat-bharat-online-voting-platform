using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace janmatbharat.Admin
{
    public partial class Settings : Page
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
                LoadSettings();
            }
        }

        private void LoadSettings()
        {
            DataTable dt = Db.GetTable("SELECT SettingKey, SettingValue FROM SiteSettings");
            foreach (DataRow row in dt.Rows)
            {
                string key = row["SettingKey"].ToString();
                string val = row["SettingValue"].ToString();

                switch (key)
                {
                    case "site_name": txtSiteName.Text = val; break;
                    case "site_tagline": txtSiteTagline.Text = val; break;
                    case "footer_credit": txtFooterCredit.Text = val; break;
                    case "contact_email": txtContactEmail.Text = val; break;
                    case "contact_phone": txtContactPhone.Text = val; break;
                    case "facebook_url": txtFacebook.Text = val; break;
                    case "twitter_url": txtTwitter.Text = val; break;
                    case "instagram_url": txtInstagram.Text = val; break;
                    case "about_us": txtAboutUs.Text = val; break;
                }
            }
        }

        protected void btnDeploySettings_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                UpdateSetting("site_name", txtSiteName.Text.Trim());
                UpdateSetting("site_tagline", txtSiteTagline.Text.Trim());
                UpdateSetting("footer_credit", txtFooterCredit.Text.Trim());
                UpdateSetting("contact_email", txtContactEmail.Text.Trim());
                UpdateSetting("contact_phone", txtContactPhone.Text.Trim());
                UpdateSetting("facebook_url", txtFacebook.Text.Trim());
                UpdateSetting("twitter_url", txtTwitter.Text.Trim());
                UpdateSetting("instagram_url", txtInstagram.Text.Trim());
                UpdateSetting("about_us", txtAboutUs.Text.Trim());

                lblMessage.Text = "Settings updated successfully.";
            }
        }

        private void UpdateSetting(string key, string value)
        {
            Db.ExecuteNonQuery(
                "UPDATE SiteSettings SET SettingValue = @v WHERE SettingKey = @k",
                new SqlParameter("@v", value),
                new SqlParameter("@k", key)
            );
        }
    }
}
