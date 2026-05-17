using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Security;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using DSW6.DataAccess;

namespace DSW6.BusinessLogic
{

    public static class User
    {
        public static string Email {  get; set; }
        public static string Password { get; set; }
        public static string Name { get; set; }
        public static string Role {  get; set; }
    }

    public static class Sessions
    {
        public static bool IsLoggedIn { get; set; }

        public static  void Login()
        {
            IsLoggedIn = true;
        }

        public static void Logout()
        {
            IsLoggedIn = false;
            User.Email = null;
            User.Password = null;
            User.Name = null;
            User.Role= null;
            
        }
    }
    public class BusinessLogicLayer
    {
        static void Main(string[] args)
        {
        }

        public static string Authenticate(string email, string password)
        {
            List<string> users = DataLayer.loadUsers();
            foreach(string user in users)
            {
                string[] parts = user.Split(',');
                if (parts[0].Trim() == email.Trim())
                {

                    if(parts[1].Trim() == password.Trim())
                    {
                        Sessions.Login();
                        User.Email = parts[0].Trim();
                        User.Password = parts[1].Trim();
                        User.Name = parts[2].Trim();
                        User.Role = parts[3].Trim();
                        return "Login is Successfully";
                    }
                }
                
            }
            return "Login failed";

            
        }

        public static List<string> GetStudentCase()
        {
           
            List<string> cases = DataLayer.LoadCases();
            List<string> studentCases = new List<string>();

            if (!Sessions.IsLoggedIn)
            {
                return studentCases;
            }

            foreach(string _case in cases)
            {
                string[] parts = _case.Split(',');

                if (parts[1].Trim() == User.Email)
                {
                    studentCases.Add($"{parts[0].Trim()}, {parts[1].Trim()},{parts[2].Trim()},{parts[3].Trim()} ");
                }
               
            }
            return studentCases;

        }
        public static bool AddNewCase(string issueType)
        {
            List<string> newCases = new List<string>();
            string CaseId = GenerateCaseId();
            string _case = $"{CaseId},{User.Email},{issueType},Open";
            newCases.Add(_case);

            foreach(var newCase in newCases)
            {
                DataLayer.SaveCases(newCase);
            }
           
            return true;

        }

        public static string GenerateCaseId()
        {
            int max = 0;
            List<string> cases = DataLayer.LoadCases();
            foreach (string _case in cases)
            {
                string[] parts = _case.Split(',');
                if(parts[0].StartsWith("C"))
                {
                    string numberPart = parts[0].Substring(1);
                    if(int.TryParse(numberPart, out int num))
                    {
                        if (num > max)
                        {
                            max = num;
                        }
                    }
                }
            }
            return $"C{(max+1).ToString("D3")}";
        }

        public static List<string> GetAllCases()
        {
            return DataLayer.LoadCases();
        }

        public static string FindCaseStatus(string caseId)
        {
            List<string> cases = DataLayer.LoadCases();
            foreach (string _case in cases)
            {
                string[] parts = _case.Split(',');
                if (parts[0].Trim() == caseId)
                {
                    return parts[3].Trim();
                }

            }
            return null;
        }

        public static bool CloseCase(string caseId)
        {
            List<string> cases = DataLayer.LoadCases();
            List<string> updatedCase = new List<string>();

            if (FindCaseStatus(caseId) == null)
            {
                return false;
            }

            if (FindCaseStatus(caseId) == "Closed")
            {
                return false;
            }

            foreach (string _case in cases)
            {
                string[] parts = _case.Split(',');

                if(parts[0].Trim() == caseId)
                {
                    updatedCase.Add($"{parts[0]},{parts[1]},{parts[2]},Closed");
                }
                else
                {
                    updatedCase.Add(_case);
                }
            }
            DataLayer.SaveUpdated(updatedCase);
            return true;
        }

        public static bool DeleteCase(string caseId)
        {

            List<string> cases = DataLayer.LoadCases();
            List<string> updatedCase = new List<string>();

            if (FindCaseStatus(caseId) == null)
            {
                return false;
            }
            if (FindCaseStatus(caseId) == "Closed")
            {
                return false;
            }
            foreach (string _case in cases)
            {
                string[] parts = _case.Split(',');

                if (parts[0].Trim() != caseId)
                {
                    updatedCase.Add(_case);
                }
            }
            DataLayer.SaveUpdated(updatedCase);
            return true;
        }

    }
}
