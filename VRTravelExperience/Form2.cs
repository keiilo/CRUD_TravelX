using CefSharp;
using CefSharp.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VRTravelExperience
{
    public partial class Form2 : Form
    {
        
        public Form2()
        {
            InitializeComponent();
        }

        private void Home_Click(object sender, EventArgs e)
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
            Form3 form3 = new Form3();
            form3.Show();
            this.Hide();
        }

        private void Vr1_Click(object sender, EventArgs e)
        {
           
        }

        private void search_TextChanged(object sender, EventArgs e)
        {
            Map MainMap = new Map();
            MainMap.Show();
            this.Hide();
        }

        private void Vrtwo_Click(object sender, EventArgs e)
        {
            GabuteroFarm gabuteroFarm = new GabuteroFarm();
            gabuteroFarm.Show();
            this.Hide();
        }

        private void Vr3_Click(object sender, EventArgs e)
        {
            LisapBridge lisapBridge = new LisapBridge();
            lisapBridge.Show();
            this.Hide();
        }

        private void V34_Click(object sender, EventArgs e)
        {
            SeasideBaywalk seasideBaywalk = new SeasideBaywalk();
            seasideBaywalk.Show();
            this.Hide();
        }

        private void Home_Click_1(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }
        private void guna2Button6_Click(object sender, EventArgs e)
        {
            Destinations destinations = new Destinations(); destinations.Show(); this.Hide();   
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
