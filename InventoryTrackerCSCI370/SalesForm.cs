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
    public partial class SalesForm : Form
    {
        public SalesForm()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection("Data Source = .\\SQLEXPRESS; Initial Catalog = InventoryTrackerDB; Integrated Security = True");
        SqlCommand cmd;
        SqlDataReader reader;





        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbProducts.SelectedIndex == -1)
            {
                MessageBox.Show("Select a product");
                return;
            }

            int soldQty;
            if (!int.TryParse(txtQuantitySold.Text, out soldQty) || soldQty <= 0)
            {
                MessageBox.Show("Enter a valid quantity");
                return;
            }

            ComboBoxItem product = (ComboBoxItem)cmbProducts.SelectedItem;

            int availableQty = 0;
            int reorderLevel = 0;

            cmd = new SqlCommand(
                "SELECT Quantity, ReorderLevel FROM Products WHERE Id=" + product.Value,
                con
            );

            con.Open();
            SqlDataReader r = cmd.ExecuteReader();
            if (r.Read())
            {
                availableQty = Convert.ToInt32(r["Quantity"]);
                reorderLevel = Convert.ToInt32(r["ReorderLevel"]);
            }
            r.Close();
            con.Close();

            if (soldQty > availableQty)
            {
                MessageBox.Show("Not enough stock available");
                return;
            }

            cmd = new SqlCommand(
                "INSERT INTO Sales (ProductId, QuantitySold, SaleDate) VALUES (" +
                product.Value + "," +
                soldQty + ", GETDATE())",
                con
            );

            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch
            {
                con.Close();
                return;
            }

            cmd = new SqlCommand(
                "UPDATE Products SET Quantity = Quantity - " + soldQty +
                " WHERE Id = " + product.Value,
                con
            );

            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Sale saved successfully");
            }
            catch
            {
                con.Close();
                return;
            }

            if (availableQty - soldQty <= reorderLevel)
            {
                MessageBox.Show("Low stock alert for this product!");
            }

            LoadSales();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void SalesForm_Load(object sender, EventArgs e)
        {
            dgvSales.Columns.Clear();

            dgvSales.Columns.Add("Id", "Id");
            dgvSales.Columns.Add("ProductName", "Product");
            dgvSales.Columns.Add("QuantitySold", "Quantity Sold");
            dgvSales.Columns.Add("SaleDate", "Sale Date");

            dgvSales.AllowUserToAddRows = false;

            LoadProducts();
            LoadSales();
        }

        void LoadProducts()
        {
            cmbProducts.Items.Clear();

            cmd = new SqlCommand("SELECT Id, Name FROM Products", con);

            try
            {
                con.Open();
                reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    cmbProducts.Items.Add(
                        new ComboBoxItem(
                            reader["Name"].ToString(),
                            reader["Id"].ToString()
                        )
                    );
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }
        void LoadSales()
        {
            dgvSales.Rows.Clear();

            cmd = new SqlCommand(
                "SELECT s.Id, p.Name, s.QuantitySold, s.SaleDate " +
                "FROM Sales s INNER JOIN Products p ON s.ProductId = p.Id",
                con
            );

            try
            {
                con.Open();
                reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    dgvSales.Rows.Add(
                        reader["Id"],
                        reader["Name"],
                        reader["QuantitySold"],
                        reader["SaleDate"]
                    );
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }
        class ComboBoxItem
        {
            public string Text { get; set; }
            public string Value { get; set; }

            public ComboBoxItem(string text, string value)
            {
                Text = text;
                Value = value;
            }

            public override string ToString()
            {
                return Text;
            }
        }


    }

}
