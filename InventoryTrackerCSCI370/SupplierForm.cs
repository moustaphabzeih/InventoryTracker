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
    public partial class SupplierForm : Form
    {
        public SupplierForm()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection("Data Source = .\\SQLEXPRESS; Initial Catalog = InventoryTrackerDB; Integrated Security = True");
        SqlCommand cmd;
        SqlDataReader reader;



        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvSuppliers.CurrentRow == null)
            {
                MessageBox.Show("Select a supplier to edit");
                return;
            }

            int id = Convert.ToInt32(dgvSuppliers.CurrentRow.Cells["Id"].Value);

            cmd = new SqlCommand();
            cmd.Connection = con;

            cmd.CommandText =
                "UPDATE Suppliers SET " +
                "SupplierName='" + txtSupplierName.Text + "', " +
                "Phone='" + txtPhone.Text + "', " +
                "Email='" + txtEmail.Text + "' " +
                "WHERE Id=" + id;

            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Supplier updated successfully");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error updating supplier: " + ex.Message);
            }
            finally
            {
                con.Close();
            }

            LoadSuppliers();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvSuppliers.CurrentRow == null)
            {
                MessageBox.Show("Select a supplier to delete");
                return;
            }

            int id = Convert.ToInt32(dgvSuppliers.CurrentRow.Cells["Id"].Value);

            cmd = new SqlCommand();
            cmd.CommandText = "DELETE FROM Suppliers WHERE Id=" + id;
            cmd.Connection = con;

            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Supplier deleted successfully");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Cannot delete this supplier because products are linked to it.\nPlease delete or reassign the products first.");
            }
            finally
            {
                con.Close();
            }

            LoadSuppliers();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            
    cmd = new SqlCommand();
    cmd.Connection = con;

    cmd.CommandText =
        "INSERT INTO Suppliers VALUES ('" +
        txtSupplierName.Text + "','" +
        txtPhone.Text + "','" +
        txtEmail.Text + "')";

    try
    {
        con.Open();
        cmd.ExecuteNonQuery();
        MessageBox.Show("Supplier added successfully");
    }
    catch (SqlException ex)
    {
        MessageBox.Show(ex.Message);
    }
    finally
    {
        con.Close();
    }
    LoadSuppliers();
}

        private void dgvSuppliers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           if (e.RowIndex >= 0)
        {
        txtSupplierName.Text = dgvSuppliers.Rows[e.RowIndex].Cells["SupplierName"].Value.ToString();
        txtPhone.Text = dgvSuppliers.Rows[e.RowIndex].Cells["Phone"].Value.ToString();
        txtEmail.Text = dgvSuppliers.Rows[e.RowIndex].Cells["Email"].Value.ToString();
        }
}
        void LoadSuppliers()
        {
            cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "SELECT * FROM Suppliers";

            try
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvSuppliers.DataSource = dt;
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void SupplierForm_Load(object sender, EventArgs e)
        {
            LoadSuppliers();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }


        }

        }
    
