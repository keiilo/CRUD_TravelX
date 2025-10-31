using CefSharp.WinForms;
using CefSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VRTravelExperience
{
    public partial class RicoHaws : Form
    {
        private ChromiumWebBrowser browser;
        public RicoHaws()
        {
            InitializeComponent();
            browser = new ChromiumWebBrowser("https://maps.app.goo.gl/1CMJ5d9PnryDZh3t8")
            {
                Dock = DockStyle.Fill
            };

            gunaPanel1.Controls.Add(browser);
            browser.BringToFront();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Form1 form1= new Form1 (); form1.Show(); this.Hide();
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2(); form2.Show(); this.Hide();
        }

        private void gunaPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2ShadowPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
