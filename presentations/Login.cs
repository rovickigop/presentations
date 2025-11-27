using Microsoft.VisualBasic.ApplicationServices;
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
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            MySqlConnection sqlcon = new MySqlConnection("Server=localhost;Database=bikeinventorysystem;Uid=username;Password=password123;");
            sqlcon.Open();

            string query = "SELECT COUNT(*) FROM accounts WHERE Email=@Email AND Password=@Password";
            MySqlCommand cmd = new MySqlCommand(query, sqlcon);

            cmd.Parameters.AddWithValue("@Email", TBuser.Text);
            cmd.Parameters.AddWithValue("@Password", TBpass.Text);

            int count = Convert.ToInt32(cmd.ExecuteScalar());
            sqlcon.Close();

            if (count > 0)
            {
                MessageBox.Show("Login Successful!");
                Dashboard form = new Dashboard();
                form.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid email or password!");
            }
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
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
