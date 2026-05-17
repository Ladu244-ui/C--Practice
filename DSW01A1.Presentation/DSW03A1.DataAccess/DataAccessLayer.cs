using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace DSW03A1.DataAccess
{
    public interface IEmployeeRepository
    {
        void StoreEmployee(string surname, string name, string email);

        List<string> GetEmployee();
    }

    public class EmployeeRepository : IEmployeeRepository
    {
        private static List<string> employees = new List<string>();

        public void StoreEmployee(string surname, string name, string email)
        {
            employees.Add($"Surname:{surname},Name:{name},Email:{email}");
        }
        public  List<string> GetEmployee()
        {
            return employees;
        }
    }
   
    public class DataAccessLayer
    {
        static void Main(string[] args)
        {
        }
    }
}
