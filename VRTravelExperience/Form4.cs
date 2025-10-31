using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CefSharp;
using CefSharp.WinForms;

namespace VRTravelExperience
{
    public partial class Map : Form
    {
        private ChromiumWebBrowser browser;
        public Map()
        {

           InitializeComponent();

            // Initialize browser first
            browser = new ChromiumWebBrowser("https://www.google.com/maps/place/Labasan,+Bongabong,+Oriental+Mindoro/@12.780372,121.4526322,5445m/data=!3m2!1e3!4b1!4m6!3m5!1s0x33bb50f468625285:0x1ac79c0408c3673f!8m2!3d12.7857962!4d121.4733666!16s%2Fg%2F11h1rpbb6?entry=ttu&g_ep=EgoyMDI1MDUyNy4wIKXMDSoASAFQAw%3D%3D")
            {
                Dock = DockStyle.Fill,
            };

            gunaPanel1.Controls.Add(browser);
            browser.BringToFront();

            // THEN bind the event handler — AFTER browser is ready
            search.TextChanged += search_TextChanged;
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
            this.Hide();
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            Map form4 = new Map();
            form4.Show();
            this.Hide();
        }

        private void gunaButton3_Click(object sender, EventArgs e)
        {
           
        }

        private void search_TextChanged(object sender, EventArgs e)
        {
            if (browser == null) return; // Optional safeguard

            string query = search.Text.Trim();

            if (!string.IsNullOrWhiteSpace(query))
            {
                string encodedQuery = Uri.EscapeDataString(query);
                browser.Load($"https://www.google.com/maps/search/{encodedQuery}");
            }
        }

        private void guna2Button6_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }

        private void gunaPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
