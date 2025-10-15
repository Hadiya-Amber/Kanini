using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace PhotoGalleryApp.DAL
{
    public static class DBHelper
    {
        private static string connectionString = ConfigurationManager.ConnectionStrings["PhotoGallery"].ConnectionString;

        public static int ExecuteCommand(string query, SqlParameter[] parameters)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
