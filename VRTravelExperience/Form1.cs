using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VRTravelExperience.Services;
using MySql.Data.MySqlClient;

namespace VRTravelExperience
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent(); 
        }
        private void experience_Click(object sender, EventArgs e) 
        {
            Form3 form3 = new Form3();
            form3.Show();
            this.Hide();
        }

        private void map_Click(object sender, EventArgs e) 
        {
            Map form4 = new Map();
            form4.Show();
            this.Hide();
        }

        private void gunaButton1_Click(object sender, EventArgs e) 
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }


        private void guna2Button9_Click(object sender, EventArgs e) 
        {
            Application.Exit();
        }

        private void Minimize_Click(object sender, EventArgs e) 
        {
            this.WindowState = FormWindowState.Minimized;

        }

        private void Maximize_Click(object sender, EventArgs e) 
        {
            if (this.WindowState == FormWindowState.Maximized)
            {
                this.WindowState = FormWindowState.Normal;
            }
            else
            {
                this.WindowState = FormWindowState.Maximized;
            }
        }

        private void booking_Click(object sender, EventArgs e)
        {
            Booking booking = new Booking(); booking.Show(); this.Hide(); 
        }

        private void gunaTextBox1_TextChanged(object sender, EventArgs e) 
        {
            Map MainMap = new Map();
            MainMap.Show();
            this.Hide();
        }

        private void Help_Click(object sender, EventArgs e) 
        {
            string helpText = " VR Travel Experience System!\n\n" +
                "Welcome! This system allows users to:\n\n" +
                "✔️ Search for travel destinations using a search bar\n" +
                "✔️ Select a destination from a list\n" +
                "✔️ Choose the trip duration and date using a calendar\n" +
                "✔️ Select the trip type (Solo, Duo, Group, Family, Others)\n" +
                "✔️ View a detailed booking receipt\n\n" +
                "💡 Features:\n" +
                "- Can travel using 360 degree map feature (if enabled)\n" +
                "- Easy-to-use form interface\n\n" +
                "🛠 Built with: C# and Windows Forms\n" +
                "📅 Created: 2025\n\n" +
                "For assistance, contact the developers.";

            MessageBox.Show(helpText, "About / Help", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void booking_Click_1(object sender, EventArgs e)
        {
            Booking booking = new Booking(); booking.Show(); this.Hide(); 
        }

        private void logbtn_Click(object sender, EventArgs e)
        {
            VRJourney vRJourney = new VRJourney(); vRJourney.Show(); this.Hide();
        }

        private void destination_Click_1(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }

        private void experience_Click_1(object sender, EventArgs e)
        {
            Form3 form3 = new Form3(); form3.Show(); this.Hide(); 
        }

        private void map_Click_1(object sender, EventArgs e)
        {
            Map form4 = new Map(); form4.Show(); this.Hide();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Signupbtn_Click(object sender, EventArgs e)
        {
            Sign_Up sign_Up = new Sign_Up(); sign_Up.Show(); this.Hide();
        }

        private void Loginbtn_Click(object sender, EventArgs e)
        {
            Login login = new Login(); login.Show(); this.Hide();
        }
    }
}
