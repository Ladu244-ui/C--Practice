using DSW7.DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace DSW7.BusinessLogic
{
    public static class User
    {
        public static string Email { get; set; }
        public static string Password { get; set; }
        public static string Name { get; set; }
        public static string Role { get; set; }
    }

    public static class Sessions
    {
        public static bool IsloggedIn { get; set; }

        public static void Login()
        {
            IsloggedIn = true;
        }
        public static void Logout()
        {
            IsloggedIn = false;
            User.Email = null;
            User.Password = null;
            User.Name = null;
            User.Role = null;
        }
    }
    public class BusinessLogicLayer
    {
        static void Main(string[] args)
        {
        }

        public static string Authenticate(string email, string password)
        {
            List<string> users = DataLayer.LoadUsers();

            foreach (string user in users)
            {
                string[] parts = user.Split(',');
                if (parts[0].Trim() == email)
                {
                    if (parts[1].Trim() == password)
                    {
                        User.Email = parts[0].Trim();
                        User.Password = parts[1].Trim();
                        User.Name = parts[2].Trim();
                        User.Role = parts[3].Trim();
                        Sessions.Login();

                        return "Login is Successful";
                    }
                }
            }
            return "Login Failed";
        }
        public static List<string> GetStudentCase()
        {
            List<string> cases = DataLayer.LoadCases();
            List<string> StudentCase = new List<string>();

            if (!Sessions.IsloggedIn)
            {
                return StudentCase;
            }
            foreach (string _case in cases)
            {
                string[] parts = _case.Split(',');
                if (parts[1].Trim() == User.Email)
                {
                    StudentCase.Add($"{parts[0]},{parts[1]},{parts[2]},{parts[3]}");
                }

            }
            return StudentCase;
        }

        public static string GenerateCaseId()
        {
            int max = 0;
            List<string> cases = DataLayer.LoadCases();
            foreach (string _case in cases)
            {
                string[] Parts = _case.Split(',');
                if (Parts[0].StartsWith("C"))
                {
                    string numberPart = Parts[0].Substring(1);

                    if (int.TryParse(numberPart, out int num))
                    {
                        if (num > max)
                        {
                            max = num;
                        }

                    }
                }

            }

            return $"C{(max + 1).ToString("D3")}";
        }

        public static bool CreateCase(string issueType)
        {


            string CaseId = GenerateCaseId();
            string newCase = $"{CaseId},{User.Email},{issueType},Open";
            DataLayer.SaveCases(newCase);
            return true;


        }

        public static string FindCaseStatus(string caseId)
        {
            List<string> cases = DataLayer.LoadCases();
            foreach (string _case in cases)
            {
                string[] parts = _case.Split(',');
                if (parts[0].Trim() == caseId)
                {
                    return parts[3];
                }
            }
            return null;
        }

        public static bool CloseCase(string caseId)
        {
            List<string> cases = DataLayer.LoadCases();
            List<string> updatedCases = new List<string>();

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

                if (parts[0].Trim() == caseId)
                {
                    updatedCases.Add($"{parts[0]},{parts[1]},{parts[2]},Closed");
                }
                else
                {
                    updatedCases.Add($"{parts[0]},{parts[1]},{parts[2]},{parts[3]}");
                }
            }
            DataLayer.SaveUpdatedCases(updatedCases);
            return true;

        }
        public static bool DeleteCase(string caseId)
        {
            List<string> cases = DataLayer.LoadCases();
            List<string> updatedCases = new List<string>();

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

                if (parts[0].Trim() == caseId)
                {
                    continue;
                   

                  
                }
              
                
               updatedCases.Add($"{parts[0]},{parts[1]},{parts[2]},{parts[3]}");
                  
            }
            DataLayer.SaveUpdatedCases(updatedCases);
            return true;

        }

        public static List<string> GetAllCases()
        {
            return DataLayer.LoadCases();
        }
    }
}
