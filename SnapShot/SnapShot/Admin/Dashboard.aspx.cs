using System;
using System.Configuration;
using System.Data.SqlClient;

namespace SnapShot.Admin
{
    public partial class Dashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Admin")
            {
                Response.Redirect("~/Account/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                lblAdminName.Text = Session["Username"].ToString();
                LoadDashboardCounts();
            }
        }

        private void LoadDashboardCounts()
        {
            string connStr = ConfigurationManager.ConnectionStrings["SnapShotCS"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM USERS", conn))
                {
                    lblUsers.Text = cmd.ExecuteScalar().ToString();
                }

                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM PHOTOS", conn))
                {
                    lblPhotos.Text = cmd.ExecuteScalar().ToString();
                }

                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM LIKES", conn))
                {
                    lblLikes.Text = cmd.ExecuteScalar().ToString();
                }

                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM FAVORITES", conn))
                {
                    lblFavorites.Text = cmd.ExecuteScalar().ToString();
                }
            }
        }
    }
}
