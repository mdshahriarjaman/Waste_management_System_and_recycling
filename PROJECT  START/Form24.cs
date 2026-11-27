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
    public partial class Form24 : Form
    {
        public Form24()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string selectedPaymentMethod = string.Empty;

            // Determine which radio button is selected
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
            Form25 form4 = new Form25();
            form4.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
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
