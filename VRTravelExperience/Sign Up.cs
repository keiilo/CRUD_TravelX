using Google.Protobuf.WellKnownTypes;
using Microsoft.VisualBasic.ApplicationServices;
using MySql.Data.MySqlClient;
using Mysqlx;
using Mysqlx.Crud;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using static Org.BouncyCastle.Crypto.Engines.SM2Engine;


namespace VRTravelExperience
{
    public partial class Sign_Up : Form
    {
        string connectionString = "server=localhost;database=vr_travel;uid=root;pwd=082005;"; ///database connection


        public Sign_Up()
        {
            InitializeComponent();
        }

        private void Signup_Click(object sender, EventArgs e)
        {
            string fullName = fullname.Text.Trim();
            string Email = email.Text.Trim();
            string Password = password.Text.Trim();

            if (string.IsNullOrEmpty(fullName))
            {
                MessageBox.Show("Please enter your full name.", "TravelX", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                fullname.Focus();
                return;
            }

            if (string.IsNullOrEmpty(Email))
            {
                MessageBox.Show("Please enter your email address.", "TravelX", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Regex.IsMatch(Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Please enter a valid email address.", "TravelX", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(Password))
            {
                MessageBox.Show("Please create a password.", "TravelX", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (Password.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters long.", "TravelX", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!terms.Checked)
            {
                MessageBox.Show("You must agree to the Terms and Conditions.", "TravelX", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query = "INSERT INTO users (fullname, email, password) VALUES (@fullname, @email, @password)";
                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@fullname", fullName);
                    cmd.Parameters.AddWithValue("@email", Email);
                    cmd.Parameters.AddWithValue("@password", Password);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Account created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ClearFields();

                    Login login = new Login();
                    login.Show();
                    this.Hide();
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }

        }

           
        private void ClearFields()
        {
            fullname.Clear();
            email.Clear();
            password.Clear();
            terms.Checked = false;
        }

        private void Login_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void eyepic_MouseUp(object sender, MouseEventArgs e)
        {
            password.UseSystemPasswordChar = true;
        }

        private void eyepic_MouseDown(object sender, MouseEventArgs e)
        {
            password.UseSystemPasswordChar = false;
        }

        private void fullname_Enter(object sender, EventArgs e)
        {
            if (fullname.Text == "Enter fullname")
            {
                fullname.Text = "";
                fullname.ForeColor = Color.Black;
            }
        }

        private void fullname_Leave(object sender, EventArgs e)
        {
            if (fullname.Text == "")
            {
                fullname.Text = "Enter fullname";
                fullname.ForeColor = Color.Gray;
            } 
        }

        private void email_Enter(object sender, EventArgs e)
        {
            if (email.Text == "Enter email")
            {
                email.Text = "";
                email.ForeColor = Color.Black;
            }
        }

        private void email_Leave(object sender, EventArgs e)
        {
            if (email.Text == "Enter email")
            {
                email.Text = "";
                email.ForeColor = Color.Black;
            }
        }

        private void password_Enter(object sender, EventArgs e)
        {
            if (password.Text == "******")
            {
                password.Text = "";
                password.ForeColor = Color.Black;
            }
        }

        private void password_Leave(object sender, EventArgs e)
        {
            if (password.Text == "******")
            {
                password.Text = "";
                password.ForeColor = Color.Black;
            }
        }

        private void password_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
