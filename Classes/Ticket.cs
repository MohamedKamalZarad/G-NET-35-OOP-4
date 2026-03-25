using Assignment_01_OOP.enums;
using Assignment_01_OOP.structs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Assignment_01_OOP.Classes
{
    internal class Ticket
    {
        //Member fields
        #region Member fields
        private double price;
        private string movieName;
        private ticketType ticketType;
        private seatLocation seat;
        public double disountAmount;
        private double taxPercent;
        #endregion
        
        //Constructors
        #region Constructors
        public Ticket(string movieName, double price)
        {
            this.price = price;
            this.movieName = movieName;
  

            ticketCounter++;
            TicketId = ticketCounter;
        }

        public Ticket(string movieName) : this(movieName, 50)
        {

        }
        #endregion
        #region a. Create public properties for each field with the following validation rules:


        //Properties
        #region Properties
        //MovieName Property
        public string MovieName
        {
            get { return movieName; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    movieName = value;
                }
                
            }
        }
        //Type Property

        //Seat Property

        //Price Property
        public double Price{
        get { return price; } set { if(value>0) price = value; }
        }
        #endregion
        //b.Add property `PriceAfterTax` that returns the price with 14% tax included(calculated, not stored).
        #region b.Add property `PriceAfterTax` that returns the price with 14% tax included(calculated, not stored).

        //PriceAfterTax Property
        public double PriceAfterTax
        {
            get { return price * (14 /100) ; }

        }
        #endregion
        #endregion
        #region static field
        //  2. Add a static field and a static method to the Ticket class:
         //a. Add a ’ticketCounter’ field that starts at 0.

        static public int ticketCounter = 0;
        //TicketId property
        //b.Add a ‘TicketId’ property.
        //Each ticket gets a unique ID automatically when
        //created(increment `ticketCounter` in the constructor
        //and assign it to the ID).
        public int TicketId
        {
            get;
            set;
        }

        #endregion
        //Methods
        #region Methods
        public double CalcTotal(double taxPercent)
        {
            this.taxPercent = taxPercent;
            return price + (price * taxPercent / 100);
        }
        
        public bool ApplyDiscount(double discountAmount )
        {
     
            if (disountAmount > 0 && disountAmount <= price)
            {
                price -= disountAmount;
                disountAmount = 0;
                return true;
            }
            else
            {
                return false;
            }
        }
        //d. Override ToString() to return the ticket info.
        public override string ToString()
        {

            //Console.WriteLine("===== Ticket Info =====");
            //Console.WriteLine($"Movie : {movieName}");
            //Console.WriteLine($"Type : {ticketType}");
            //Console.WriteLine($"Seat : {seat}");
            //Console.WriteLine($"Price : {price:F}");
            //Console.WriteLine($"Total (14% tax) : {CalcTotal(14):F}");

            //Console.WriteLine();

            double beforeDiscount = disountAmount;

            ApplyDiscount(disountAmount);

            ////     Console.WriteLine("===== After Discount =====");
            ////Console.WriteLine($"Discount Before : {beforeDiscount:F}");
            ////Console.WriteLine($"Discount After : {disountAmount:F}");
            //Console.Write($"Found : Ticket #{TicketId} ");
            //Console.Write($"Movie : {movieName} | ");
            //Console.Write($"Type : {ticketType} | ");
            //Console.Write($"Seat : {seat} | ");
            //Console.Write($"Price : {price:F} | ");
            //Console.Write($"After tax ({14}% tax) : {CalcTotal(14):F} | ");
            string tikectInfo = $"Found : Ticket #{TicketId} Movie : {MovieName}  | Price : {Price:F} | After tax ({14}% tax) : {CalcTotal(14):F} | ";
            return tikectInfo;
        }
        //c.Add a ‘GetTotalTicketsSold()’  method that returns the current value of `ticketCounter`.
       static public int GetTotalTicketsSold()
        {
            return ticketCounter; 
        }
        //Virtual method
        public virtual void PrintTicket()
        {
            Console.WriteLine($"Ticket #{TicketId} | Movie Name {MovieName} | Price : {Price} | Price After Tax : {PriceAfterTax}");
        }
        //Overloaded method
        //version 1
        public void SetPrice(decimal newPrice)
        {
            Price = (double)newPrice;
        }
        //version 2
        public void SetPrice(decimal newPrice, decimal multiplier)
        {
            Price = (double)newPrice * (double)multiplier;
        }
        #endregion

    }
}
