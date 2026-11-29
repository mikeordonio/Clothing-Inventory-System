using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CosmeticsClothingInventorySystem
{
    public partial class CategoryForm : Form
    {
        MySqlConnection con = new MySqlConnection(@"datasource=localhost;port=3306;username=root;password=;database=cosmeticsclothingsystem;");
        MySqlCommand cm = new MySqlCommand();
        MySqlDataReader dr;
        public CategoryForm()
        {
            InitializeComponent();
            LoadCategory();
        }
        public void LoadCategory()
        {
            int i = 0;
            dgvCategory.Rows.Clear();
            cm = new MySqlCommand("SELECT * FROM tbCategory", con);
            con.Open();
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                i++;
                dgvCategory.Rows.Add(i, dr[0].ToString(), dr[1].ToString());
            }
            dr.Close();
            con.Close();
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to add new Category?", "Add Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                CategoryAddForm category = new CategoryAddForm();
                category.ShowDialog();
                LoadCategory();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to update this Category?", "Update Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    // Ensure a row is selected
                    if (dgvCategory.SelectedRows.Count > 0)
                    {
                        // Get the first selected row
                        DataGridViewRow selectedRow = dgvCategory.SelectedRows[0];

                        // Pass data to the edit form
                        CategoryEditForm editCatForm = new CategoryEditForm();
                        editCatForm.txtCatName.Text = selectedRow.Cells["Categoryname"].Value.ToString();
                        editCatForm.lblCatId.Text = selectedRow.Cells["CategoryID"].Value.ToString();
                        // Show the form and reload the data after editing
                        editCatForm.ShowDialog();
                        LoadCategory();
                    }
                    else
                    {
                        MessageBox.Show("Please select a category from the list.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Edit Category", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCategory.CurrentCell != null)
            {
                int selectedRowIndex = dgvCategory.CurrentCell.RowIndex;
                DataGridViewRow selectedRow = dgvCategory.Rows[selectedRowIndex];

                string cat = selectedRow.Cells["CategoryID"].Value.ToString();

                if (MessageBox.Show("Are you sure you want to delete this category?", "Delete Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    con.Open();
                    string query = "DELETE FROM tbCategory WHERE categoryid = @catid";
                    MySqlCommand command = new MySqlCommand(query, con);
                    command.Parameters.AddWithValue("@catid", cat);
                    command.ExecuteNonQuery();


                    dgvCategory.Rows.Remove(selectedRow);
                    MessageBox.Show("Record has been successfully deleted!");
                    con.Close();
                }
            }
            else
            {
                MessageBox.Show("Please select a row to delete.", "No Row Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            LoadCategory();
        }
    }
}
