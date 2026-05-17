using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using BusinessLogic;

namespace DSW03A1.Presentation
{
    internal class PresentationLayer
    {
        static void Main(string[] args)
        {
            bool running =true;

            while (running)
            {
                if (!SessionContext.IsLoggedIn)
                {
                    Console.Clear();
                    Console.WriteLine("==================== Login ====================");
                    Console.Write("Email: ");
                    string email = Console.ReadLine();

                    Console.Write("Password: ");
                    string password = Console.ReadLine();

                    string msg = BusinessLogicLayer.Authenticate(email, password);

                    if (msg == "Login Successfully")
                    {
                        Console.Clear();
                        SessionContext.Login();
                        
                    }
                    else
                    {
                        Console.WriteLine(msg);
                    }

                    continue;
                }

                if (SessionContext.IsLoggedIn && User.Role == "Student")
                {
                    Console.Clear();
                    Console.WriteLine($"Welcome, {User.Name} ({User.Role})");
                    Console.WriteLine();
                    Console.WriteLine("1. View My Cases");
                    Console.WriteLine("2. Create Case");
                    Console.WriteLine("3. Logout");
                    Console.Write("Choose: ");

                    string choice = Console.ReadLine();

                    List<string> cases = BusinessLogicLayer.GetCases();

                    switch (choice)
                    {
                        case "1":
                            Console.Clear();
                            Console.WriteLine($"Welcome, {User.Name} ({User.Role})");
                            Console.WriteLine();
                            Console.WriteLine("========== Your Cases ==========");
                            List<string> myCases = BusinessLogicLayer.GetStudentCases();

                            if (myCases.Count > 0){
                                foreach (string myCase in myCases)
                                {
                                    string[] caseDetails = myCase.Split(',');
                                    Console.WriteLine($"{caseDetails[0]} | {caseDetails[2]} | {caseDetails[3]}");
                                }
                            }
                            else
                            {
                                Console.WriteLine("No records found");
                            }

                            
                            Console.WriteLine("\nPress any key to continue");
                            Console.ReadKey();
                            break;
                        case "2":
                            Console.Clear();
                            Console.WriteLine($"Welcome, {User.Name} ({User.Role})");
                            Console.WriteLine();
                            Console.Write("Enter issue type: ");
                            string issueType = Console.ReadLine();

                            bool isSuccess = BusinessLogicLayer.CreateCase(issueType);

                            Console.WriteLine(isSuccess ? "Case created successfully." : "Could not create case.");
                            Console.WriteLine("\nPress any key to continue");
                            Console.ReadKey();
                            break;
                        case "3":
                            SessionContext.Logout();
                            Console.WriteLine("Logged Out.");
                            break;
                        default:
                            Console.WriteLine("Invalid option");
                            break;
                    }
                }
                else if (SessionContext.IsLoggedIn && User.Role == "Administrator")
                {
                    Console.Clear();
                    Console.WriteLine($"Welcome, {User.Name} ({User.Role})");
                    Console.WriteLine();
                    Console.WriteLine("1. View All Cases");
                    Console.WriteLine("2. Close Case");
                    Console.WriteLine("3. Delete Case");
                    Console.WriteLine("4. Logout");
                    Console.Write("Choose: ");

                    string choice = Console.ReadLine();

                    List<string> cases = BusinessLogicLayer.GetCases();

                    switch (choice)
                    {
                        case "1":
                            Console.Clear();
                            Console.WriteLine($"Welcome, {User.Name} ({User.Role})");
                            Console.WriteLine();
                            Console.WriteLine("========== All Cases ==========");
                            if (cases.Count > 0)
                            {
                                foreach (string _case in cases)
                                {
                                    string[] caseDetails = _case.Split(',');
                                    Console.WriteLine($"{caseDetails[0]} | {caseDetails[2]} | {caseDetails[3]}");
                                }
                            }
                            else
                            {
                                Console.WriteLine("No records found");
                            }

                            Console.WriteLine("\nPress any key to continue");
                            Console.ReadKey();
                            
                            break;
                        case "2":
                            Console.Clear();
                            Console.WriteLine($"Welcome, {User.Name} ({User.Role})");
                            Console.WriteLine();
                            Console.Write("Enter Case ID to close: ");
                            string closeId = Console.ReadLine();

                            bool isClosed = BusinessLogicLayer.CloseCase(closeId);
                            Console.WriteLine(isClosed ? "Case closed successfully." : "Could not close case.");
                            Console.WriteLine("\nPress any key to continue");
                            Console.ReadKey();

                            break;
                        case "3":
                            Console.Clear();
                            Console.WriteLine($"Welcome, {User.Name} ({User.Role})");
                            Console.WriteLine();
                            Console.Write("Enter Case ID to delete: ");
                            string deleteId = Console.ReadLine();

                            bool isDeleted = BusinessLogicLayer.DeleteCase(deleteId);
                            Console.WriteLine(isDeleted ? "Case deleted successfully." : "Could not delete case.");
                            Console.WriteLine("\nPress any key to continue");
                            Console.ReadKey();

                            break;
                        case "4":
                            SessionContext.Logout();
                            Console.WriteLine("Logged Out.");
                            break;
                        default:
                            Console.WriteLine("Invalid option");
                            break;

                    }
                }
            }
        }
    }
}
