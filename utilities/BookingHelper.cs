using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_01_OOP.utilities
{
    internal static class BookingHelper
    {
        //Staic fields
        #region Staic fields
        private static int counter = 0; 
        #endregion
        //Static methods
        #region Static methods
        public static double CalcGroupDiscount(int numberOfTickets, double pricePerTicket)
        {
                double totalPrice = numberOfTickets * pricePerTicket;
            if (numberOfTickets >=5)
            {
                return totalPrice - (totalPrice * (10 / 100));
            }
            else
            {
                return totalPrice;
            }
        }
        public static string GenerateBookingReference()
        {
            counter++;
            return $"BK-{counter}";
        }
        #endregion
    }
}
