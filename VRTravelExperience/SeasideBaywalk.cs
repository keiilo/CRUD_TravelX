using CefSharp.WinForms;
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
    public partial class SeasideBaywalk : Form
    {
        public SeasideBaywalk()
        {
            InitializeComponent();
            var browser = new ChromiumWebBrowser("https://maps.app.goo.gl/GqmiqZkK2Gye8F3R6")
            {
                Dock = DockStyle.Fill
            };


            theTent.Controls.Add(browser);
        }

        private void SeasideBaywalk_Load(object sender, EventArgs e)
        {

        }

        private void search_TextChanged(object sender, EventArgs e)
        {
            Map MainMap = new Map();
            MainMap.Show();
            this.Hide();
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

        private void theTent_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
