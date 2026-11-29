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

namespace CosmeticsClothingInventorySystem
{
    public partial class DashboardForm : Form
    {
        MySqlConnection con = new MySqlConnection(@"datasource=localhost;port=3306;username=root;password=;database=cosmeticsclothingsystem;");
        MySqlCommand cm = new MySqlCommand();
        public DashboardForm()
        {
            InitializeComponent();
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                cm.Connection = con;
                cm.CommandText = @"
                    SELECT 
                        (SELECT COUNT(*) FROM userinfo) AS TotalUsers,
                        (SELECT COUNT(*) FROM tbProducts) AS TotalProducts,
                        (SELECT IFNULL(SUM(PQty), 0) FROM tbProducts) AS TotalQty;
                ";
                using (MySqlDataReader dr = cm.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        int totalUsers = dr.GetInt32("TotalUsers");
                        int totalProducts = dr.GetInt32("TotalProducts");
                        decimal totalQty = dr.GetDecimal("TotalQty");

                        lblUsers.Text = totalUsers.ToString();
                        lblProd.Text = totalProducts.ToString();
                        lblQty.Text = totalQty.ToString();
                    }
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
