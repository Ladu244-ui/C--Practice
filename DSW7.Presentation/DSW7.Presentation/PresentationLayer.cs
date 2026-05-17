using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DSW7.BusinessLogic;

namespace DSW7.Presentation
{
    internal class PresentationLayer
    {
        static void Main(string[] args)
        {
            bool running = true;

            while(running)
            {
                if (!Sessions.IsloggedIn)
                {
                    Console.WriteLine("=======Login=======");
                    Console.Write("Email:  ");
                    string email = Console.ReadLine();
                    Console.Write("Password:  ");
                    string password = Console.ReadLine();

               
                    string msg = BusinessLogicLayer.Authenticate(email, password);

                    if (msg == "Login is Successful")
                    {
                        Console.WriteLine(msg);
                        Console.WriteLine("Press Any Key to conitue");
                        
                        Console.ReadKey();
                        Console.Clear();
                    }
                    else
                    {
                        Console.WriteLine(msg);
                        Console.WriteLine("Press Any Key to conitue");

                        Console.ReadKey();
                        Console.Clear();
                    }

                }

                if(Sessions.IsloggedIn && User.Role == "Student")
                {
                    Console.WriteLine("1.View All Case");
                    Console.WriteLine("2.Create New Case");
                    Console.WriteLine("3.Logout");
                    Console.Write("Choose: ");
                    string choice = Console.ReadLine();

                    switch(choice)
                    {
                        case "1":
                            Console.WriteLine("=========All Case========");
                            List<string> StudentCase = BusinessLogicLayer.GetStudentCase();
                            if(StudentCase.Count == 0)
                            {
                                Console.WriteLine("Case not Found");
                            }
                            foreach(string _case in StudentCase)
                            {
                                Console.WriteLine(_case);
                            }
                            Console.WriteLine("Press Any Key to conitue");

                            Console.ReadKey();
                            Console.Clear();
                            break;
                        case "2":
                            Console.Write("Choose an issueType: ");
                            string issueType = Console.ReadLine();
                            bool isCreated = BusinessLogicLayer.CreateCase(issueType);

                            if (isCreated)
                            {
                                Console.WriteLine("Case  created Successfully");
                                Console.WriteLine("Press Any Key to conitue");

                                Console.ReadKey();
                                Console.Clear();
                            }
                            else
                            {
                                Console.WriteLine("Failed to create an Issue");
                                Console.WriteLine("Press Any Key to conitue");

                                Console.ReadKey();
                                Console.Clear();
                            }

                            break;
                        case "3":
                            Sessions.Logout();
                            break;
                        default:
                            Console.WriteLine("Invalid Options");
                            break;

                    }
                    
                }

                if (Sessions.IsloggedIn && User.Role == "Administrator")
                {
                    Console.WriteLine("1.View All Case");
                    Console.WriteLine("2.Close a Case");
                    Console.WriteLine("3.Delete a Case");
                    Console.WriteLine("4.Logout");
                    Console.Write("Choose: ");
                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            Console.WriteLine("=========All Case========");
                            List<string> Cases = BusinessLogicLayer.GetAllCases();
                            if (Cases.Count == 0)
                            {
                                Console.WriteLine("Case not Found");
                            }
                            foreach (string _case in Cases)
                            {
                                Console.WriteLine(_case);
                            }
                            Console.WriteLine("Press Any Key to conitue");

                            Console.ReadKey();
                            Console.Clear();
                            break;
                        case "2":
                            Console.Write("Choose a CaseId: ");
                            string CaseIdToClose = Console.ReadLine();
                            bool isClosed = BusinessLogicLayer.CloseCase(CaseIdToClose);

                            if (isClosed)
                            {
                                Console.WriteLine("Case  closed Successfully");
                                Console.WriteLine("Press Any Key to conitue");

                                Console.ReadKey();
                                Console.Clear();
                            }
                            else
                            {
                                Console.WriteLine("Failed to close a case");
                                Console.WriteLine("Press Any Key to conitue");

                                Console.ReadKey();
                                Console.Clear();
                            }

                            break;
                        case "3":
                            Console.Write("Choose a CaseId: ");
                            string CaseIdToDelete = Console.ReadLine();
                            bool isDeleted = BusinessLogicLayer.CloseCase(CaseIdToDelete);

                            if (isDeleted)
                            {
                                Console.WriteLine("Case  Deleted Successfully");
                                Console.WriteLine("Press Any Key to conitue");

                                Console.ReadKey();
                                Console.Clear();
                            }
                            else
                            {
                                Console.WriteLine("Failed to Delete a case");
                                Console.WriteLine("Press Any Key to conitue");

                                Console.ReadKey();
                                Console.Clear();
                            }

                            break;
                        case "4":
                            Sessions.Logout();
                            break;
                        default:
                            Console.WriteLine("Invalid Options");
                            break;

                    }

                }
            }

        }

                
    }
}
