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
using System.Drawing;


namespace InventoryTrackerCSCI370
{
    public partial class ProductForm : Form
    {
        public ProductForm()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection("Data Source = .\\SQLEXPRESS; Initial Catalog = InventoryTrackerDB; Integrated Security = True");
        SqlCommand cmd;
        SqlDataReader reader;

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null)
            {
                MessageBox.Show("Select a product to edit");
                return;
            }

            int id = Convert.ToInt32(dgvProducts.CurrentRow.Cells["Id"].Value);
            ComboBoxItem supplier = (ComboBoxItem)cmbSuppliers.SelectedItem;

            cmd = new SqlCommand();
            cmd.Connection = con;

            cmd.CommandText =
                "UPDATE Products SET " +
                "Name='" + txtProductName.Text + "', " +
                "SupplierId=" + supplier.Value + ", " +
                "Price=" + txtPrice.Text + ", " +
                "Quantity=" + txtQuantity.Text + ", " +
                "ReorderLevel=" + txtReorderLevel.Text +
                " WHERE Id=" + id;

            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Product updated successfully");
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
            LoadProducts(); 

        }

        

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbSuppliers.SelectedIndex == -1)
            {
                MessageBox.Show("Select a supplier");
                return;
            }

            ComboBoxItem supplier = (ComboBoxItem)cmbSuppliers.SelectedItem;

            cmd = new SqlCommand();
            cmd.Connection = con;

            cmd.CommandText =
                "INSERT INTO Products VALUES ('" +
                txtProductName.Text + "'," +
                supplier.Value + "," +
                txtPrice.Text + "," +
                txtQuantity.Text + "," +
                txtReorderLevel.Text + ")";

            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Product added successfully");
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }

            LoadProducts(); 
            
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null)
            {
                MessageBox.Show("Select a product to delete");
                return;
            }

            int id = Convert.ToInt32(dgvProducts.CurrentRow.Cells["Id"].Value);

            cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "DELETE FROM Products WHERE Id=" + id;

            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Product deleted successfully");
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }

            LoadProducts();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ProductForm_Load(object sender, EventArgs e)
        {
            LoadSuppliers();

            dgvProducts.Columns.Clear();

            dgvProducts.Columns.Add("Id", "Id");
            dgvProducts.Columns.Add("Name", "Product Name");
            dgvProducts.Columns.Add("SupplierName", "Supplier");
            dgvProducts.Columns.Add("Price", "Price");
            dgvProducts.Columns.Add("Quantity", "Quantity");
            dgvProducts.Columns.Add("ReorderLevel", "Reorder Level");

            dgvProducts.AllowUserToAddRows = false;

            LoadProducts(); 


        }
        void LoadSuppliers()
        {
            cmbSuppliers.Items.Clear();

            cmd = new SqlCommand("SELECT Id, SupplierName FROM Suppliers", con);

            try
            {
                con.Open();
                reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    cmbSuppliers.Items.Add(
                        new ComboBoxItem(
                            reader["SupplierName"].ToString(),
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
        void LoadProducts()
        {
            dgvProducts.Rows.Clear();

            cmd = new SqlCommand(
                "SELECT p.Id, p.Name, s.SupplierName, p.Price, p.Quantity, p.ReorderLevel " +
                "FROM Products p INNER JOIN Suppliers s ON p.SupplierId = s.Id",
                con
            );

            try
            {
                con.Open();
                reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    dgvProducts.Rows.Add(
                        reader["Id"],
                        reader["Name"],
                        reader["SupplierName"],
                        reader["Price"],
                        reader["Quantity"],
                        reader["ReorderLevel"]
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
            bool lowFound = false;
            string lowList = "";

            foreach (DataGridViewRow row in dgvProducts.Rows)
            {
                int qty = Convert.ToInt32(row.Cells["Quantity"].Value);
                int reorder = Convert.ToInt32(row.Cells["ReorderLevel"].Value);

                if (qty <= reorder)
                {
                    lowFound = true;
                    lowList += row.Cells["Name"].Value.ToString() + " (Qty: " + qty + ")\n";
                }
            }

            if (lowFound)
            {
                MessageBox.Show("Low stock alert!\n\n" + lowList);
            }
            foreach (DataGridViewRow row in dgvProducts.Rows)
            {
                int qty = Convert.ToInt32(row.Cells["Quantity"].Value);
                int reorder = Convert.ToInt32(row.Cells["ReorderLevel"].Value);

                if (qty <= reorder)
                {
                    row.DefaultCellStyle.BackColor = Color.LightCoral;
                }
            }


        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvProducts.CurrentRow == null) return;

            txtProductName.Text = dgvProducts.CurrentRow.Cells["Name"].Value.ToString();
            txtPrice.Text = dgvProducts.CurrentRow.Cells["Price"].Value.ToString();
            txtQuantity.Text = dgvProducts.CurrentRow.Cells["Quantity"].Value.ToString();
            txtReorderLevel.Text = dgvProducts.CurrentRow.Cells["ReorderLevel"].Value.ToString();

            string supplierName = dgvProducts.CurrentRow.Cells["SupplierName"].Value.ToString();

            foreach (ComboBoxItem item in cmbSuppliers.Items)
            {
                if (item.Text == supplierName)
                {
                    cmbSuppliers.SelectedItem = item;
                    break;
                }
            }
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

