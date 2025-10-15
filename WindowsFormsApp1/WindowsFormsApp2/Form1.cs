using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("server=LAPTOP-R68LUJKV\\SQLExpress;database=ASS1;integrated security=true;trustservercertificate=true;");
            conn.Open();
            SqlCommand cmd = new SqlCommand("select * from Product", conn);
            SqlDataReader sdr = cmd.ExecuteReader();

            DataTable dt = new DataTable();
            dt.Load(sdr);

            dataGridView1.DataSource = dt;

            sdr.Close();
            conn.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("server=LAPTOP-R68LUJKV\\SQLExpress;database=DAY2;integrated security=true;trustservercertificate=true;");
            conn.Open();
            SqlCommand cmd = new SqlCommand("select * from Product", conn);
            SqlDataReader sdr = cmd.ExecuteReader();

            DataTable dt = new DataTable();
            dt.Load(sdr);

            dataGridView1.DataSource = dt;

            sdr.Close();
            conn.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("server=LAPTOP-R68LUJKV\\SQLExpress;database=DAY2;integrated security=true;trustservercertificate=true;");
            conn.Open();
            int id = int.Parse(txtProId.Text);
            string nm = txtProName.Text;
            decimal price=Convert.ToDecimal(txtPrice.Text);
            SqlCommand cmd = new SqlCommand("insert into Product values(@pid,@pname,@price)", conn);
            cmd.Parameters.AddWithValue("@pid", id);
            cmd.Parameters.AddWithValue("@pname", nm);
            cmd.Parameters.AddWithValue("@price", price);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Record inserted successfully");
            conn.Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("server=LAPTOP-R68LUJKV\\SQLExpress;database=DAY2;integrated security=true;trustservercertificate=true;");
            conn.Open();

            int id = int.Parse(txtProId.Text);

            SqlCommand cmd = new SqlCommand("SELECT * FROM Product WHERE proid = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);

            SqlDataReader sdr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(sdr);

            dataGridView1.DataSource = dt;
            //if (sdr.Read())
            //{
            //    txtProId.Text = sdr["proid"].ToString();
            //    txtProName.Text = sdr["proname"].ToString();
            //    txtPrice.Text = sdr["price"].ToString();
            //    txtProId.Enabled = false;
            //}
            //else
            //{
            //    MessageBox.Show("No product found with the given ID.");
            //}
            sdr.Close();
            conn.Close();

        }

        private void btnCount_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("server=LAPTOP-R68LUJKV\\SQLExpress;database=DAY2;integrated security=true;trustservercertificate=true;");
            conn.Open();
            SqlCommand cmd = new SqlCommand("select count(*) from Product", conn);
            int count = (int)cmd.ExecuteScalar();
            MessageBox.Show($"Total No: of Products:{count}");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("server=LAPTOP-R68LUJKV\\SQLExpress;database=DAY2;integrated security=true;trustservercertificate=true;");
            conn.Open();
            int id = int.Parse(txtProId.Text);
            string nm = txtProName.Text;
            decimal price = Convert.ToDecimal(txtPrice.Text);
            SqlCommand cmd = new SqlCommand("update Product set proname=@name,price=@price where proid=@id", conn);
            cmd.Parameters.AddWithValue("@name", nm);
            cmd.Parameters.AddWithValue("@price", price);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Record Updated Successfully");
            conn.Close();
        }

        

        private void btn_delete_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("server=LAPTOP-R68LUJKV\\SQLExpress;database=DAY2;integrated security=true;trustservercertificate=true;");
            conn.Open();

            int id = int.Parse(txtProId.Text);

            SqlCommand cmd = new SqlCommand("delete from Product where proid=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);

            int rowsAffected = cmd.ExecuteNonQuery();
            if (rowsAffected > 0)
            {
                MessageBox.Show("Record deleted successfully.");
            }
            else
            {
                MessageBox.Show("No record found with the given ID.");
            }

            conn.Close();
        }
    }
}
