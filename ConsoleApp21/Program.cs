using System;

namespace OOP_Assignment
{
    #region Q1
    // Difference between class and struct

    struct MyStruct
    {
        public int X;

        public MyStruct(int x)
        {
            X = x;
        }
    }

    class MyClass
    {
        public int X;

        public MyClass(int x)
        {
            X = x;
        }
    }

    /*
    Struct:
    - Value type
    - Stored in stack
    - Copies value

    Class:
    - Reference type
    - Stored in heap
    - Passes reference
    */
    #endregion

    #region Q2
    // public vs private

    class Person
    {
        public string Name; // accessible anywhere

        private int Age; // only inside class

        public void SetAge(int age)
        {
            Age = age;
        }

        public int GetAge()
        {
            return Age;
        }
    }
    #endregion

    #region Q3
    /*
    Steps to create Class Library:

    1- File → New Project
    2- Choose Class Library
    3- Write your classes
    4- Build the project
    5- Go to another project
    6- Add Reference → select library
    7- Use classes normally
    */
    #endregion

    #region Q4
    /*
    Class Library:
    - Project that contains classes only (no Main)

    Why use it:
    - Reuse code
    - Organize project
    - Separate logic
    */
    #endregion

    #region Q5
    // Ticket types
    enum TicketType
    {
        Standard,
        VIP,
        IMAX
    }
    #endregion

    #region Q6
    struct Seat
    {
        public char Row;
        public int Number;

        public Seat(char row, int number)
        {
            Row = row;
            Number = number;
        }
    }
    #endregion

    #region Q7
    class Ticket
    {
        public string MovieName;
        public TicketType Type;
        public Seat Seat;
        private double Price;

        // Full constructor
        public Ticket(string movieName, TicketType type, Seat seat, double price)
        {
            Init(movieName, type, seat, price);
        }

        // Default constructor
        public Ticket(string movieName)
        {
            Init(movieName, TicketType.Standard, new Seat('A', 1), 50);
        }

        private void Init(string movieName, TicketType type, Seat seat, double price)
        {
            MovieName = movieName;
            Type = type;
            Seat = seat;
            Price = price;
        }

        public double CalcTotal(double taxPercent)
        {
            return Price + (Price * taxPercent / 100);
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
            Console.WriteLine("Movie: " + MovieName);
            Console.WriteLine("Type: " + Type);
            Console.WriteLine("Seat: " + Seat.Row + Seat.Number);
            Console.WriteLine("Price: " + Price);
        }
    }
    #endregion

    #region Q8
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Movie Name: ");
            string name = Console.ReadLine();

            Console.Write("Type (0=Standard,1=VIP,2=IMAX): ");
            TicketType type = (TicketType)int.Parse(Console.ReadLine());

            Console.Write("Seat Row: ");
            char row = char.Parse(Console.ReadLine());

            Console.Write("Seat Number: ");
            int number = int.Parse(Console.ReadLine());

            Console.Write("Price: ");
            double price = double.Parse(Console.ReadLine());

            Ticket ticket = new Ticket(name, type, new Seat(row, number), price);

            Console.Write("Discount: ");
            double discount = double.Parse(Console.ReadLine());
            ticket.ApplyDiscount(ref discount);

            Console.Write("Tax %: ");
            double tax = double.Parse(Console.ReadLine());

            double total = ticket.CalcTotal(tax);

            Console.WriteLine("\n--- Ticket ---");
            ticket.PrintTicket();
            Console.WriteLine("Total After Tax: " + total);
        }
    }
    #endregion
}
