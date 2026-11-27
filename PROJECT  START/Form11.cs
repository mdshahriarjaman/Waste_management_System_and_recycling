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
    public partial class Form11 : Form
    {
        public Form11()
        {
            InitializeComponent();
            LoadOrdersData(); 
        }
        private void LoadOrdersData()
        {
            string connectionString = "data source=LAPTOP-00GSTBRP\\SQLEXPRESS; database=PROJECT; integrated security=SSPI";
            string query = "SELECT ORDER_ID, PRODUCT_ID, PRODUCT_NAME, CREATED_FROM, PRICE, QUANTITY FROM [dbo].[ORDERS]";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        
                        dataGridView4.DataSource = dataTable;

                        
                        dataGridView4.Columns["ORDER_ID"].HeaderText = "Order ID";
                        dataGridView4.Columns["PRODUCT_ID"].HeaderText = "Product ID";
                        dataGridView4.Columns["PRODUCT_NAME"].HeaderText = "Product Name";
                        dataGridView4.Columns["CREATED_FROM"].HeaderText = "Created From";
                        dataGridView4.Columns["PRICE"].HeaderText = "Price";
                        dataGridView4.Columns["QUANTITY"].HeaderText = "Quantity";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading orders data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form5 form10 = new Form5();
            form10.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form6 form10 = new Form6();
            form10.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form10 form10 = new Form10();
            form10.ShowDialog();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form11_Load(object sender, EventArgs e)
        {

        }
    }
}
