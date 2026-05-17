using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DSW03A1.BusinessLogic;

namespace DSW01A1.Presentation
{

   
    public class PresentationLayer
    {
        static void Main(string[] args)
        {
            bool tryagain = true;

            while (tryagain)
            {

                try
                {

                    Console.WriteLine("Enter a name");
                    string name = Console.ReadLine();
                    Console.WriteLine("Enter a surname");
                    string surname = Console.ReadLine();
                    Console.WriteLine("Enter a employement type(1 = Acedemic Staff, 2 = Administrative Staff");
                    Console.WriteLine("Enter a choice");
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
                        throw new ArgumentException("EmploymentType must be 1 or 2");
                    }
                   


                    EmployeeService service = EmployeeServiceFactory.CreateService();

                    Employee employee = service.CreateEmployee(name, surname, type);

                    Console.WriteLine($"Email created Successfully:<{employee.Email}>");

                    List<string> list = service.DisplayEmployees();

                    foreach(var i in list)
                    {
                        Console.WriteLine(i);
                    }

                    Console.WriteLine("Do you wanna try Again? Y/N");
                    string answer = Console.ReadLine();
                    if (answer.ToUpper() == "N")
                    {
                        tryagain = false;
                    }
                    else
                    {
                        tryagain = true;

                    }

                }
                catch ( ArgumentException e)
                {
                    throw new ArgumentException("Invalid format" + e.Message);
                }
                catch ( Exception e )
                {
                    throw new Exception("Something went wrong" +  e.Message);
                }
                if (tryagain == false) break;
            }

            Console.ReadKey();




        }
    }

}
