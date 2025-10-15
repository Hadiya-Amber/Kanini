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

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private object txtproductId;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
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
            SqlCommand cmd = new SqlCommand("select * from Product", conn);
            SqlDataReader sdr = cmd.ExecuteReader();

            DataTable dt = new DataTable();
            dt.Load(sdr);

            dataGridView1.DataSource = dt;

            sdr.Close();
            conn.Close();
        }

        //private void Form1_Load_1(object sender, EventArgs e)
        //{

        //}

        //private void button2_Click(object sender, EventArgs e)
        //{
        //    SqlConnection conn = new SqlConnection("server=LAPTOP-R68LUJKV\\SQLExpress;database=DAY2;integrated security=true;trustservercertificate=true;");
        //    conn.Open();
        //    int id = int.Parse(txtproductId.Text);

        //    SqlCommand cmd = new SqlCommand("select * from Product", conn);
        //}
    }
      
    }
