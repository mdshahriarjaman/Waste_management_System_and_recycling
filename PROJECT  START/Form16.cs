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

namespace PROJECT__START
{
    public partial class Form16 : Form
    {
        public Form16()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form4 form = new Form4();
            form.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 form = new Form1();
            form.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            DateTime submissionDate = dateTimePicker1.Value;

            // Get the selected waste types
            List<string> wasteTypes = new List<string>();
            if (checkBox1.Checked) wasteTypes.Add("Metal");
            if (checkBox2.Checked) wasteTypes.Add("Plastic");
            if (checkBox3.Checked) wasteTypes.Add("Organic");
            if (checkBox4.Checked) wasteTypes.Add("Liquid");

            bool cleaningRequested = checkBox5.Checked;

            // Validate input
            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Please enter your username.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (wasteTypes.Count == 0)
            {
                MessageBox.Show("Please select at least one waste type.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check if the username exists
            if (!DoesUserHaveSubscription(username))
            {
                MessageBox.Show("The user does not have a subscription.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Proceed with data insertion
            try
            {
                string connectionString = "data source=LAPTOP-00GSTBRP\\SQLEXPRESS; database=PROJECT; integrated security=SSPI";

                string query = "INSERT INTO [dbo].[RequestFromPremium] (USERNAME, SUBMISSION_DATE, WASTE_TYPE, CLEANING) " +
                               "VALUES (@Username, @SubmissionDate, @WasteType, @Cleaning)";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    foreach (string wasteType in wasteTypes)
                    {
                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@Username", username);
                            command.Parameters.AddWithValue("@SubmissionDate", submissionDate);
                            command.Parameters.AddWithValue("@WasteType", wasteType);
                            command.Parameters.AddWithValue("@Cleaning", cleaningRequested ? 1 : 0); // Store 1 for true, 0 for false

                            command.ExecuteNonQuery();
                        }
                    }
                }

                MessageBox.Show("Submission saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Clear the form after submission
                ClearForm();
                this.Hide();
                Form4 form = new Form4();
                form.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private bool DoesUserHaveSubscription(string username)
        {
            string connectionString = "data source=LAPTOP-00GSTBRP\\SQLEXPRESS; database=PROJECT; integrated security=SSPI";

            try
            {
                string query = "SELECT COUNT(*) FROM [dbo].[RequestFromPremium] WHERE USERNAME = @Username";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username);

                        int count = (int)command.ExecuteScalar();
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        private void ClearForm()
        {
            textBox1.Clear();
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            checkBox4.Checked = false;
            checkBox5.Checked = false;
            checkBox6.Checked = true;
        }

    }
}
