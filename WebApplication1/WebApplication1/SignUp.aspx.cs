using System;
using System.Data.SqlClient;

namespace WebApplication1
{
    public partial class SignUp : System.Web.UI.Page
    {
        protected void btnSignUp_Click(object sender, EventArgs e)
        {
            string query = "INSERT INTO Users (Username, Password, Email) VALUES (@Username, @Password, @Email)";
            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@Username", txtUsername.Text),
        new SqlParameter("@Password", txtPassword.Text),
        new SqlParameter("@Email", txtEmail.Text)
            };

            int result = DBHelper.ExecuteCommand(query, parameters);

            if (result > 0)
            {
                lblMessage.Text = "Registration successful!";
            }
            else
            {
                lblMessage.Text = "Error during registration.";
            }
        }

    }
}

