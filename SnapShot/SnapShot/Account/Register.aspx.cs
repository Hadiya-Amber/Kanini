using System;
using System.Configuration;
using System.Data.SqlClient;

namespace SnapShot.Account
{
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            string connStr = ConfigurationManager.ConnectionStrings["SnapShotCS"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("sp_RegisterUser", conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

         
                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();

                    // Optional success redirect
                    Session["RegSuccess"] = "Registration successful! Please log in.";
                    Response.Redirect("~/Account/Login.aspx");
                }
                catch (SqlException ex)
                {
                    lblMessage.Text = ex.Message;
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
        }
    }
}
