using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PROJECT__START
{
    public partial class Form9 : Form
    {
        public Form9()
        {
            InitializeComponent();
        }

        private void Form9_Load(object sender, EventArgs e)
        {

        }



        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form16 form = new Form16();
            form.ShowDialog();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form8 form = new Form8();
            form.ShowDialog();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

            if (checkBox1.Checked == false)
            {
                textBox2.UseSystemPasswordChar = true;
            }
            else
            {
                textBox2.UseSystemPasswordChar = false;
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Account Number is required!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; 
            }

           
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Password is required!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; 
            }

            
            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Amount is required!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; 
            }

            
            if (!decimal.TryParse(textBox3.Text, out decimal amount))
            {
                MessageBox.Show("Please enter a valid number for the Amount!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; 
            }

            if (amount != 500)
            {
                MessageBox.Show("Amount must be exactly 500 for the payment!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; 
            }

           
            MessageBox.Show("Payment Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Hide();
            Form16 form4 = new Form16();
            form4.ShowDialog();

           
        }
           

        

        private void button2_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            Form8 form4 = new Form8();
            form4.ShowDialog();

        }

        private void checkBox1_CheckedChanged_1(object sender, EventArgs e)
        {
            if (checkBox1.Checked == false)
            {
                textBox2.UseSystemPasswordChar = true;
            }
            else
            {
                textBox2.UseSystemPasswordChar = false;
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
