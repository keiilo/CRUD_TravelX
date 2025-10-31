using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;

namespace VRTravelExperience.Services
{
    public partial class VRJourney : Form
    {

        private string connectionstring = @"Data Source = .\Booking.db;Version=3";
        public VRJourney()
        {
            InitializeComponent();
            InitializeForm();
            load();

        }
        private void InitializeForm()
        {
            // Sample destinations
            cbmDestination.Items.AddRange(new string[] {
           
        });

            // Sample durations
            cbmDuration.Items.AddRange(new string[] {
            "1 day", "2 days", "3 days", "1 week", "2 weeks"
        });

         // Set up DataGridView columns
            dgvJourney.ColumnCount = 4;
            dgvJourney.Columns[0].Name = "Date";
            dgvJourney.Columns[1].Name = "Destination";
            dgvJourney.Columns[2].Name = "Duration";
            dgvJourney.Columns[3].Name = "Mood";
        }

  


        private void ClearInputs()
        {
            cbmDestination.SelectedIndex = -1;
            cbmDuration.SelectedIndex = -1;
            calm.Checked = relaxed.Checked = amazed.Checked = excited.Checked = tired.Checked = false;
        }

        private void gunaButton1_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvJourney.SelectedRows.Count > 0)
                {
                    foreach (DataGridViewRow row in dgvJourney.SelectedRows)
                    {
                        if (!row.IsNewRow)
                        {
                            dgvJourney.Rows.Remove(row);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Please select a row to delete.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while deleting: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }



        private void Insert(List<string> tripTypes)
        {
            using (SQLiteConnection con = new SQLiteConnection(connectionstring))
            {
                con.Open();
                string insert = "insert into VrStudents (Date,cbmDestination,cbmDuration,datepicker,mood,notes) values (@Date,@cbmDestination,@cbmDuration,@datepicker,@mood,@notes)";
                using (SQLiteCommand cmd = new SQLiteCommand(insert, con))
                {
                    cmd.Parameters.AddWithValue("Date", cbmDestination.Text);
                    cmd.Parameters.AddWithValue("cbmDestination", cbmDuration.Text);
                    cmd.Parameters.AddWithValue("cbmDuration", datepicker.Text);
                    cmd.Parameters.AddWithValue("datepicker", cbmDestination.Text);
                    cmd.Parameters.AddWithValue("mood", string.Join(", ", tripTypes));
                    cmd.Parameters.AddWithValue("notes", string.Join(", ", tripTypes));

                    cmd.ExecuteNonQuery();
             }
            }
        }




        private void load()
        {
            dgvJourney.Rows.Clear();

            using (SQLiteConnection con = new SQLiteConnection(connectionstring))
            {
                con.Open();
                string load = "select * from VrStudents";
                using (SQLiteCommand cmd = new SQLiteCommand(load, con))
                {
                    SQLiteDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        dgvJourney.Rows.Add(reader["Date"], reader["cbmDestination"], reader["cbmDuration"], reader["datepicker"], reader["mood"], reader["notes"]);
                    }
                }
            }
        }







        private void savebtn_Click(object sender, EventArgs e)
        {
            if (cbmDestination.SelectedItem == null || cbmDuration.SelectedItem == null)
            {
                MessageBox.Show("Please select destination and duration.");
                return;
            }

            List<string> moods = new List<string>();

            if (calm.Checked) moods.Add("Calm");
            if (relaxed.Checked) moods.Add("Relaxed");
            if (amazed.Checked) moods.Add("Amazed");
            if (excited.Checked) moods.Add("Excited");
            if (tired.Checked) moods.Add("Tired");

            Insert(moods);
            load();

            ClearInputs();
        }

        private void home_Click(object sender, EventArgs e)
        {
             Form1 form1 = new Form1();  form1.Show(); this.Hide();
        }

        private void destinationbtn_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }

        private void experiencebtn_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
            this.Hide();
        }

        private void mapbtn_Click(object sender, EventArgs e)
        {
            Map form4 = new Map();
            form4.Show();
            this.Hide();
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void guna2Button3_Click(object sender, EventArgs e)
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



        private void Search_TextChanged(object sender, EventArgs e)
        {
            string searchTerm = Search.Text.Trim().ToLower();

            // Clear existing rows before reloading the filtered ones
            dgvJourney.Rows.Clear();

            using (SQLiteConnection con = new SQLiteConnection(connectionstring))
            {
                con.Open();
                string query = "SELECT * FROM VrStudents WHERE " +
                               "LOWER(cbmDestination) LIKE @search OR " +
                               "LOWER(cbmDuration) LIKE @search OR " +
                               "LOWER(datepicker) LIKE @search OR " +
                               "LOWER(mood) LIKE @search OR " +
                               "LOWER(notes) LIKE @search";

                using (SQLiteCommand cmd = new SQLiteCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@search", "%" + searchTerm + "%");

                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            dgvJourney.Rows.Add(
                                reader["datepicker"],
                                reader["cbmDestination"],
                                reader["cbmDuration"],
                                reader["mood"]
                            );
                        }
                    }
                }
            }
        }
    }
    
}
