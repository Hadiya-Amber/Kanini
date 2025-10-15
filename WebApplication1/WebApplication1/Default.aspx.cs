using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using WebApplication1.DAL;

namespace WebApplication1
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                var con = DBHelper.GetConnection();
                Response.Write("<script>alert('Database Connected Successfully!');</script>");
                con.Close();
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Database Connection Failed: " + ex.Message + "');</script>");
            }
        }
    }
}