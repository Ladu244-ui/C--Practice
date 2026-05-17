using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DSW03A1.BusinessLogic;

namespace DSW03A1.Presentation
{
    internal class PresentationLayer
    {
        static void Main(string[] args)
        {
            while (true)
            {
                ShowLoginScreen();

                if (!BusinessLogicLayer.CaseService.IsLoggedIn())
                {
                    continue;
                }

                if (BusinessLogicLayer.CaseService.GetCurrentRole() == "Student")
                {
                    ShowStudentMenu();
                }
                else if (BusinessLogicLayer.CaseService.GetCurrentRole() == "Administrator")
                {
                    ShowAdminMenu();
                }
            }
        }

        static void ShowLoginScreen()
        {
            while (!BusinessLogicLayer.CaseService.IsLoggedIn())
            {
                Console.Clear();
                Console.WriteLine("============= Login =============");
                Console.Write("Email: ");
                string email = Console.ReadLine();

                Console.Write("Password: ");
                string password = Console.ReadLine();

                bool success = BusinessLogicLayer.CaseService.Login(email, password);

                if (!success)
                {
                    Console.WriteLine();
                    Console.WriteLine("Invalid email or password.");
                    Console.WriteLine("Press any key to try again...");
                    Console.ReadKey();
                }
            }
        }

        static void ShowStudentMenu()
        {
            bool stayInMenu = true;

            while (stayInMenu && BusinessLogicLayer.CaseService.IsLoggedIn())
            {
                Console.Clear();
                Console.WriteLine("Welcome, " + BusinessLogicLayer.CaseService.GetCurrentName() + " (" + BusinessLogicLayer.CaseService.GetCurrentRole() + ")");
                Console.WriteLine();
                Console.WriteLine("1. View My Cases");
                Console.WriteLine("2. Create Case");
                Console.WriteLine("3. Logout");
                Console.Write("Choose: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ViewMyCases();
                        break;

                    case "2":
                        CreateCase();
                        break;

                    case "3":
                        BusinessLogicLayer.CaseService.Logout();
                        stayInMenu = false;
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        Pause();
                        break;
                }
            }
        }

        static void ShowAdminMenu()
        {
            bool stayInMenu = true;

            while (stayInMenu && BusinessLogicLayer.CaseService.IsLoggedIn())
            {
                Console.Clear();
                Console.WriteLine("Welcome, " + BusinessLogicLayer.CaseService.GetCurrentName() + " (" + BusinessLogicLayer.CaseService.GetCurrentRole() + ")");
                Console.WriteLine();
                Console.WriteLine("1. View All Cases");
                Console.WriteLine("2. Close Case");
                Console.WriteLine("3. Delete Case");
                Console.WriteLine("4. Logout");
                Console.Write("Choose: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ViewAllCases();
                        break;

                    case "2":
                        CloseCase();
                        break;

                    case "3":
                        DeleteCase();
                        break;

                    case "4":
                        BusinessLogicLayer.CaseService.Logout();
                        stayInMenu = false;
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        Pause();
                        break;
                }
            }
        }

        static void ViewMyCases()
        {
            Console.Clear();
            Console.WriteLine("========= My Cases =========");
            List<string[]> myCases = BusinessLogicLayer.CaseService.GetStudentCases(BusinessLogicLayer.CaseService.GetCurrentEmail());

            if (myCases.Count == 0)
            {
                Console.WriteLine("No cases found.");
            }
            else
            {
                for (int i = 0; i < myCases.Count; i++)
                {
                    Console.WriteLine(myCases[i][0] + " | " + myCases[i][2] + " | " + myCases[i][3]);
                }
            }

            Pause();
        }

        static void CreateCase()
        {
            Console.Clear();
            Console.WriteLine("Welcome, " + BusinessLogicLayer.CaseService.GetCurrentName() + " (" + BusinessLogicLayer.CaseService.GetCurrentRole() + ")");
            Console.WriteLine();
            Console.Write("Enter issue type: ");
            string issueType = Console.ReadLine();

            string message = BusinessLogicLayer.CaseService.CreateCase(issueType);

            Console.WriteLine();
            Console.WriteLine(message);
            Pause();
        }

        static void ViewAllCases()
        {
            Console.Clear();
            Console.WriteLine("Welcome, " + BusinessLogicLayer.CaseService.GetCurrentName() + " (" + BusinessLogicLayer.CaseService.GetCurrentRole() + ")");
            Console.WriteLine();
            Console.WriteLine("========= All Cases =========");

            List<string[]> allCases = BusinessLogicLayer.CaseService.GetValidCases();

            if (allCases.Count == 0)
            {
                Console.WriteLine("No valid cases found.");
            }
            else
            {
                for (int i = 0; i < allCases.Count; i++)
                {
                    Console.WriteLine(allCases[i][0] + " | " + allCases[i][2] + " | " + allCases[i][3]);
                }
            }

            Console.WriteLine();
            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
        }

        static void CloseCase()
        {
            Console.Clear();
            Console.WriteLine("Welcome, " + BusinessLogicLayer.CaseService.GetCurrentName() + " (" + BusinessLogicLayer.CaseService.GetCurrentRole() + ")");
            Console.WriteLine();
            Console.Write("Enter Case ID to close: ");
            string caseId = Console.ReadLine();

            string message = BusinessLogicLayer.CaseService.CloseCase(caseId);

            Console.WriteLine();
            Console.WriteLine(message);
            Pause();
        }

        static void DeleteCase()
        {
            Console.Clear();
            Console.WriteLine("Welcome, " + BusinessLogicLayer.CaseService.GetCurrentName() + " (" + BusinessLogicLayer.CaseService.GetCurrentRole() + ")");
            Console.WriteLine();
            Console.Write("Enter Case ID to delete: ");
            string caseId = Console.ReadLine();

            string message = BusinessLogicLayer.CaseService.DeleteCase(caseId);

            Console.WriteLine();
            Console.WriteLine(message);
            Pause();
        }

        static void Pause()
        {
            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }
}

