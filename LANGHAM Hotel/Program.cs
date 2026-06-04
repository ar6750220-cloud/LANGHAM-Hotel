/*
* Project Name: LANGHAM Hotel Management System
* Author Name: Arun Rana
* Date: 2026
* Application Purpose:
* Hotel Room Management System
*/

using System;
using System.IO;

namespace Assessment2Task2
{
    // Room Class
    public class Room
    {
        public int RoomNo { get; set; }
        public bool IsAllocated { get; set; }
    }

    // Customer Class
    public class Customer
    {
        public int CustomerNo { get; set; }
        public string CustomerName { get; set; }
    }

    // Room Allocation Class
    public class RoomAllocation
    {
        public int AllocatedRoomNo { get; set; }
        public Customer AllocatedCustomer { get; set; }
    }

    class Program
    {
        public static Room[] listOfRooms = new Room[100];
        public static RoomAllocation[] listOfRoomAllocations = new RoomAllocation[100];

        public static string filePath;

        static void Main(string[] args)
        {
            string folderPath =
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            filePath = Path.Combine(folderPath, "HotelManagement.txt");

            char ans;

            do
            {
                Console.Clear();

                Console.WriteLine("=======================================");
                Console.WriteLine(" LANGHAM HOTEL MANAGEMENT SYSTEM");
                Console.WriteLine("=======================================");
                Console.WriteLine("1. Add Rooms");
                Console.WriteLine("2. Display Rooms");
                Console.WriteLine("3. Allocate Rooms");
                Console.WriteLine("4. De-Allocate Rooms");
                Console.WriteLine("5. Display Room Allocation Details");
                Console.WriteLine("6. Billing");
                Console.WriteLine("7. Save Room Allocations To File");
                Console.WriteLine("8. Show Room Allocations From File");
                Console.WriteLine("9. Backup Room Allocation File");
                Console.WriteLine("0. Exit");
                Console.WriteLine("=======================================");

                Console.Write("Enter Your Choice Number Here: ");

                int choice;

                try
                {
                    choice = Convert.ToInt32(Console.ReadLine());

                    switch (choice)
                    {
                        case 1:
                            Console.WriteLine("Add Rooms Function");
                            break;

                        case 2:
                            Console.WriteLine("Display Rooms Function");
                            break;

                        case 3:
                            Console.WriteLine("Allocate Room Function");
                            break;

                        case 4:
                            Console.WriteLine("De-Allocate Room Function");
                            break;

                        case 5:
                            Console.WriteLine("Display Room Allocation Details Function");
                            break;

                        case 6:
                            Console.WriteLine("Billing Feature is Under Construction and will be added soon...!!!");
                            break;

                        case 7:
                            Console.WriteLine("Save Room Allocation To File Function");
                            break;

                        case 8:
                            Console.WriteLine("Show Room Allocation From File Function");
                            break;

                        case 9:
                            Console.WriteLine("Backup File Function");
                            break;

                        case 0:
                            Console.WriteLine("Thank You For Using LANGHAM Hotel Management System");
                            return;

                        default:
                            Console.WriteLine("Invalid Choice");
                            break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Please enter numbers only.");
                }

                Console.Write("\nWould You Like To Continue (Y/N): ");
                ans = Convert.ToChar(Console.ReadLine());

            } while (ans == 'Y' || ans == 'y');
        }
    }
}