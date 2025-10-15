using System;
using System.Data.SqlClient;
using System.Configuration;

namespace SnapShot.Account
{
    public partial class Logout : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] != null)
            {
                string connStr = ConfigurationManager.ConnectionStrings["SnapShotCS"].ConnectionString;
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    SqlCommand cmd = new SqlCommand(@"
                        UPDATE TOP (1) UserSessions 
                        SET LogoutTime = GETDATE() 
                        WHERE UserID = @UserID AND LogoutTime IS NULL
                        ORDER BY SessionID DESC", con);

                    cmd.Parameters.AddWithValue("@UserID", Convert.ToInt32(Session["UserID"]));

                    try
                    {
                        con.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        // Optional debug:
                        // Response.Write("Rows Updated: " + rowsAffected);
                    }
                    catch (Exception ex)
                    {
                        // Optional: log to file/db
                        // Response.Write("Error: " + ex.Message);
                    }
                }
            }

            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Account/Login.aspx");
        }
    }
}
