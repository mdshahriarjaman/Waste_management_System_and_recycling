using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
using System.Net.Mail;
namespace PROJECT__START
{
    public partial class Form20 : Form
    {
        string randomCode;
        public static string to;
        public Form20()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            to = textBox1.Text; // Email entered by the user
            if (string.IsNullOrWhiteSpace(to))
            {
                MessageBox.Show("Please enter your email address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string from = "youremail@gmail.com"; // Replace with your sender email
            string pass = "yourapppassword";     // Replace with your app password
            randomCode = new Random().Next(999999).ToString();
            string messageBody = "Your reset code is " + randomCode;

            MailMessage message = new MailMessage();
            message.To.Add(to);
            message.From = new MailAddress(from);
            message.Body = messageBody;
            message.Subject = "Password Reset Code";

            SmtpClient smtp = new SmtpClient("smtp.gmail.com");
            smtp.EnableSsl = true;
            smtp.Port = 587;
            smtp.Credentials = new NetworkCredential(from, pass);

            try
            {
                smtp.Send(message);
                MessageBox.Show("Code sent successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error sending email: {ex.Message}");
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 form = new Form1();
            form.ShowDialog();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (randomCode == textBox2.Text)
            {
                to = textBox1.Text;
                Form21 resetPasswordForm = new Form21();
                this.Hide();
                resetPasswordForm.Show();
            }
            else
            {
                MessageBox.Show("Invalid verification code.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }
    }
}
