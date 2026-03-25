using Assignment_01_OOP.Classes;
using Assignment_01_OOP.Classes.Childs;
using Assignment_01_OOP.enums;
using Assignment_01_OOP.structs;
using Assignment_01_OOP.utilities;
using System;
using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.IO;
using System.Reflection;
using System.Runtime.Intrinsics.X86;
using System.Security.AccessControl;
using System.Security.Claims;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Assignment_01_OOP
{
    internal class Program
    {
      
        static void Main(string[] args)
        {
            #region Part 01 : Theoretical Questions
            #region Q1 : What is the difference between static binding and dynamic binding? When does each one happen?
            //Static Binding
            //Binding happens at compile time.
            //When the compiler can determine exactly which method to call before the program runs.
            //Dynamic Binding
            //Binding happens at runtime.
            //When the method to be called depends on the object type at runtime, not the reference type.

            #endregion
            #region Q2:What is the difference between method overloading and method overriding?
            //Method Overloading
            //Multiple methods with the same name but different parameters (type, number, or order) in the same class.
            //happen At compile time  (Static Binding)
            //Method Overriding
            //A method in a child class provides a new implementation for a method already defined in the parent class.
            //happen At runtime (Dynamic Binding)

            #endregion
            #region Q3 : What keywords are used for Method Overriding? What does each one mean ?
            //virtual
            //Used in the parent class to indicate that a method can be overridden in a child class.
            //override
            //Used in the child class to indicate that a method is overriding a virtual method from the parent class.
            #endregion
            #endregion
            #region Part 02 : Practical (Extending the Movie Ticket Booking System)
            Console.WriteLine("===== Cinema Opened =====");
            Cinema cinema = new Cinema();

           cinema.OpenCinema();
            Ticket t1 = new StandardTicket("Avatar", 100, "A5");
            Ticket t2 = new VIPTicket("Avengers", 200, true);
            Ticket t3 = new IMAXTicket("Batman", 150, true);

            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);
            Console.WriteLine("===== SetPrice Test =====");
            t1.SetPrice(150);
            decimal newPrice = (decimal)t1.Price;
            Console.WriteLine($"Setting price directly: {newPrice}");
            t1.SetPrice(100m, 1.5m);
            newPrice = (decimal)t1.Price;
            Console.WriteLine($"Setting price with a decimal multiplier: {newPrice}");




            Console.WriteLine("===== All Tickets =====");
            cinema.PrintAllTickets();
            Console.WriteLine("===== Process Single Ticket =====");
            Cinema.ProcessTicket(t2);
            Console.WriteLine("===== Cinema Closed =====");
            cinema.CloseCinema();


            #endregion
        }
    }
}
