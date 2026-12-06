using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;



namespace InventoryTrackerCSCI370
{
    public partial class SignupForm : Form
    {
        public SignupForm()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection("Data Source = .\\SQLEXPRESS; Initial Catalog = InventoryTrackerDB; Integrated Security = True");
        SqlCommand cmd;
        SqlDataReader reader;

     
        private void btnBack_Click(object sender, EventArgs e)
        {
            new LoginForm().Show();
            this.Close();
        }
           
                   
               

        private void linkLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new LoginForm().Show();
            this.Hide();
        }

        private void SignupForm_Load(object sender, EventArgs e)
        {

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string smtpEmail = Environment.GetEnvironmentVariable("INVENTORY_SMTP_EMAIL");
            string smtpAppPassword = Environment.GetEnvironmentVariable("INVENTORY_SMTP_APP_PASSWORD");
            if (string.IsNullOrWhiteSpace(smtpEmail) || string.IsNullOrWhiteSpace(smtpAppPassword))
            {
                MessageBox.Show("Configure INVENTORY_SMTP_EMAIL and INVENTORY_SMTP_APP_PASSWORD before registering an account.");
                return;
            }

            if (txtName.Text.Trim() == "")
            {
                MessageBox.Show("Please enter your full name");
                return;
            }

            if (txtEmail.Text.Trim() == "")
            {
                MessageBox.Show("Please enter your email");
                return;
            }

            if (!txtEmail.Text.Contains("@"))
            {
                MessageBox.Show("Please enter a valid email address");
                return;
            }

            if (txtPassword.Text.Trim() == "")
            {
                MessageBox.Show("Please enter your password");
                return;
            }

            if (txtPassword.Text.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters");
                return;
            }

           
            cmd = new SqlCommand(
                "SELECT IsVerified FROM Users WHERE Email='" + txtEmail.Text + "'",
                con
            );

            con.Open();
            object result = cmd.ExecuteScalar();
            con.Close();

            if (result != null)
            {
                MessageBox.Show("This email is already registered. Please login.");
                new LoginForm().Show();
                this.Close();
                return;
            }



            Random rnd = new Random();
            string code = rnd.Next(100000, 999999).ToString();

            cmd = new SqlCommand(
                "INSERT INTO Users (Name, Email, Password, VerificationCode, IsVerified) VALUES ('" +
                txtName.Text + "','" +
                txtEmail.Text + "','" +
                txtPassword.Text + "','" +
                code + "',0)",
                con
            );

            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
                con.Close();
                return;
            }

            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(smtpEmail);
                mail.To.Add(txtEmail.Text);
                mail.Subject = "Verification Code";
                mail.Body = "Your verification code is: " + code;

                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new NetworkCredential(smtpEmail, smtpAppPassword);
                smtp.EnableSsl = true;
                smtp.Send(mail);

                MessageBox.Show("Verification code sent to your email");

                new VerifyForm(txtEmail.Text).Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Email error: " + ex.Message);
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

       
    }
}
