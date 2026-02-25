using Movie_Ticket_Booking_System.Enam;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Movie_Ticket_Booking_System
{
    internal class Ticket
    {

        public string MovieName;
        public TeckitType Type;
        public LocationChar Seat;
        private double Price;
        public Ticket(String movieName, TeckitType type, LocationChar seat, double price)
        {
            MovieName = movieName;
            Type = type;
            Seat = seat;
            Price = price;

        }
        public Ticket(string movieName)
    : this(movieName, TeckitType.Standard, new LocationChar('A', 1), 50)
        {

        }

        public double CalcTotal(double taxPercent)
        {
            double total = Price + (Price * taxPercent / 100);
            return total;
        }

        public void ApplyDiscount(ref double discountAmount)
        {
            if (discountAmount > 0 && discountAmount <= Price)
            {
                Price -= discountAmount;
                discountAmount = 0;
            }
        }

        public void PrintTicket()
        {
            Console.WriteLine("\n----- Ticket Info -----");
            Console.WriteLine($"Movie: {MovieName}");
            Console.WriteLine($"Type: {Type}");
            Console.WriteLine($"Seat: {Seat.Row}{Seat.Number}");
            Console.WriteLine($"Price: {Price}");
        }
    }
}
