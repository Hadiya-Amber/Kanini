using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace PhotoGalleryApp.Pages
{
    public partial class Photo : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("~/Pages/Login.aspx");
            }

            if (!IsPostBack)
            {
                if (Request.QueryString["AlbumID"] == null)
                {
                    lblMessage.Text = "Invalid Album.";
                    lblMessage.CssClass = "error";
                    btnUpload.Enabled = false;
                }
            }
        }

        protected void btnUpload_Click(object sender, EventArgs e)
        {
            if (!fileUpload.HasFile)
            {
                lblMessage.Text = "Please select a photo to upload.";
                lblMessage.CssClass = "error";
                return;
            }

            string albumId = Request.QueryString["AlbumID"];
            int userId = Convert.ToInt32(Session["UserID"]);
            string photoTitle = txtPhotoTitle.Text.Trim();

            if (string.IsNullOrEmpty(photoTitle))
            {
                lblMessage.Text = "Photo title is required.";
                lblMessage.CssClass = "error";
                return;
            }

            string extension = Path.GetExtension(fileUpload.FileName).ToLower();

            // Normalize .jpeg to .jpg
            if (extension == ".jpeg") extension = ".jpg";

            string[] allowedExtensions = { ".jpg", ".png", ".gif" };
            if (Array.IndexOf(allowedExtensions, extension) < 0)
            {
                lblMessage.Text = "Only image files (.jpg, .png, .gif) are allowed.";
                lblMessage.CssClass = "error";
                return;
            }

            // Get clean file name with normalized extension
            string baseFileName = Path.GetFileNameWithoutExtension(fileUpload.FileName);
            string fileName = baseFileName + extension;

            string folderPath = Server.MapPath("~/Images/");
            string filePath = Path.Combine(folderPath, fileName);

            try
            {
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                // Overwrite if exists — or generate unique name
                fileUpload.SaveAs(filePath);

                string connStr = ConfigurationManager.ConnectionStrings["PhotoGalleryConnectionString"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    SqlCommand cmd = new SqlCommand("sp_AddPhoto", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PhotoTitle", photoTitle);
                    cmd.Parameters.AddWithValue("@PhotoPath", fileName);
                    cmd.Parameters.AddWithValue("@AlbumID", Convert.ToInt32(albumId));
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                lblMessage.Text = "Photo uploaded successfully!";
                lblMessage.CssClass = "message";
                txtPhotoTitle.Text = "";
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
                lblMessage.CssClass = "error";
            }
        }
    }
}
