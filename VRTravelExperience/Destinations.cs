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
    public partial class Destinations : Form
    {
      
        public Destinations()
        {
            InitializeComponent();
        }

        private void search_TextChanged(object sender, EventArgs e)
        {
            Map MainMap = new Map();
            MainMap.Show();
            this.Hide();
        }

        private void Vr1_Click(object sender, EventArgs e)
        {
            Mapang mapang = new Mapang();
            mapang.Show();
            this.Hide();
        }

        private void gunaButton1_Click(object sender, EventArgs e)
        {
            AnilaoEcoPark anilaoEcoPark = new AnilaoEcoPark(); anilaoEcoPark.Show(); this.Hide();
        }


        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1(); form1.Show(); this.Hide();
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2(); form2.Show(); this.Hide();
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3(); form3.Show(); this.Hide();
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            Map form4 = new Map(); form4.Show(); this.Hide();
        }
    }
}
