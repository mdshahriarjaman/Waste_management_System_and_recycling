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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace PROJECT__START
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            SqlConnection con = new SqlConnection();

            string ADMINID  = textBox1.Text;
            string PASSWORD = textBox2.Text;


            if (string.IsNullOrWhiteSpace(ADMINID) || string.IsNullOrWhiteSpace(PASSWORD))
            {
                MessageBox.Show("Please enter both AdminID and PASSWORD.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connectionString = "data source=LAPTOP-00GSTBRP\\SQLEXPRESS; database=PROJECT; integrated security=SSPI";


            string query = "SELECT COUNT(*) FROM ADMIN_LOGIN WHERE ADMINID = @ADMINID AND PASSWORD COLLATE SQL_Latin1_General_CP1_CS_AS = @PASSWORD";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ADMINID", ADMINID);
                    command.Parameters.AddWithValue("@PASSWORD", PASSWORD);

                    connection.Open();

                    int count = Convert.ToInt32(command.ExecuteScalar());

                    if (count > 0)
                    {
                        MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Hide();
                        Form6 f3 = new Form6();
                        f3.Show();

                    }
                    else
                    {
                        MessageBox.Show("Invalid ADMINID or PASSWORD.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }


                }
            }





           



        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form3 form2 = new Form3();      
            form2.ShowDialog();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            textBox2.UseSystemPasswordChar = !checkBox1.Checked;

        }
    }
}
