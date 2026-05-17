using System;
using System.Collections.Generic;
using System.Linq;
using BusinessLogic;

namespace DSW03A1.Presentation
{
    internal class PresentationLayer
    {
        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                if (!Sessions.IsloggedIn)
                {
                    Console.Clear();
                    Console.WriteLine("=============Login =============");
                    Console.Write("Email: ");
                    string email = Console.ReadLine();
                    Console.Write("Password: ");
                    string password = Console.ReadLine();

                    string msg = BusinessLogicLayer.Authenticate(email, password);

                    if(msg == "Login successful")
                    {
                        Sessions.Login();
                        Console.WriteLine("\n" + msg);
                        Console.WriteLine($"Welcome, {User.Name}!");
                        Console.WriteLine("\nPress any key to continue...");
                        Console.ReadKey();
                    }
                    else
                    {
                        Console.WriteLine("\n" + msg);
                        Console.WriteLine("\nPress any key to try again...");
                        Console.ReadKey();
                    }
                    continue;
                }

                if(Sessions.IsloggedIn && User.Role == "Student")
                {
                    Console.Clear();
                    Console.WriteLine($"Welcome, {User.Name} ({User.Role})!");
                    Console.WriteLine();
                    Console.WriteLine("1.View My Cases");
                    Console.WriteLine("2.Create New Case");
                    Console.WriteLine("3.Logout");
                    Console.Write("choose: ");
                    string choice = Console.ReadLine();

                    switch(choice)
                    {
                        case "1":
                            Console.WriteLine("======Your Cases=======");
                            List<string> cases = BusinessLogicLayer.GetStudentCases();

                            if(cases.Count == 0)
                            {
                                Console.WriteLine("No cases found.");
                            }
                            else
                            {
                                foreach(string c in cases)
                                {
                                    string[] parts = c.Split(',');
                                    Console.WriteLine($"Case ID: {parts[0]}, Student Email: {parts[1]}, Issue Type: {parts[2]}, Status: {parts[3]}");
                                }
                            }
                            Console.WriteLine("\nPress any key to continue...");
                            Console.ReadKey();
                            break;

                        case "2":
                            Console.Write("Enter your issue type: ");
                            string issueType = Console.ReadLine();

                            if (string.IsNullOrWhiteSpace(issueType))
                            {
                                Console.WriteLine("\nIssue type cannot be empty.");
                            }
                            else
                            {
                                bool caseCreated = BusinessLogicLayer.CreateCase(issueType);
                                if (caseCreated)
                                {
                                    Console.WriteLine("\nCase created successfully!");
                                }
                                else
                                {
                                    Console.WriteLine("\nFailed to create case.");
                                }
                            }
                            Console.WriteLine("\nPress any key to continue...");
                            Console.ReadKey();
                            break;
                        case "3":
                            Sessions.Logout();
                            Console.WriteLine("\nLogged out successfully.");
                            Console.WriteLine("Press any key to continue...");
                            Console.ReadKey();
                            break;
                        default:
                            Console.WriteLine("\nInvalid option. Please try again.");
                            Console.WriteLine("Press any key to continue...");
                            Console.ReadKey();
                            break;
                    }

                }

                if(Sessions.IsloggedIn && User.Role == "Administrator")
                {
                    Console.Clear();
                    Console.WriteLine($"Welcome, {User.Name} ({User.Role})!");
                    Console.WriteLine();
                    Console.WriteLine("1. View All Cases");
                    Console.WriteLine("2. Close Case");
                    Console.WriteLine("3. Delete Case");
                    Console.WriteLine("4. Logout");
                    Console.Write("\nChoose an option: ");
                    string choice = Console.ReadLine();

                    switch(choice)
                    {
                        case "1":
                            Console.WriteLine("========All Cases =======");
                            List<string> cases = BusinessLogicLayer.GetAllCases();
                            if(cases.Count == 0)
                            {
                                Console.WriteLine("No cases found.");
                            }
                            else
                            {
                                foreach(string c in cases)
                                {
                                    string [] parts = c.Split(',');
                                    Console.WriteLine($"Case ID: {parts[0]}, Student Email: {parts[1]}, Issue Type: {parts[2]}, Status: {parts[3]}");
                                }
                            }
                            Console.WriteLine("\nPress any key to continue...");
                            Console.ReadKey();
                            break;
                        case "2":
                            Console.Write("Enter case ID to close: ");
                            string caseIdToClose = Console.ReadLine();

                            if (string.IsNullOrWhiteSpace(caseIdToClose))
                            {
                                Console.WriteLine("\nCase ID cannot be empty.");
                            }
                            else
                            {
                                bool caseClosed = BusinessLogicLayer.CloseCase(caseIdToClose);
                                if (caseClosed)
                                {
                                    Console.WriteLine("\nCase closed successfully!");
                                }
                                else
                                {
                                    Console.WriteLine("\nFailed to close case. Case ID not found.");
                                }
                            }
                            Console.WriteLine("\nPress any key to continue...");
                            Console.ReadKey();
                            break;
                        case "3":
                            Console.Write("Enter case ID to delete: ");
                            string caseIdToDelete = Console.ReadLine();

                            if (string.IsNullOrWhiteSpace(caseIdToDelete))
                            {
                                Console.WriteLine("\nCase ID cannot be empty.");
                            }
                            else
                            {
                                bool caseDeleted = BusinessLogicLayer.DeleteCases(caseIdToDelete);
                                if (caseDeleted)
                                {
                                    Console.WriteLine("\nCase deleted successfully!");
                                }
                                else
                                {
                                    Console.WriteLine("\nFailed to delete case. Case ID not found.");
                                }
                            }
                            Console.WriteLine("\nPress any key to continue...");
                            Console.ReadKey();
                            break;

                        case "4":
                            Sessions.Logout();
                            Console.WriteLine("\nLogged out successfully.");
                            Console.WriteLine("Press any key to continue...");
                            Console.ReadKey();
                            break;
                        default:
                            Console.WriteLine("\nInvalid option. Please try again.");
                            Console.WriteLine("Press any key to continue...");
                            Console.ReadKey();
                            break;
                    }
                }

             




            }
        }
    }
}