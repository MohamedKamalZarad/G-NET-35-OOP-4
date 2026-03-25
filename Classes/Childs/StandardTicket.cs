using Assignment_01_OOP.enums;
using Assignment_01_OOP.structs;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_01_OOP.Classes.Childs
{
    internal class StandardTicket : Ticket
    {
        // fields
        #region Fields
        string seat = "";
        #endregion
        //Constructors
        #region Constructors
        public StandardTicket(string movieName, double price, string seat) : base(movieName, price)
        {
            this.seat = seat;

        }
        #endregion
        //Properties
        #region Properties
        public string Seat
        {
            get { return seat; }
            set
            {
                seat = value;
            }
        }

        #endregion

        //Overwrite toString()
        #region MyRegion
        public override string ToString()
        {



            double beforeDiscount = disountAmount;

            ApplyDiscount(disountAmount);


            string tikectInfo = $"Found : Ticket #{TicketId} Movie : {MovieName}  | Price : {Price:F} | After tax ({14}% tax) : {CalcTotal(14):F} | Seat : {Seat}";
            return tikectInfo;
        }
        #endregion
        //OverRidden Methods
        public override void PrintTicket()
        {
            Console.WriteLine($"TicketId : {TicketId} | Movie Name {MovieName} | Price : {Price} | Price After Tax : {PriceAfterTax} | Seat Number : {Seat}");
        }
    }
}
