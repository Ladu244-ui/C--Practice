using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace DSW03A1.DataAccess
{
    public interface IEmployeeRepository
    {
        void StoreEmployee(string surname, string name, string email);
        List<string> GetEmployees();
    }

    public class EmployeeRepository : IEmployeeRepository
    {
        private List<string> employeesList = new List<string>();
        public void StoreEmployee(string surname, string name, string email)
        {
            employeesList.Add($"Surname:{surname}, Name:{name}, Email:{email}");
        }
        
        public List<string> GetEmployees()
        {
            return employeesList; 
        }


    }
    internal class DataAccessLayer
    {
        static void Main(string[] args)
        {
        }
    }
}
