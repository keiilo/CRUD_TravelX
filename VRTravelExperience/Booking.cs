using Google.Protobuf.WellKnownTypes;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using VRTravelExperience.Services;



namespace VRTravelExperience
{
    public partial class Booking : Form
    {
        List<string> destination = new List<string> { "Anilao Eco Park", "Gabutero Organic Farm", "Lisap Bridge", "Orconuma Bridge", "Labasan Baywalk","Kuta Shrine"};
        BookingManager manager = new BookingManager();
        BookingTable bookingTableForm; 



        public Booking()
        {
            InitializeComponent();
        }

       

        private void search_TextChanged(object sender, EventArgs e)
        {
            Map MainMap = new Map();
            MainMap.Show();
            this.Hide();
        }

        private void guna2Button8_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
           
        }


        private void book_Click_1(object sender, EventArgs e)
        {
            string tripType = "";

            if (Solo.Checked) tripType = "Solo";
            else if (Duo.Checked) tripType = "Duo";
            else if (Family.Checked) tripType = "Family";
            else if (Group.Checked) tripType = "Group";
            else if (Others.Checked) tripType = "Others";

            string date = datepicker.Value.ToString("yyyy-MM-dd");
            string destination = Destination.SelectedItem?.ToString() ?? "";
            string duration = Duration.SelectedItem?.ToString() ?? "";

            MessageBox.Show("Booking Successfully!");

           
            if (bookingTableForm == null || bookingTableForm.IsDisposed)
            {
                bookingTableForm = new BookingTable();
            }
            bookingTableForm.AddBooking(date, destination, duration, tripType);
            bookingTableForm.Show();

           
            try
            {
                string connString = "server=localhost;database=vr_travel;uid=root;pwd=082005;";
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    string query = "INSERT INTO bookings (trip_date, destination, duration, trip_type) VALUES (@date, @destination, @duration, @tripType)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@date", date);
                        cmd.Parameters.AddWithValue("@destination", destination);
                        cmd.Parameters.AddWithValue("@duration", duration);
                        cmd.Parameters.AddWithValue("@tripType", tripType);

                        cmd.ExecuteNonQuery(); 
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }

        private void guna2Button7_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }

        private void guna2Button6_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
            this.Hide();
        }

        private void Duration_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
