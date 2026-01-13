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

namespace InventoryTrackerCSCI370
{
    public partial class LoginForm : Form

    {
        public LoginForm()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection("Data Source = .\\SQLEXPRESS; Initial Catalog = InventoryTrackerDB; Integrated Security = True");
        SqlCommand cmd = new SqlCommand();
        SqlDataReader reader;
        private void btnLogin_Click(object sender, EventArgs e)
        {
            cmd = new SqlCommand();
            cmd.Connection = con;

            cmd.CommandText =
                "SELECT IsVerified FROM Users WHERE Email='" +
                txtEmail.Text + "' AND Password='" + txtPassword.Text + "'";

            con.Open();
            object result = cmd.ExecuteScalar();
            con.Close();

            if (result == null)
            {
                MessageBox.Show("Invalid email or password");
            }
            else if (result.ToString() == "0")
            {
                MessageBox.Show("Please verify your email first");
                new VerifyForm(txtEmail.Text).Show();
                this.Hide();
            }
            else
            {
                new MainForm().Show();
                this.Hide();
            }
        }

        private void btnSignup_Click(object sender, EventArgs e)
        {
            new SignupForm().Show();
            this.Hide();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void linksignup_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new SignupForm().Show();
            this.Hide();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        

     
    }
}
