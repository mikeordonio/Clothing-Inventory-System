using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Header;

namespace CosmeticsClothingInventorySystem
{
    public partial class ProductsForm : Form
    {
        MySqlConnection con = new MySqlConnection(@"datasource=localhost;port=3306;username=root;password=;database=cosmeticsclothingsystem;");
        MySqlCommand cm = new MySqlCommand();
        MySqlDataReader dr;
        public ProductsForm()
        {
            InitializeComponent();
            LoadProduct();
        }
        public void LoadProduct()
        {
            int i = 0;
            dgvProduct.Rows.Clear();
            cm = new MySqlCommand("SELECT * FROM tbproducts WHERE CONCAT(pid,pname, pdescription, pqty, pcategory) LIKE '%" + txtSearch.Text + "%'", con);
            con.Open();
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                i++;
                dgvProduct.Rows.Add(i, dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString());
            }
            dr.Close();
            con.Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadProduct();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ProductAddForm prodadd = new ProductAddForm();
            prodadd.ShowDialog();
            LoadProduct();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to update this Product?", "Update Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    // Ensure a row is selected
                    if (dgvProduct.SelectedRows.Count > 0)
                    {
                        // Get the first selected row
                        DataGridViewRow selectedRow = dgvProduct.SelectedRows[0];

                        // Pass data to the edit form
                        ProductEditForm editProdForm = new ProductEditForm();
                        editProdForm.txtPName.Text = selectedRow.Cells["pname"].Value.ToString();
                        editProdForm.txtPQty.Text = selectedRow.Cells["pqty"].Value.ToString();
                        editProdForm.txtPDes.Text = selectedRow.Cells["pdes"].Value.ToString();
                        editProdForm.comboCat.Text = selectedRow.Cells["pcat"].Value.ToString();
                        editProdForm.lblPid.Text = selectedRow.Cells["pid"].Value.ToString();
                        // Show the form and reload the data after editing
                        editProdForm.ShowDialog();
                        LoadProduct();
                    }
                    else
                    {
                        MessageBox.Show("Please select a Product from the list.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Edit Product", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            if (dgvProduct.CurrentCell != null)
            {
                int selectedRowIndex = dgvProduct.CurrentCell.RowIndex;
                DataGridViewRow selectedRow = dgvProduct.Rows[selectedRowIndex];

                string pid = selectedRow.Cells["pid"].Value.ToString();

                if (MessageBox.Show("Are you sure you want to delete this Product?", "Delete Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    con.Open();
                    string query = "DELETE FROM tbProducts WHERE pid = @pid";
                    MySqlCommand command = new MySqlCommand(query, con);
                    command.Parameters.AddWithValue("@pid", pid);
                    command.ExecuteNonQuery();

                    dgvProduct.Rows.Remove(selectedRow);
                    MessageBox.Show("Record has been successfully deleted!");
                    con.Close();
                }
            }
            else
            {
                MessageBox.Show("Please select a row to delete.", "No Row Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            LoadProduct();
        }
    }
}
