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

namespace Students
{

    public partial class Form1 : Form
    {
        string connStr = "server=LAPTOP-R68LUJKV\\SQLExpress;database=ASS1;integrated security=true;trustservercertificate=true;";
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadAllStudents();
        }

        private void btn_Insert_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "INSERT INTO Students VALUES(@id, @name, @course, @fees)";
                SqlCommand cmd = new SqlCommand(query, conn);

                if (!int.TryParse(textBox1.Text, out int id))
                {
                    MessageBox.Show("Invalid ID"); return;
                }
                if (!decimal.TryParse(textBox4.Text, out decimal fees))
                {
                    MessageBox.Show("Invalid Fee"); return;
                }

                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@name", textBox2.Text);
                cmd.Parameters.AddWithValue("@course", textBox3.Text);
                cmd.Parameters.AddWithValue("@fees", fees);

                conn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Student Inserted");
                ClearFields();
                LoadAllStudents();
            }
        }
       
        private void ClearFields()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_Update_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "UPDATE Students SET StudName=@name, Course=@course, Fees=@fees WHERE StudId=@id";
                SqlCommand cmd = new SqlCommand(query, conn);

                if (!int.TryParse(textBox1.Text, out int id)) { MessageBox.Show("Invalid ID"); return; }
                if (!decimal.TryParse(textBox4.Text, out decimal fees)) { MessageBox.Show("Invalid Fee"); return; }

                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@name", textBox2.Text);
                cmd.Parameters.AddWithValue("@course", textBox3.Text);
                cmd.Parameters.AddWithValue("@fees", fees);

                conn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Student Updated");
                ClearFields();
                LoadAllStudents();
            }
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "DELETE FROM Students WHERE StudId=@id";
                SqlCommand cmd = new SqlCommand(query, conn);

                if (!int.TryParse(textBox1.Text, out int id)) { MessageBox.Show("Invalid ID"); return; }
                cmd.Parameters.AddWithValue("@id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Student Deleted");
                ClearFields();
                LoadAllStudents();
            }
        }

        private void btn_Search_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT * FROM Students WHERE StudId=@id";
                SqlCommand cmd = new SqlCommand(query, conn);

                if (!int.TryParse(textBox1.Text, out int id)) { MessageBox.Show("Invalid ID"); return; }
                cmd.Parameters.AddWithValue("@id", id);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    textBox2.Text = reader["StudName"].ToString();
                    textBox3.Text = reader["Course"].ToString();
                    textBox4.Text = reader["Fees"].ToString();
                }
                else
                {
                    MessageBox.Show("Student not found");
                }
            }
        }

        private void btn_ViewAll_Click(object sender, EventArgs e)
        {
            LoadAllStudents();
        }
        private void LoadAllStudents()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT * FROM Students";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvStudents.DataSource = dt;
            }
        }

        private void btn_Clear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
    }

}
