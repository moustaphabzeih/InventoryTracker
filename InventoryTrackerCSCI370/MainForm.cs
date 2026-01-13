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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection("Data Source = .\\SQLEXPRESS; Initial Catalog = InventoryTrackerDB; Integrated Security = True"); SqlCommand cmd; SqlDataReader reader;
       

        private void button3_Click(object sender, EventArgs e)
        {
            new SalesForm().Show();
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            new ProductForm().Show();
        }

        private void btnSuppliers_Click(object sender, EventArgs e)
        {
            new SupplierForm().Show();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            new LoginForm().Show();
            this.Close();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

       
    }
}
