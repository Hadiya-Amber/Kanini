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

namespace WindowsFormsApp3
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

        }

        private void btn_Insert_Click(object sender, EventArgs e)
        {
            int id;
            decimal fees;

            if (!int.TryParse(txt_Id.Text, out id))
            {
                MessageBox.Show("Please enter a valid numeric Student ID.");
                return;
            }
            if (!decimal.TryParse(txtFees.Text, out fees))
            {
                MessageBox.Show("Please enter a valid amount for Fees.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // Check if ID already exists
                SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Students WHERE StudId=@id", conn);
                checkCmd.Parameters.AddWithValue("@id", id);
                int count = (int)checkCmd.ExecuteScalar();

                if (count > 0)
                {
                    MessageBox.Show("Student ID already exists. Use Update instead.");
                    return;
                }

                string query = "INSERT INTO Students VALUES(@id, @name, @course, @fees)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@name", txt_Name.Text);
                cmd.Parameters.AddWithValue("@course", txt_Course.Text);
                cmd.Parameters.AddWithValue("@fees", fees);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Student inserted successfully");
                ClearFields();
                LoadAllStudents();
            }
        }

        private void btn_Update_Click(object sender, EventArgs e)
        {
            int id;
            decimal fees;

            if (!int.TryParse(txt_Id.Text, out id))
            {
                MessageBox.Show("Please enter a valid numeric Student ID.");
                return;
            }
            if (!decimal.TryParse(txtFees.Text, out fees))
            {
                MessageBox.Show("Please enter a valid amount for Fees.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "UPDATE Students SET StudName=@name, Course=@course, Fees=@fees WHERE StudId=@id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@name", txt_Name.Text);
                cmd.Parameters.AddWithValue("@course", txt_Course.Text);
                cmd.Parameters.AddWithValue("@fees", fees);
                conn.Open();
                cmd.ExecuteNonQuery();

                MessageBox.Show("Student updated");
                ClearFields();
                LoadAllStudents();
            }
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txt_Id.Text, out id))
            {
                MessageBox.Show("Please enter a valid numeric Student ID.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "DELETE FROM Students WHERE StudId=@id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();

                MessageBox.Show("Student deleted");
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

                int id;
                if (!int.TryParse(txt_Id.Text, out id))
                {
                    MessageBox.Show("Please enter a valid numeric Student ID.");
                    return;
                }

                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    // ❗ Use exact column names as in DB
                    txt_Name.Text = reader["StudName"].ToString();
                    txt_Course.Text = reader["Course"].ToString();
                    txtFees.Text = reader["Fees"].ToString();
                }
                else
                {
                    MessageBox.Show("Student not found");
                }
            }
        }


        private void btn_Filter_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT * FROM Students WHERE Course=@course";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@course", txt_Course.Text);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvStudents.DataSource = dt;
            }
        }

        private void btn_View_Click(object sender, EventArgs e)
        {
            LoadAllStudents();
        }

        private void btn_Load_Click(object sender, EventArgs e)
        {
            LoadAllStudents();
        }

        private void btn_Clear_Click(object sender, EventArgs e)
        {
            ClearFields();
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

        private void ClearFields()
        {
            txt_Id.Clear();
            txt_Name.Clear();
            txt_Course.Clear();
            txtFees.Clear();
        }

        private void dgvStudents_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}