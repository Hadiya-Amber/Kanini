using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace SnapShot.User
{
    public partial class Favorites : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["SnapShotCS"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null || Session["Role"]?.ToString() != "User")
                Response.Redirect("~/Account/Login.aspx");

            if (!IsPostBack)
                LoadFavorites();
        }

        private void LoadFavorites()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"
                    SELECT P.PhotoID, P.PhotoTitle, P.PhotoPath, C.CategoryName
                    FROM Favorites F
                    INNER JOIN Photos P ON F.PhotoID = P.PhotoID
                    INNER JOIN Categories C ON P.CategoryID = C.CategoryID
                    WHERE F.UserID = @uid
                    ORDER BY F.FavoriteID DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@uid", Session["UserID"]);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    rptFavorites.DataSource = dt;
                    rptFavorites.DataBind();
                }
                else
                {
                    lblMessage.Text = "❌ You have no favorite photos yet.";
                }
            }
        }

        protected void RemoveFavorite_Command(object sender, System.Web.UI.WebControls.CommandEventArgs e)
        {
            int photoId = Convert.ToInt32(e.CommandArgument);

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("sp_RemoveFavorite", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PhotoID", photoId);
                cmd.Parameters.AddWithValue("@UserID", Session["UserID"]);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            LoadFavorites();
        }
    }
}
