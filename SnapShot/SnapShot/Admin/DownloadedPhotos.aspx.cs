using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace SnapShot.Admin
{
    public partial class DownloadedPhotos : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["SnapShotCS"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDownloads();
            }
        }

        private void LoadDownloads()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"
                    SELECT d.DownloadID, d.PhotoPath, u.Username, d.DownloadedOn
                    FROM PhotoDownloads d
                    INNER JOIN Users u ON d.DownloadedBy = u.UserID
                    ORDER BY d.DownloadedOn DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                GridViewDownloads.DataSource = dt;
                GridViewDownloads.DataBind();
            }
        }
    }
}
