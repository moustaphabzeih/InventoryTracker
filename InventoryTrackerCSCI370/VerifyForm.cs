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
    public partial class VerifyForm : Form
    {
        string userEmail;


        public VerifyForm()
        {
            InitializeComponent();
        }

        public VerifyForm(string email)
        {
            InitializeComponent();
            userEmail = email;

        }
        SqlConnection con = new SqlConnection("Data Source = .\\SQLEXPRESS; Initial Catalog = InventoryTrackerDB; Integrated Security = True");
        SqlCommand cmd;
        SqlDataReader reader;
        private void btnBack_Click(object sender, EventArgs e)
        {
            new SignupForm().Show();
            this.Close();
        }

        private void btnVerify_Click(object sender, EventArgs e)
        {
            cmd = new SqlCommand(
       "SELECT TOP 1 VerificationCode FROM Users WHERE Email='"
         + userEmail + "' ORDER BY Id DESC",con
    );

            try
            {
                con.Open();
                object result = cmd.ExecuteScalar();
                con.Close();

                if (result == null)
                {
                    MessageBox.Show("User not found");
                    return;
                }

                string dbCode = result.ToString().Trim();
                string userCode = txtCode.Text.Trim();

                if (userCode == dbCode)
                {
                    cmd = new SqlCommand(
                        "UPDATE Users SET IsVerified = 1 WHERE Email='" + userEmail + "'",
                        con
                    );
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();

                    MessageBox.Show("Account verified successfully");
                    new LoginForm().Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Wrong verification code");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                con.Close();
            }
        }
    }
}