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
    public partial class UsersForm : Form
    {
        MySqlConnection con = new MySqlConnection(@"datasource=localhost;port=3306;username=root;password=;database=cosmeticsclothingsystem;");
        MySqlCommand cm = new MySqlCommand();
        MySqlDataReader dr;
        public UsersForm()
        {
            InitializeComponent();
            LoadUser();
        }

        public void LoadUser()
        {
            int i = 0;
            dgvUser.Rows.Clear();
            cm = new MySqlCommand("SELECT * FROM userinfo", con);
            con.Open();
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                string password = "userpassword";
                i++;
                dgvUser.Rows.Add(i, dr[0].ToString(), dr[1].ToString(), dr[2].ToString(),password, dr[4].ToString(),dr[5].ToString());
            }
            dr.Close();
            con.Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
           UserAddForm userModule = new UserAddForm();
            userModule.ShowDialog();
            LoadUser();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to update this User?", "Update Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    // Ensure a row is selected
                    if (dgvUser.SelectedRows.Count > 0)
                    {
                        // Get the first selected row
                        DataGridViewRow selectedRow = dgvUser.SelectedRows[0];

                        // Pass data to the edit form
                        UserEditForm editUserForm = new UserEditForm();
                        editUserForm.txtUserName.Text = selectedRow.Cells["username"].Value.ToString();
                        editUserForm.txtFullName.Text = selectedRow.Cells["fullname"].Value.ToString();
                        editUserForm.txtPass.Text = selectedRow.Cells["password"].Value.ToString();
                        editUserForm.txtPhone.Text = selectedRow.Cells["phonenumber"].Value.ToString();
                        editUserForm.lblUserId.Text = selectedRow.Cells["ID"].Value.ToString();

                        // Show the form and reload the data after editing
                        editUserForm.ShowDialog();
                        LoadUser();
                    }
                    else
                    {
                        MessageBox.Show("Please select a user from the list.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Edit User", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvUser.CurrentCell != null)
            {
                int selectedRowIndex = dgvUser.CurrentCell.RowIndex;
                DataGridViewRow selectedRow = dgvUser.Rows[selectedRowIndex];

                string username = selectedRow.Cells["Username"].Value.ToString();

                if (MessageBox.Show("Are you sure you want to delete this user?", "Delete Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    con.Open();
                    string query = "DELETE FROM userinfo WHERE Username = @Username";
                    MySqlCommand command = new MySqlCommand(query, con);
                    command.Parameters.AddWithValue("@Username", username);
                    command.ExecuteNonQuery();


                    dgvUser.Rows.Remove(selectedRow);
                    MessageBox.Show("Record has been successfully deleted!");
                    con.Close();
                }
            }
            else
            {
                MessageBox.Show("Please select a row to delete.", "No Row Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            LoadUser();
        }
    }
}
