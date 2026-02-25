using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Movie_Ticket_Booking_System
{
    public struct LocationChar
    {

        public char Row;
        public int Number;

        public LocationChar(char row,int number)
        {
         Row = row;
            Number = number;
        }

    }
}
