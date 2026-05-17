using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Tutorial1
{

    public abstract class Staff
    {
        private string name;
        private string staffId;
        public Staff(string name, string staffId)
        {
            this.name = name;
            this.staffId = staffId;
        }

        public string GetName() 
        {
            return name;
        }
       
        public abstract decimal CalculateSalary();
    }

    class Lecturer : Staff
    {
        private decimal monthlySalary;

        public Lecturer(string name, string staffId, decimal monthlySalary) : base(name, staffId)
        {
            this.monthlySalary = monthlySalary;
        }

        public override decimal CalculateSalary()
        {
            return monthlySalary;
        }
    }

    class Tutor : Staff
    {
        private decimal hoursWorked;
        private decimal ratePerHour;

        public Tutor(string name, string staffId, decimal hoursWorked, decimal ratePerHour) : base(name, staffId)
        {
            this.hoursWorked = hoursWorked;
            this.ratePerHour = ratePerHour;
        }

        public override decimal CalculateSalary()
        {
            return hoursWorked * ratePerHour;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter how many staff members you want to add:");
            int count = int.Parse(Console.ReadLine());

            List<Staff> staffMembers = new List<Staff>();
            for (int i=0; i < count; i++)
            {
                Console.WriteLine($"Enter details for staff member {i + 1}:");
                Console.WriteLine("Is this staff member a Lecturer or a Tutor? (L/T)");
                string type = Console.ReadLine().ToUpper();
                Console.WriteLine("Enter name:");
                string name = Console.ReadLine();
                Console.WriteLine("Enter staff ID:");
                string staffId = Console.ReadLine();
                if (type == "L")
                {
                    Console.WriteLine("Enter monthly salary:");
                    decimal monthlySalary = decimal.Parse(Console.ReadLine());
                    staffMembers.Add(new Lecturer(name, staffId, monthlySalary));
                }
                else if (type == "T")
                {
                    Console.WriteLine("Enter hours worked:");
                    decimal hoursWorked = decimal.Parse(Console.ReadLine());
                    Console.WriteLine("Enter rate per hour:");
                    decimal ratePerHour = decimal.Parse(Console.ReadLine());
                    staffMembers.Add(new Tutor(name, staffId, hoursWorked, ratePerHour));
                }
                else
                {
                    Console.WriteLine("Invalid type. Skipping this entry.");
                }

            }



            foreach (var staff in staffMembers)
            {
                Console.WriteLine($"Name: {staff.GetName()}, Salary: {staff.CalculateSalary():C}");
            }
            Console.ReadKey();
        }
    }
}
