using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using DSW03A1.DataAccess;

namespace DSW03A1.BusinessLogic
{

    public enum EmploymentType
    {
        AcademicStaff = 1,
        AdministrativeStaff = 2,

    }

    public  class Employee
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public EmploymentType type { get; set; }
        public string Email { get; set;  }
    }

    public class EmployeeService
    {
        private  IEmployeeRepository repository = new EmployeeRepository();
        public EmployeeService(IEmployeeRepository repository) 
        {
            this.repository = repository;
        }

        public List<string> DisplayEmployees()
        {
            return repository.GetEmployee();
        }
        public  Employee CreateEmployee(string name, string surname, EmploymentType
choice)
        {
            string email;
            if (choice == EmploymentType.AcademicStaff)
            {
                email = $"{name.Substring(0, 1)}{surname}@uj.ac.za";

            }
            else if (choice == EmploymentType.AdministrativeStaff)
            {
                email = $"{name}{surname.Substring(0, 1)}@uj.ac.za";
            }
            else
            {
                throw new ArgumentException("invalid data");
            }

            repository.StoreEmployee(name, surname, email);

            var employee = new Employee 
            { 
                Name = name,
                Surname = surname,
                type = choice,
                Email = email
            };


            return employee;

            
            
        }
    }

    public static class EmployeeServiceFactory
    {
        public static EmployeeService CreateService()
        {
            IEmployeeRepository repository = new EmployeeRepository();
            return new EmployeeService(repository);
        }
    }
    public class BusinessLogicLayer
    {
        static void Main(string[] args)
        {
        }
    }
}
