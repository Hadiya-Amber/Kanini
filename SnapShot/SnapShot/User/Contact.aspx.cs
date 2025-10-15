using System;
using System.Configuration;
using System.Data.SqlClient;

namespace SnapShot.User
{
    public partial class Contact : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["SnapShotCS"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"] == null)
                Response.Redirect("~/Account/Login.aspx");
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("sp_StoreContactMessage", conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@Message", txtMessage.Text.Trim());

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            lblStatus.Text = $"Thank you {txtName.Text}! Your message has been received.";
            txtName.Text = "";
            txtEmail.Text = "";
            txtMessage.Text = "";
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("~/Account/Login.aspx");
        }
    }
}
