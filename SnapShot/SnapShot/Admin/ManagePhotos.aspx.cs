using SnapShot.Admin;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI.WebControls;

namespace SnapShot.Admin
{
    public partial class ManagePhotos : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["SnapShotCS"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"]?.ToString() != "Admin")
                Response.Redirect("~/Account/Login.aspx");

            if (!IsPostBack)
            {
                LoadCategories();
                LoadPhotos();
            }
        }

        private void LoadCategories()
        {
            DataTable dt = GetCategories();
            ddlCategory.DataSource = dt;
            ddlCategory.DataTextField = "CategoryName";
            ddlCategory.DataValueField = "CategoryID";
            ddlCategory.DataBind();
            ddlCategory.Items.Insert(0, new ListItem("-- Add Categories --", "0"));

            ddlEditCategory.DataSource = dt;
            ddlEditCategory.DataTextField = "CategoryName";
            ddlEditCategory.DataValueField = "CategoryID";
            ddlEditCategory.DataBind();
            ddlEditCategory.Items.Insert(0, new ListItem("-- Edit Categories --", "0"));

            ddlFilterCategory.DataSource = dt;
            ddlFilterCategory.DataTextField = "CategoryName";
            ddlFilterCategory.DataValueField = "CategoryID";
            ddlFilterCategory.DataBind();
            ddlFilterCategory.Items.Insert(0, new ListItem("-- All Categories --", "0"));
        }

        private DataTable GetCategories()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT CategoryID, CategoryName FROM Categories", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        private void LoadPhotos(int categoryId = 0)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlDataAdapter da = new SqlDataAdapter(@"
                    SELECT P.PhotoID, P.PhotoTitle, P.PhotoPath, P.CategoryID, C.CategoryName, P.UploadDate
                    FROM Photos P
                    INNER JOIN Categories C ON P.CategoryID = C.CategoryID
                    " + (categoryId > 0 ? "WHERE P.CategoryID = @CatID" : "") + @"
                    ORDER BY P.UploadDate DESC", conn);

                if (categoryId > 0)
                    da.SelectCommand.Parameters.AddWithValue("@CatID", categoryId);

                DataTable dt = new DataTable();
                da.Fill(dt);
                gvPhotos.DataSource = dt;
                gvPhotos.DataBind();
            }
        }

        protected void ddlFilterCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            int catId = Convert.ToInt32(ddlFilterCategory.SelectedValue);
            LoadPhotos(catId);
        }

        protected void btnUpload_Click(object sender, EventArgs e)
        {
            if (!fuPhoto.HasFile)
            {
                lblMessage.CssClass = "text-danger";
                lblMessage.Text = "❌ Please select a file.";
                return;
            }

            string fileName = Guid.NewGuid() + Path.GetExtension(fuPhoto.FileName);  
            string dbPath = "~/Images/Uploads/" + fileName;  //for database(virtual path)
            string savePath = Server.MapPath(dbPath);   //converts virtual to physical path

            Directory.CreateDirectory(Path.GetDirectoryName(savePath));
            fuPhoto.SaveAs(savePath);

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Photos (PhotoTitle, PhotoPath, CategoryID, UploadedBy) VALUES (@title, @path, @cat, @uid)", conn);
                cmd.Parameters.AddWithValue("@title", txtTitle.Text);
                cmd.Parameters.AddWithValue("@path", dbPath);
                cmd.Parameters.AddWithValue("@cat", ddlCategory.SelectedValue);
                cmd.Parameters.AddWithValue("@uid", Session["UserID"]);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            lblMessage.CssClass = "text-success";
            lblMessage.Text = "✅ Photo uploaded!";
            txtTitle.Text = "";
            LoadPhotos();
        }

        protected void gvPhotos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int photoId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "DeletePhoto")
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    SqlCommand get = new SqlCommand("SELECT PhotoPath FROM Photos WHERE PhotoID = @id", conn);
                    get.Parameters.AddWithValue("@id", photoId);
                    object path = get.ExecuteScalar();

                    if (path != null)
                    {
                        string fullPath = Server.MapPath(path.ToString());
                        if (File.Exists(fullPath))
                            File.Delete(fullPath);
                    }

                    SqlCommand del = new SqlCommand("DELETE FROM Photos WHERE PhotoID = @id", conn);
                    del.Parameters.AddWithValue("@id", photoId);
                    del.ExecuteNonQuery();
                }

                LoadPhotos(GetSelectedFilterId());
            }

            if (e.CommandName == "EditPhoto")
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    SqlCommand cmd = new SqlCommand("SELECT PhotoTitle, CategoryID FROM Photos WHERE PhotoID = @id", conn);
                    cmd.Parameters.AddWithValue("@id", photoId);
                    conn.Open();
                    SqlDataReader rdr = cmd.ExecuteReader();
                    if (rdr.Read())
                    {
                        hfPhotoID.Value = photoId.ToString();
                        txtEditTitle.Text = rdr["PhotoTitle"].ToString();
                        ddlEditCategory.SelectedValue = rdr["CategoryID"].ToString();
                    }
                }
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            int photoId = Convert.ToInt32(hfPhotoID.Value);
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("UPDATE Photos SET PhotoTitle=@title, CategoryID=@cat WHERE PhotoID=@id", conn);
                cmd.Parameters.AddWithValue("@title", txtEditTitle.Text);
                cmd.Parameters.AddWithValue("@cat", ddlEditCategory.SelectedValue);
                cmd.Parameters.AddWithValue("@id", photoId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            lblEditMessage.Text = "✅ Updated!";
            LoadPhotos(GetSelectedFilterId());
        }

        private int GetSelectedFilterId() => ddlFilterCategory.SelectedValue == "0" ? 0 : Convert.ToInt32(ddlFilterCategory.SelectedValue);
    }
}
