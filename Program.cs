using System;
using System.ComponentModel.Design;

namespace Dimapelis_booking
{
    class Booking
    {
        public string CustomerName { get; set; }
        public string ContactNumber { get; set; }
        public DateTime BookingDate { get; set; }
        public string BookingType { get; set; }
        public int NumberOfPersons { get; set; }
        public double TotalAmount { get; set; }
    }
    class BookingSystem
    {
        static List<Booking> bookingHistory = new List<Booking>();
        static void main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("==== BOOKING SYSTEM ====");
                Console.WriteLine("1. Add Booking");
                Console.WriteLine("2. View Booking History");
                Console.WriteLine("3. Exit");
                Console.WriteLine("Choose Option");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddBooking();
                        break;
                    case "2":
                        ViewHistory();
                        break;
                    case "3":
                        return ();
                    default:
                        Console.WriteLine("Invalid Choice!");
                        Pause();
                        break;

                }
            }
        }
        static void AddBooking()
        {
            Console.Clear();
            Console.WriteLine("=== ADD BOOKING ===");

            string name;
            do
            {
                Console.WriteLine("Enter Customer Name: ");
                name = Console.ReadLine();
            }
            while (string.IsNullOrEmptyWhiteSpace(name));

            string contact;
            do
            {
                Console.WriteLine("Enter your Contact Number: ");
                contact = Console.ReadLine();
            }
            while (!long.TryParse(contact, out_));

            DateTime bookingDate;
            while (true)
            {
                Console.Write("Enter Booking Date (MM/DD/YYYY): ");
                if (DateTime.TryParse(Console.ReadLine(), out bookingDate))
                    break;
                Console.WriteLine("Invalid Date Format!");
            }

            string type;
            do
            {
                Console.WriteLine("Enter Booking Type (room/event/ticket): ");
                type = Console.ReadLine();
            }
            while (stringIsNullOrWhiteSpace(type));

            int persons;
            while (true)
            {
                Console.Write("Enter Number of persons: ");
                if (int.TryParse(Console.ReadLine(), out persons) && persons > 0)
                    break;
                Console.WriteLine("Invalid Number! Enter positive number only");
            }
            double pricePerPerson = 500;
            double total = persons * pricePerPerson;

            Booking newBooking = new Booking
            {
                CustomerName = name,
                ContactNumber = contact,
                BookingDate = bookingDate,
                NumberOfPersons = persons,
                TotalAmount = total
            };
            bookingHistory.Add(new Booking);

            Console.WriteLine("Booking Successfully Added! Enjoy your Flight!");
            Pause();
        }
        static void ViewHistory()
        {
            Console.Clear();
            Console.WriteLine("=== BOOKING HISTORY ===");

            if (BookingHistory Count == 0){
                Console.WriteLine("No bookings Yet");
            }
            else
            {
                int count = 1;
                foreach (var booking in bookingHistory)
                {
                    Console.WriteLine("Booking #(count++)");
                    Console.WriteLine("Name: " + booking.CustomerName");
                    Console.WriteLine("Contact: " + booking.ContactNumber);
                    Console.WriteLine("Date: " + booking.BookingDate.ToShortDateString);
                    Console.WriteLine("Type: " + booking.BookingType);
                    Console.WriteLine("Persons: " + booking.NumberOfPersons);
                    Console.WriteLine("Total: " + booking.TotalAmount);
                }
            }
            Pause();
        }
        static void Pause()
    }
    Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
        }

    }

