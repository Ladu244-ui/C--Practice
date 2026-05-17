using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DSW.BusinessLogic;


namespace DSW.Presentation
{
    internal class Presentationui
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your first name:");
            string firstName = Console.ReadLine();

            Console.WriteLine("Enter your last name:");
            string lastName = Console.ReadLine();

            Console.WriteLine("Enter your employment type e.g (1) for academic sport (2) AdministrativeStaff:");
            string choice = Console.ReadLine();

            string message = DSW.BusinessLogic.BusinessLogicAcess.createEmail(firstName, lastName, choice);
            Console.WriteLine(message);

            Console.WriteLine("\n--- Email List ---");
            DisplayEmailList();

            Console.ReadKey();
        }

        private static void DisplayEmailList()
        {
            List<string> list = DSW.BusinessLogic.BusinessLogicAcess.GetEmailList();

            foreach (string email in list)
            {
                Console.WriteLine(email);
            }
        }
    }
}
