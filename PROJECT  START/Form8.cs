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
    public partial class Form8 : Form
    {
        public Form8()
        {
            InitializeComponent();
        }

        private void Form8_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            this.Hide();
            Form9 form4 = new Form9();
            form4.ShowDialog();


        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form7 form = new Form7();
            form.ShowDialog();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            string selectedPaymentMethod = string.Empty;

            if (radioButton1.Checked)
                selectedPaymentMethod = "Bkash";
            else if (radioButton2.Checked)
                selectedPaymentMethod = "Nagad";
            else if (radioButton3.Checked)
                selectedPaymentMethod = "Rocket";

            if (!string.IsNullOrEmpty(selectedPaymentMethod))
            {
                MessageBox.Show($"Payment Method Selected: {selectedPaymentMethod}", "Payment Method", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Please select a payment method.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            this.Hide();
            Form9 form4 = new Form9();
            form4.ShowDialog();

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
          
            this.Hide();
            Form7 form4 = new Form7();
            form4.ShowDialog();

        }

        private void label2_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }
    }
}
