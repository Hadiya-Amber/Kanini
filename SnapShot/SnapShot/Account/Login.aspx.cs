using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace SnapShot.Account
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && Session["RegSuccess"] != null)
            {
                lblMessage.Text = Session["RegSuccess"].ToString();
                lblMessage.ForeColor = System.Drawing.Color.Green;
                Session.Remove("RegSuccess");
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string connStr = ConfigurationManager.ConnectionStrings["SnapShotCS"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("sp_LoginUser", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim());
                cmd.Parameters.AddWithValue("@Password", txtPassword.Text.Trim());

                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        string role = reader["Role"].ToString();
                        string username = reader["Username"].ToString();
                        string userID = reader["UserID"].ToString();

                        // Store in session
                        Session["Username"] = username;
                        Session["UserID"] = userID;
                        Session["Role"] = role;

                        reader.Close(); // Close reader before issuing another command

                        // Insert session details into UserSessions table
                        SqlCommand logCmd = new SqlCommand(@"INSERT INTO UserSessions (UserID, Username, Role) 
                                                             VALUES (@UserID, @Username, @Role)", con);
                        logCmd.Parameters.AddWithValue("@UserID", userID);
                        logCmd.Parameters.AddWithValue("@Username", username);
                        logCmd.Parameters.AddWithValue("@Role", role);
                        logCmd.ExecuteNonQuery();

                        // Redirect to appropriate page
                        if (role == "Admin")
                            Response.Redirect("~/Admin/Dashboard.aspx");
                        else
                            Response.Redirect("~/User/Gallery.aspx");
                    }
                    else
                    {
                        lblMessage.Text = "Invalid username or password.";
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                    }
                }
                catch (Exception)
                {
                    lblMessage.Text = "Something went wrong. Please try again.";
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
        }
    }
}
