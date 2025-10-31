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
 
    public partial class AnilaoEcoPark : Form
    {
        private ChromiumWebBrowser browser;
        public AnilaoEcoPark()
        {
            InitializeComponent();

            browser = new ChromiumWebBrowser("https://maps.app.goo.gl/xY5QcmJyQiHgbmXFA")
            {
                Dock = DockStyle.Fill
            };

            gunaPanel1.Controls.Add(browser);
            browser.BringToFront();

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1(); form1.Show(); this.Hide();
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2(); form2.Show(); this.Hide();
        }
    }
}
