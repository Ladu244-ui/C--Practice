using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HotelSystem.BusinessLogic;

namespace HotelSystem.Presentation
{
    public class PresentationLayer
    {
        static void Main(string[] args)
        {
            bool status = true;
            while (status)
            {

                Console.WriteLine("Reservation Statistics");
                Console.WriteLine("=================================");
                Console.WriteLine("1.Create New Reservation");
                Console.WriteLine("2.View All Reservations");
                Console.WriteLine("3.Exit");
                Console.WriteLine("=================================");
                Console.Write("Enter your option: ");
                string option = Console.ReadLine();

                if (option == "1")
                {
                    Console.Write("Enter guest's first name: ");
                    string firstName = Console.ReadLine();
                    Console.Write("Enter guest's last name: ");
                    string lastName = Console.ReadLine();
                    Console.Write("Enter hotel branch code: ");
                    string branchCode = Console.ReadLine();
                    Console.Write("Enter room type: ");
                    string roomType = Console.ReadLine();
                    Console.Write("Enter check-in-date: ");
                    string date = Console.ReadLine();
                    string message =BusinessLogicLayer.GenerateReservationCode(firstName, lastName, branchCode, roomType,date);
                    Console.WriteLine(message);




                }
                else if (option == "2")
                {
                    List<string> reservationRecord = BusinessLogicLayer.GetAllReservationRecords();
                    foreach (var record in reservationRecord)
                    {
                        Console.WriteLine(record);
                    }
                }
                else if (option == "3")
                {
                    status = false;
                    break;

                }
                else
                {
                    Console.WriteLine("invalid input");
                }

            }
        }
    }
}
