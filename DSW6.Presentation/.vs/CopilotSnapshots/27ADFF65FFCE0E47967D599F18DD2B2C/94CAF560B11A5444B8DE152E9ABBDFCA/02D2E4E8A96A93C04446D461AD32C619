
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DSW6.BusinessLogic;

namespace DSW6.Presentation
{
    internal class PresentationLayer
    {
        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                if (!Sessions.IsLoggedIn)
                {
                    Console.WriteLine("==========Login=======");
                    Console.Write("Email: ");
                    string email = Console.ReadLine();

                    Console.Write("Password");
                    string password = Console.ReadLine();

                    string msg = BusinessLogicLayer.Authenticate(email, password);

                    if (msg == "Login is Successfully")
                    {
                        Console.WriteLine(msg);
                        Console.WriteLine("Press Any key to Continue");

                        Console.ReadKey();
                        Console.Clear();


                    }
                    else
                    {
                        Console.WriteLine(msg);
                        Console.WriteLine("Press Any key to Continue");

                        Console.ReadKey();
                        Console.Clear();
                    }
                    
                }
               


                if (Sessions.IsLoggedIn && User.Role == "Student")
                {
                    Console.WriteLine($"Welcome {User.Name}({User.Role})");
                    Console.WriteLine();
                    Console.WriteLine("1.View All Cases");
                    Console.WriteLine("2.Create New Case");
                    Console.WriteLine("3.Logout");
                    Console.Write("Enter your choice");
                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            Console.WriteLine("======Your Cases=======");
                            List<string> cases = BusinessLogicLayer.GetStudentCase();

                            if (cases.Count == 0)
                            {
                                Console.WriteLine("No cases found.");
                            }
                            else
                            {
                                foreach (string c in cases)
                                {
                                    string[] parts = c.Split(',');
                                    Console.WriteLine($"Case ID: {parts[0]}, Student Email: {parts[1]}, Issue Type: {parts[2]}, Status: {parts[3]}");
                                }
                            }
                            Console.WriteLine("\nPress any key to continue...");
                            Console.ReadKey();
                            Console.Clear();
                            break;
                        case "2":
                            Console.Write("Enter IssueType: ");
                            string issueType = Console.ReadLine();

                            if (string.IsNullOrWhiteSpace(issueType))
                            {
                                Console.WriteLine("Issue Type cannot be empty!");
                                Console.WriteLine("Press Any Key to continue");
                                Console.ReadKey();
                                Console.Clear();
                                break;
                            }

                            bool isNewCaseCreated = BusinessLogicLayer.AddNewCase(issueType);
                            if (isNewCaseCreated)
                            {
                                Console.WriteLine("New Case is created Successfully");
                                Console.WriteLine("Press Any Key to continue");
                                Console.ReadKey();
                                Console.Clear();
                            }
                            else
                            {
                                Console.WriteLine("Something Unexpected Happpened");
                                Console.WriteLine("Press Any Key to continue");
                                Console.ReadKey();
                                Console.Clear();
                            }
                            break;
                        case "3":
                            Sessions.Logout();
                            Console.WriteLine("Press Any Key to continue");
                            Console.ReadKey();
                            Console.Clear();
                            break;
                        default:
                            Console.WriteLine("Invalid Option");

                            break;


                    }
                }

                if (Sessions.IsLoggedIn && User.Role == "Administrator")
                {
                    Console.WriteLine($"Welcome {User.Name}({User.Role})");
                    Console.WriteLine();
                    Console.WriteLine("1.View All Cases");
                    Console.WriteLine("2.Close a Case");
                    Console.WriteLine("3.Delete a Case");
                    Console.WriteLine("4.Logout");
                    Console.Write("Enter your choice");
                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            Console.WriteLine("========All Cases=======");
                            List<string> cases = BusinessLogicLayer.GetAllCases();

                            if(cases.Count == 0)
                            {
                                Console.WriteLine("User is not found");
                            }
                            foreach (var _case in cases)
                            {
                                string[] parts = _case.Split(',');
                                Console.WriteLine($"{parts[0]},{parts[1]},{parts[2]},{parts[3]}");

                            }
                            Console.WriteLine("Press Any Key to continue");
                            Console.ReadKey();
                            Console.Clear();
                            break;
                        case "2":
                            Console.Write("Enter caseId");
                            string caseIdToClose = Console.ReadLine();
                            bool isclosed = BusinessLogicLayer.CloseCase(caseIdToClose);
                            if (isclosed)
                            {
                                Console.WriteLine("Case closed Successfully");
                            }
                            else
                            {
                                Console.WriteLine("You can closed a closed Case");
                            }
                            Console.WriteLine("Press Any Key to continue");
                            Console.ReadKey();
                            Console.Clear();
                            break;
                        case "3":
                            Console.Write("Enter caseId");
                            string caseIdToDelete = Console.ReadLine();
                            bool isDeleted = BusinessLogicLayer.DeleteCase(caseIdToDelete);
                            if (isDeleted)
                            {
                                Console.WriteLine("Case Deleted Successfully");
                            }
                            else
                            {
                                Console.WriteLine("You can not Delete a closed Case");
                            }
                            Console.WriteLine("Press Any Key to continue");
                            Console.ReadKey();
                            Console.Clear();
                            break;

                        case "4":
                            Sessions.Logout();
                            Console.WriteLine("Press Any Key to continue");
                            Console.ReadKey();
                            Console.Clear();
                            break;
                        default:
                            Console.WriteLine("Invalid Option");
                            break;


                    }
                }
            }
        }
    }
}
