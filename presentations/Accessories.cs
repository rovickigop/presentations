using Microsoft.VisualBasic.Logging;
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

namespace presentations
{
    public partial class Accessories : Form
    {
        public Accessories()
        {
            InitializeComponent();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Accessories form = new Accessories();
            form.Show();
            this.Hide();
        }
        private void btlogout_Click(object sender, EventArgs e)
        {
            string message = "Do you want to logout?";
            string title = "Close window";
            MessageBoxButtons button = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show(message, title, button);
            if (result == DialogResult.Yes)
            {
                Dashboard form = new Dashboard();
                form.Show();
                this.Close();
            }
            else
            {

            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            Products form = new Products();
            form.Show();
            this.Hide();
        }
        private void btnRefreshAccessories_Click(object sender, EventArgs e)
        {
            using MySqlConnection sqlcon = new MySqlConnection("Server=localhost;Database=bikeinventorysystem;Uid=username;Password=password123;");
            sqlcon.Open();
            string query = "SELECT * FROM accessories";
            using MySqlCommand cmd = new MySqlCommand(query, sqlcon);
            MySqlDataAdapter itemsda = new MySqlDataAdapter(cmd);
            DataTable itemdt = new DataTable();
            itemsda.Fill(itemdt);
            DataGridAccessories.DataSource = itemdt;

            this.DataGridAccessories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void exitbtn_Click(object sender, EventArgs e)
        {
            string message = "Do you want to EXIT the program?";
            string title = "Close window";
            MessageBoxButtons button = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show(message, title, button);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
            else
            {

            }
        }

        private void exitbtn_Click_1(object sender, EventArgs e)
        {
            string message = "Do you want to EXIT the program?";
            string title = "Close window";
            MessageBoxButtons button = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show(message, title, button);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
            else
            {

            }

        }

        private void btnRefreshAccessories_Click_1(object sender, EventArgs e)
        {
            using MySqlConnection sqlcon = new MySqlConnection("Server=localhost;Database=bikeinventorysystem;Uid=username;Password=password123;");
            sqlcon.Open();
            string query = "SELECT * FROM accessories";
            using MySqlCommand cmd = new MySqlCommand(query, sqlcon);
            MySqlDataAdapter itemsda = new MySqlDataAdapter(cmd);
            DataTable itemdt = new DataTable();
            itemsda.Fill(itemdt);
            DataGridAccessories.DataSource = itemdt;

            this.DataGridAccessories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            Dashboard form = new Dashboard();
            form.Show();
            this.Close();

        }

        private void button6_Click(object sender, EventArgs e)
        {
            Products form = new Products();
            form.Show();
            this.Hide();

        }
    }
}
