using Google.Protobuf.WellKnownTypes;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VRTravelExperience
{
    public partial class BookingTable : Form
    {
        string connectionString = "server=localhost;uid=root;pwd=082005;database=vr_travel;"; //connection for database

       
        public BookingTable()
        {
            InitializeComponent();
            
           
        }

        public void AddBooking(string date, string destination, string duration, string tripType)
        {
            dgvbook.Rows.Add(date, destination, duration, tripType);
        }

       
        private void SaveBooking(string travelDate, string destination, string duration, string priceRange, string tripType)
        {
            
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Booking (travel_date, destination, duration, price_range, trip_type)
                         VALUES (@travel_date, @destination, @duration, @price_range, @trip_type)";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@travel_date", travelDate);
                    cmd.Parameters.AddWithValue("@destination", destination);
                    cmd.Parameters.AddWithValue("@duration", duration);
                    cmd.Parameters.AddWithValue("@price_range", priceRange);
                    cmd.Parameters.AddWithValue("@trip_type", tripType);
                    cmd.ExecuteNonQuery();

                   
                }
            }
        }




        private void guna2Button9_Click(object sender, EventArgs e)
        {
            new Booking().Show();
            this.Hide();
        }

        private void guna2Button8_Click(object sender, EventArgs e)
        {
            new Form1().Show();
            this.Hide();
        }

        private void back_Click(object sender, EventArgs e)
        {
            new Booking().Show();
            this.Hide();
        }

        private void delete_Click(object sender, EventArgs e)
        {

            if (dgvbook.CurrentRow == null)
            {
                MessageBox.Show("Please select a row to delete.",
                    "No Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string id = dgvbook.CurrentRow.Cells[0].Value.ToString();

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete this row?\nThis will also delete it from the database.",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
               
                string connectionString = "server=localhost;uid=root;pwd=082005;database=vr_travel;";

                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    try
                    {
                        con.Open();
                        string query = "DELETE FROM bookings WHERE id = id"; 

                        MySqlCommand cmd = new MySqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@id", id);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                          
                            dgvbook.Rows.RemoveAt(dgvbook.CurrentRow.Index);

                            MessageBox.Show("Record deleted successfully.",
                                "Deleted",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Delete failed. Record not found in database.",
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Database Error: " + ex.Message);
                    }
                }
            }
        }
            

        private void Updatebtn_Click(object sender, EventArgs e)
        {
          
            if (dgvbook.CurrentRow == null)
            {
                MessageBox.Show("Please select a row to update.",
                    "No Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // Validate that the user edited something
            if (!dgvbook.IsCurrentRowDirty)
            {
                MessageBox.Show("No changes detected in the selected row.",
                    "No Update",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            // End edit mode and commit updates to DataGridView
            dgvbook.EndEdit();

            MessageBox.Show("Row updated successfully!",
                "Updated",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void dgvbook_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void BookingTable_Load(object sender, EventArgs e)
        {

        }
    }
}
