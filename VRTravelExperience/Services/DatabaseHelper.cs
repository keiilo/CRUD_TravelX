using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;


namespace VRTravelExperience.Services
{
    internal class DatabaseHelper
    {
        private static string dbPath = "bookings.db";
        private static string connectionString = $"Data Source={dbPath};Version=3;";

        public static void InitializeDatabase()
        {
            if (!File.Exists(dbPath))
            {
                SQLiteConnection.CreateFile(dbPath);
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    string table = @"CREATE TABLE Bookings (
                                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                        Destination TEXT,
                                        Duration TEXT,
                                        TripDate TEXT,
                                        TripTypes TEXT,
                                        BookingTime TEXT
                                     );";
                    SQLiteCommand cmd = new SQLiteCommand(table, conn);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void InsertBooking(string destination, string duration, DateTime tripDate, string tripTypes)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO Bookings (Destination, Duration, TripDate, TripTypes, BookingTime) VALUES (@destination, @duration, @tripDate, @tripTypes, @bookingTime)";
                SQLiteCommand cmd = new SQLiteCommand(query, conn);
                cmd.Parameters.AddWithValue("@destination", destination);
                cmd.Parameters.AddWithValue("@duration", duration);
                cmd.Parameters.AddWithValue("@tripDate", tripDate.ToShortDateString());
                cmd.Parameters.AddWithValue("@tripTypes", tripTypes);
                cmd.Parameters.AddWithValue("@bookingTime", DateTime.Now.ToString());

                cmd.ExecuteNonQuery();
            }
        }
    }
}
