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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace PROJECT__START
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            SqlConnection con = new SqlConnection();

            string USERNAME  = USERNAMEtextBox.Text;
            string PASSWORD = PASSWORDtextbox.Text;

            if (string.IsNullOrWhiteSpace(USERNAME) || string.IsNullOrWhiteSpace(PASSWORD))
            {
                MessageBox.Show("Please enter both USERNAME and PASSWORD.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connectionString = "data source=LAPTOP-00GSTBRP\\SQLEXPRESS; database=PROJECT; integrated security=SSPI";
           

            string query = "SELECT COUNT(*) FROM Registration WHERE USERNAME = @USERNAME AND PASSWORD COLLATE SQL_Latin1_General_CP1_CS_AS = @PASSWORD";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@USERNAME", USERNAME);
                    command.Parameters.AddWithValue("@PASSWORD", PASSWORD);

                    connection.Open();

                    int count = Convert.ToInt32(command.ExecuteScalar());

                    if (count > 0)
                    {
                        MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Hide();
                        Form4 f3 = new Form4();
                        f3.Show();

                    }
                    else
                    {
                        MessageBox.Show("Invalid USERNAME or PASSWORD.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }


                }
            }

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == false)
            {
                PASSWORDtextbox.UseSystemPasswordChar = true;
            }
            else
            {
                PASSWORDtextbox.UseSystemPasswordChar = false;
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {
           Application.Exit();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form2 form = new Form2();
            form.ShowDialog();


        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

            this.Hide();
            Form3 form = new Form3();
            form.ShowDialog();

        }

        private void USERIDtextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form20 form = new Form20();
            form.ShowDialog();

        }
    }
}
