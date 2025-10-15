using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace SnapShot.Admin
{
    public partial class ViewDownloads : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadDownloadData();
        }

        private void LoadDownloadData()
        {
            string connStr = ConfigurationManager.ConnectionStrings["SnapShotCS"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"
                    SELECT pd.DownloadID, pd.PhotoPath, u.Username, pd.DownloadedOn
                    FROM PhotoDownloads pd
                    INNER JOIN Users u ON pd.DownloadedBy = u.UserID
                    ORDER BY pd.DownloadedOn DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                    GridViewDownloads.DataSource = dt;
                else
                    dt.Rows.Add(dt.NewRow()); // Show empty grid with headers

                GridViewDownloads.DataBind();
            }
        }
    }
}
