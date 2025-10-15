using System;
using System.IO;
using System.Configuration;
using System.Data.SqlClient;

namespace SnapShot.User
{
    public partial class DownloadPhoto : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string relativePath = Request.QueryString["file"];

            if (!string.IsNullOrEmpty(relativePath))
            {
                string filePath = Server.MapPath(relativePath);
                if (File.Exists(filePath))
                {
                    string fileName = Path.GetFileName(filePath);

                    // Optional Server Backup (Copy to /DownloadedPhotos/)
                    string backupFolder = Server.MapPath("~/DownloadedPhotos/");
                    if (!Directory.Exists(backupFolder))
                        Directory.CreateDirectory(backupFolder);
                    string backupPath = Path.Combine(backupFolder, fileName);
                    File.Copy(filePath, backupPath, true); // Overwrite if exists

                    // Log download in database
                    if (Session["UserID"] != null)
                    {
                        try
                        {
                            string connStr = ConfigurationManager.ConnectionStrings["SnapShotCS"].ConnectionString;
                            using (SqlConnection conn = new SqlConnection(connStr))
                            {
                                string query = "INSERT INTO PhotoDownloads (PhotoPath, DownloadedBy) VALUES (@Path, @UserID)";
                                SqlCommand cmd = new SqlCommand(query, conn);
                                cmd.Parameters.AddWithValue("@Path", relativePath);
                                cmd.Parameters.AddWithValue("@UserID", Session["UserID"]);
                                conn.Open();
                                cmd.ExecuteNonQuery();
                            }
                        }
                        catch (Exception ex)
                        {
                            // Optional: log or show error
                            Response.Write("❌ Error logging download: " + ex.Message);
                        }
                    }

                    // Send file to browser for download
                    Response.Clear();
                    Response.ContentType = "application/octet-stream";
                    Response.AppendHeader("Content-Disposition", $"attachment; filename={fileName}");
                    Response.TransmitFile(filePath);
                    Response.End();
                }
                else
                {
                    Response.Write("❌ File not found.");
                }
            }
            else
            {
                Response.Write("❌ Invalid download request.");
            }
        }
    }
}
