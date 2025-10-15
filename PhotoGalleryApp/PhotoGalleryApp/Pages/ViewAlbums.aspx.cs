using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace PhotoGalleryApp.Pages
{
    public partial class ViewAlbums : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadPhotos();
            }
        }

        private void LoadPhotos()
        {
            int userId = Convert.ToInt32(Session["UserID"]);
            string connStr = ConfigurationManager.ConnectionStrings["PhotoGalleryConnectionString"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(@"
                    SELECT p.PhotoID, p.PhotoTitle, p.PhotoPath, c.CategoryName
                    FROM Photos p
                    INNER JOIN Albums a ON p.AlbumID = a.AlbumID
                    INNER JOIN Categories c ON a.CategoryID = c.CategoryID
                    WHERE a.UserID = @UserID
                ", conn);

                cmd.Parameters.AddWithValue("@UserID", userId);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                rptPhotos.DataSource = dt;
                rptPhotos.DataBind();
            }
        }

        protected void rptPhotos_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "AddFavorite")
            {
                int userId = Convert.ToInt32(Session["UserID"]);
                int photoId = Convert.ToInt32(e.CommandArgument);

                string connStr = ConfigurationManager.ConnectionStrings["PhotoGalleryConnectionString"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    SqlCommand cmd = new SqlCommand("sp_AddFavorite", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    cmd.Parameters.AddWithValue("@PhotoID", photoId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                LoadPhotos(); // optional refresh
            }
        }
    }
}
