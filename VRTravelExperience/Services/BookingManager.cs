using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VRTravelExperience.Services
{
    internal class BookingManager
    {
        private List<Booking> bookings;

        public BookingManager()
        {
            bookings = new List<Booking>();
        }

        public void AddBooking(Booking booking)
        {
            bookings.Add(booking);
        }

        public List<Booking> GetBookings()
        {
            return bookings;
        }

        public void ClearBookings()
        {
            bookings.Clear();
        }

    }
}

