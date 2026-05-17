using DSW03A1.BusinessLogic;
using System;
using System.Collections.Generic;
using System.IO.IsolatedStorage;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DSW03A1.Presentation
{
  
    internal class PresentationLayer
    {
       
        static void Main(string[] args)
        {

            bool tryAgain = true;

            EmployeeService service = EmployeeServiceFactory.CreateService();

            while (tryAgain) 
            {
                try
                {
                    Console.WriteLine("Enter a Name");
                    string name = Console.ReadLine();
                    Console.WriteLine("Enter a surname");
                    string surname = Console.ReadLine();
                    Console.WriteLine("Enter the EmploymentType (1 = Academic Staff 2. Administrative Staff");
                    Console.WriteLine("Enter your choice");
                    string choice = Console.ReadLine();
                    EmploymentType type;



                    if (choice == "1")
                    {
                        type = EmploymentType.AcademicStaff;
                    }
                    else if (choice == "2")
                    {
                        type = EmploymentType.AdministrativeStaff;
                    }
                    else
                    {
                        throw new ArgumentException("You must enter 1 or 2 for the employmentType");
                    }


                 

                    Employee employee = service.CreateEmployee(name, surname, type);



                    Console.WriteLine($"Email created Successfully:{employee.Email}");

                    List<string> list = EmployeeService.DisplayEmployees();

                    foreach(var i in list)
                    {
                        Console.WriteLine($"{i}");
                    }

                    Console.WriteLine("Do you wanna tryAgain? Y/N");
                    string answer = Console.ReadLine();

                    if (answer.ToLower() == "n")
                    {
                        tryAgain = false; break;
                    }
                    else if (answer.ToLower() == "y")
                    {
                        tryAgain = true;
                    }
                    else
                    {
                        Console.WriteLine("Invalid input");
                    }

                }
                catch (ArgumentException e)
                {
                    Console.WriteLine(e.Message);
                    throw new ArgumentException("INVLAID INPUT" + e.Message);
                   
                }
                catch (Exception ex)
                {
                    throw new Exception("Something went wrong" + ex.Message);
                }
               


            }
            

            Console.ReadKey();

        }

      

       
    }
}
