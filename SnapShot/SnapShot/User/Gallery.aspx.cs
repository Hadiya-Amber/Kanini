using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SnapShot.User
{
    public partial class Gallery : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["SnapShotCS"].ConnectionString;


        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"]?.ToString() != "User")
                Response.Redirect("~/Account/Login.aspx");

            if (!IsPostBack)
            {
                LoadCategories();
                LoadGalleryPhotos();
            }
        }

        private void LoadCategories()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT CategoryID, CategoryName FROM Categories", conn);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlCategory.DataSource = dt;
                ddlCategory.DataTextField = "CategoryName";
                ddlCategory.DataValueField = "CategoryID";
                ddlCategory.DataBind();
                ddlCategory.Items.Insert(0, new ListItem("-- All Categories --", "0"));
            }
        }

        private void LoadGalleryPhotos(string keyword = "", int categoryId = 0)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"
                    SELECT P.PhotoID, P.PhotoTitle, P.PhotoPath, C.CategoryName,
                           CASE WHEN F.FavoriteID IS NOT NULL THEN 1 ELSE 0 END AS IsFavorite
                    FROM Photos P
                    INNER JOIN Categories C ON P.CategoryID = C.CategoryID
                    LEFT JOIN Favorites F ON P.PhotoID = F.PhotoID AND F.UserID = @uid
                    WHERE (P.PhotoTitle LIKE @keyword OR @keyword = '')
                      AND (P.CategoryID = @cat OR @cat = 0)
                    ORDER BY P.UploadDate DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@uid", Session["UserID"]);
                cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");
                cmd.Parameters.AddWithValue("@cat", categoryId);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                rptPhotos.DataSource = dt;
                rptPhotos.DataBind();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
            int catId = int.Parse(ddlCategory.SelectedValue);
            LoadGalleryPhotos(keyword, catId);
        }

        protected void ToggleFavorite_Command(object sender, CommandEventArgs e)
        {
            int photoId = Convert.ToInt32(e.CommandArgument);
            int userId = Convert.ToInt32(Session["UserID"]);

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Favorites WHERE PhotoID=@pid AND UserID=@uid", conn);
                checkCmd.Parameters.AddWithValue("@pid", photoId);
                checkCmd.Parameters.AddWithValue("@uid", userId);

                int exists = (int)checkCmd.ExecuteScalar();

                if (exists == 0)
                {
                    SqlCommand insertCmd = new SqlCommand("INSERT INTO Favorites (PhotoID, UserID) VALUES (@pid, @uid)", conn);
                    insertCmd.Parameters.AddWithValue("@pid", photoId);
                    insertCmd.Parameters.AddWithValue("@uid", userId);
                    insertCmd.ExecuteNonQuery();
                }
            }


            // Refresh with the current filters
            btnSearch_Click(null, null);
        }
        protected void btnAddFav_Command(object sender, CommandEventArgs e)
        {
            if (Session["UserID"] != null)
            {
                int userID = Convert.ToInt32(Session["UserID"]);
                int photoID = Convert.ToInt32(e.CommandArgument);

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    SqlCommand cmd = new SqlCommand("sp_AddFavorite", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserID", userID);
                    cmd.Parameters.AddWithValue("@PhotoID", photoID);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                // change button text using client-side script or refresh UI
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Added to Favorites!');", true);
            }
            else
            {
                // Not logged in or session expired
                Response.Redirect("~/Account/Login.aspx");
            }
        }
        protected string GetLikeCount(object photoIdObj)
        {
            int photoId = Convert.ToInt32(photoIdObj);
            int count = 0;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Likes WHERE PhotoID = @PhotoID", conn);
                cmd.Parameters.AddWithValue("@PhotoID", photoId);
                conn.Open();
                count = (int)cmd.ExecuteScalar();
            }

            return count + " ❤️";
        }

        protected void btnLike_Command(object sender, CommandEventArgs e)
        {
            if (Session["UserID"] != null)
            {
                int userID = Convert.ToInt32(Session["UserID"]);
                int photoID = Convert.ToInt32(e.CommandArgument);

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    SqlCommand cmd = new SqlCommand("sp_AddLike", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserID", userID);
                    cmd.Parameters.AddWithValue("@PhotoID", photoID);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                //Refresh to show updated like count
                Response.Redirect(Request.RawUrl);
            }
        }
        protected bool IsPhotoFavorited(int userId, int photoId)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Favorites WHERE UserID = @UserID AND PhotoID = @PhotoID", conn);
                cmd.Parameters.AddWithValue("@UserID", userId);
                cmd.Parameters.AddWithValue("@PhotoID", photoId);
                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        public string GetFavoriteButtonText(object photoIdObj)
        {
            if (Session["UserID"] == null) return "Add to Favorites";

            int photoId = Convert.ToInt32(photoIdObj);
            int userId = Convert.ToInt32(Session["UserID"]);

            return IsPhotoFavorited(userId, photoId) ? "✅ Added to Favorites" : "Add to Favorites";
        }

        public bool IsFavoriteButtonDisabled(object photoIdObj)
        {
            if (Session["UserID"] == null) return false;

            int photoId = Convert.ToInt32(photoIdObj);
            int userId = Convert.ToInt32(Session["UserID"]);

            return IsPhotoFavorited(userId, photoId);
        }


    }
}
