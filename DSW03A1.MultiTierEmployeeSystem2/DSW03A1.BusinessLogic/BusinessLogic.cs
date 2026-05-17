using DSW03A1.DataAccess;
using System;
using System.Collections.Generic;

namespace DSW03A1.BusinessLogic
{
    public enum EmploymentType
    {
        AcademicStaff = 1,
        AdministrativeStaff = 2,
    }

    public class Employee
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public EmploymentType Type { get; set; }
        public string Email { get; set; }
    }

    public class EmployeeService
    {
        private IEmployeeRepository repository;

        public EmployeeService(IEmployeeRepository repository)
        {
            this.repository = repository;
        }

        public static string Validate(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                throw new ArgumentException("Input should not be null or whitespace");
            }
            else if (input.Length < 2)
            {
                throw new ArgumentException("Input must be at least 2 letters or more");
            }

            return input;
        }

        public static string Normalizer(string text)
        {
            text = text.Trim().ToLower();
            text = text.Replace(" ", "");
            return text;
        }

        public static List<string> DisplayEmployees()
        {
            IEmployeeRepository repository = new EmployeeRepository();
            return repository.GetEmployees("", "", "");
        }

        public Employee CreateEmployee(string name, string surname, EmploymentType type)
        {
            name = Normalizer(name);
            surname = Normalizer(surname);

            name = Validate(name);
            surname = Validate(surname);

            string email;

            if (type == EmploymentType.AcademicStaff)
            {
                email = $"{name.Substring(0, 1)}{surname}@uj.ac.za";
            }
            else if (type == EmploymentType.AdministrativeStaff)
            {
                email = $"{name}{surname.Substring(0, 1)}@uj.ac.za";
            }
            else
            {
                throw new ArgumentException("Invalid input");
            }

            repository.StoreEmployee(surname, name, email);

            var employee = new Employee
            {
                Name = name,
                Surname = surname,
                Type = type,
                Email = email
            };

            return employee;
        }

        public List<string> DisplayEmployees()
        {
            return repository.GetEmployees();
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
}