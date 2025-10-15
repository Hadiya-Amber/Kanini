using PhotoGalleryApp.Pages;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace PhotoGalleryApp
{
    public partial class Album : System.Web.UI.Page
    {
        string conStr = ConfigurationManager.ConnectionStrings["PhotoGalleryConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["UserID"] == null)
                {
                    Response.Redirect("Login.aspx");
                }

                LoadCategories();
                LoadSearchCategories();
                LoadAlbums();
            }
        }

        private void LoadCategories()
        {
            using (SqlConnection conn = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT CategoryID, CategoryName FROM Categories", conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                ddlCategory.DataSource = reader;
                ddlCategory.DataTextField = "CategoryName";
                ddlCategory.DataValueField = "CategoryID";
                ddlCategory.DataBind();
            }

            ddlCategory.Items.Insert(0, new ListItem("-- Select Category --", ""));
        }

        private void LoadSearchCategories()
        {
            using (SqlConnection conn = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT CategoryID, CategoryName FROM Categories", conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                ddlSearchCategory.DataSource = reader;
                ddlSearchCategory.DataTextField = "CategoryName";
                ddlSearchCategory.DataValueField = "CategoryID";
                ddlSearchCategory.DataBind();
            }

            ddlSearchCategory.Items.Insert(0, new ListItem("-- All Categories --", ""));
        }

        private void LoadAlbums()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlCommand cmd;
                if (!string.IsNullOrEmpty(ddlSearchCategory.SelectedValue))
                {
                    cmd = new SqlCommand(@"SELECT A.AlbumID, A.AlbumName, C.CategoryName 
                                           FROM Albums A 
                                           INNER JOIN Categories C ON A.CategoryID = C.CategoryID 
                                           WHERE A.UserID = @UserID AND A.CategoryID = @CategoryID 
                                           ORDER BY A.AlbumID DESC", con);
                    cmd.Parameters.AddWithValue("@CategoryID", ddlSearchCategory.SelectedValue);
                }
                else
                {
                    cmd = new SqlCommand("sp_GetUserAlbums", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                }

                cmd.Parameters.AddWithValue("@UserID", Session["UserID"]);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvAlbums.DataSource = dt;
                gvAlbums.DataBind();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            int userID = Convert.ToInt32(Session["UserID"]);
            string albumName = txtAlbumName.Text.Trim();

            if (string.IsNullOrWhiteSpace(ddlCategory.SelectedValue))
            {
                lblMessage.Text = "Please select a category.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            int categoryID = Convert.ToInt32(ddlCategory.SelectedValue);

            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlCommand cmd;
                bool isNew = string.IsNullOrEmpty(hfAlbumID.Value);

                if (isNew)
                {
                    cmd = new SqlCommand("sp_AddAlbum", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@AlbumName", albumName);
                    cmd.Parameters.AddWithValue("@UserID", userID);
                    cmd.Parameters.AddWithValue("@CategoryID", categoryID);
                }
                else
                {
                    cmd = new SqlCommand("sp_UpdateAlbum", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@AlbumID", hfAlbumID.Value);
                    cmd.Parameters.AddWithValue("@AlbumName", albumName);
                    cmd.Parameters.AddWithValue("@CategoryID", categoryID);
                }

                con.Open();
                cmd.ExecuteNonQuery();

                lblMessage.Text = isNew ? "Album added successfully!" : "Album updated successfully!";
                lblMessage.ForeColor = System.Drawing.Color.Green;

                ClearForm();
                LoadAlbums();
            }
        }

        protected void gvAlbums_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int albumID = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditAlbum")
            {
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    SqlCommand cmd = new SqlCommand("SELECT * FROM Albums WHERE AlbumID = @AlbumID", con);
                    cmd.Parameters.AddWithValue("@AlbumID", albumID);

                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        txtAlbumName.Text = reader["AlbumName"].ToString();
                        ddlCategory.SelectedValue = reader["CategoryID"].ToString();
                        hfAlbumID.Value = reader["AlbumID"].ToString();
                    }
                }
            }
            else if (e.CommandName == "DeleteAlbum")
            {
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    SqlCommand cmd = new SqlCommand("sp_DeleteAlbum", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@AlbumID", albumID);

                    con.Open();
                    cmd.ExecuteNonQuery();

                    lblMessage.Text = "Album deleted.";
                    lblMessage.ForeColor = System.Drawing.Color.Red;

                    ClearForm();
                    LoadAlbums();
                }
            }
        }

        private void ClearForm()
        {
            txtAlbumName.Text = "";
            ddlCategory.SelectedIndex = 0;
            hfAlbumID.Value = "";
        }

        protected void ddlSearchCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadAlbums();
        }

        protected void btnClearFilter_Click(object sender, EventArgs e)
        {
            ddlSearchCategory.SelectedIndex = 0;
            LoadAlbums();
        }
    }
}
