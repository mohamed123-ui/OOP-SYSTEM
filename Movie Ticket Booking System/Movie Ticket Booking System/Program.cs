using Movie_Ticket_Booking_System.Enam;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movie_Ticket_Booking_System
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.Write("Enter movie name: ");
            string movie = Console.ReadLine();

            Console.Write("Enter ticket type (0=Standard,1=VIP,2=IMAX): ");
            TeckitType type = (TeckitType)int.Parse(Console.ReadLine());

            Console.Write("Enter seat row: ");
            char row = char.Parse(Console.ReadLine());

            Console.Write("Enter seat number: ");
            int number = int.Parse(Console.ReadLine());

            Console.Write("Enter price: ");
            double price = double.Parse(Console.ReadLine());

            LocationChar Seat = new LocationChar();
            Ticket ticket = new Ticket(movie, type,  Seat , price);
            Console.Write("Enter discount: ");
            double discount = double.Parse(Console.ReadLine());

            ticket.ApplyDiscount(ref discount);

            Console.Write("Enter tax percent: ");
            double tax = double.Parse(Console.ReadLine());

            double total = ticket.CalcTotal(tax);

            ticket.PrintTicket();

            Console.WriteLine($"Total after tax: {total}");

        }
    }
}
