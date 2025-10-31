using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VRTravelExperience
{
    internal class Book
    {
        public string Destination { get; set; }
        public DateTime TravelDate { get; set; }
        public string TripType { get; set; }
        public int NumberOfPeople { get; set; }
    
    public Book(string destination, DateTime travelDate, string tripType, int numberOfPeople)
        {
            Destination = destination;
            TravelDate = travelDate;
            TripType = tripType;
            NumberOfPeople = numberOfPeople;
        }

        
        public string GetBookingSummary()
        {
            return $"Destination: {Destination}\n" +
                   $"Date: {TravelDate.ToShortDateString()}\n" +
                   $"Trip Type: {TripType}\n" +
                   $"People: {NumberOfPeople}";
        }
    }
}
