using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public static class User
    {
        public static string Email { get; set; }
        public static string Password { get; set; }
        public static string Name { get; set; }

        public static string Role { get; set; }
    }

 
    public static class  Sessions
    {
        public static bool IsloggedIn { get; set; }

        public static void Login()
        {
            IsloggedIn = true;
        }

        public static void Logout()
        {
            
            User.Email = null;
            User.Password = null;
            User.Name = null;
            User.Role = null;

            IsloggedIn = false;
        }
    }

    public class BusinessLogicLayer
    {
      
        public static string Authenticate(string email, string password)
        {
            email = email?.Trim();
            password = password?.Trim();

            List<string> Users = DataAccessLayer.LoadUsers();

            foreach(string user in Users)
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
                        return "Login successful";
                    }
                    else
                    {
                        return "Incorrect password";
                    }
                }
            }
            return "Email not found";
        }

        public static List<string> GetAllCases()
        {
            return DataAccessLayer.LoadCases();
        }

        public static List<string> GetStudentCases()
        {
            List<string> cases = DataAccessLayer.LoadCases();
            List<string> studentCases = new List<string>();

            if(!Sessions.IsloggedIn)
            {
                return studentCases;
            }

            foreach (string _case in cases)
            {
                string[] parts = _case.Split(',');
                if (parts[1].Trim() == User.Email)
                {
                    studentCases.Add(_case);
                }
            }
            return studentCases;
        }

        private static string GenerateCaseId()
        {
            List<string> cases = DataAccessLayer.LoadCases();
            int max = 0;

            foreach (string _case in cases)
            {
                string [] parts = _case.Split(',');
                if (parts[0].StartsWith("C"))
                {
                    string numberPart = parts[0].Substring(1);
                    if(int.TryParse(numberPart, out int number))
                    {
                        if (number > max)
                        {
                            max = number;
                        }
                    }
                }
            }
            return $"C{(max + 1).ToString("D3")}";
        }

        public static bool CreateCase(string issueType)
        {
            if (!Sessions.IsloggedIn)
            {
                return false;
            }
            if(string.IsNullOrWhiteSpace(issueType))
            {
                return false;
            }
            string caseId = GenerateCaseId();
            string newCase = $"{caseId},{User.Email},{issueType},Open";
            DataAccessLayer.SaveCases(newCase);
            return true;
        }

       public static bool CloseCase(string caseId)
        {
            List<string> cases = DataAccessLayer.LoadCases();      
            if(User.Role != "Administrator")
            {
                return false;
            }
            if(FindCase(caseId) == null)
            {
                return false;
            }
            string line;
            List<string> updatedCases = new List<string>();
            foreach(string _case in cases)
            {
                string[] parts = _case.Split(',');
                if (parts[0] == caseId)
                {
                    line = $"{parts[0].Trim()},{parts[1].Trim()},{parts[2].Trim()},Closed";
                    updatedCases.Add(line);
                }
                else                
                {
                    updatedCases.Add(_case);
                }
            }
            DataAccessLayer.SaveUpdatedCases(updatedCases);
            return true;
        }

        public static string  FindCase(string caseId)
        {
            List<string> cases = DataAccessLayer.LoadCases();

            foreach( string _case in cases)
            {
                string[] parts = _case.Split(',');
                if (parts[0].Trim() == caseId.Trim())
                {
                    return parts[3];
                }
            }

            return null;
        }

        public static bool DeleteCases(string caseId)
        {
            List<string> cases = DataAccessLayer.LoadCases();

            if(User.Role != "Administrator")
            {
                return false;
            }
            if(FindCase(caseId) == null)
            {
                return false;
            }

            if(FindCase(caseId) == "Closed")
            {
                return false;
            }

            List<string>  updatedCases = new List<string>();
            foreach (string _case in cases)
            {
                string[] parts = _case.Split(',');
                if(parts[0].Trim() == caseId.Trim())
                {
                    continue;
                }
                else
                {
                    updatedCases.Add(_case);
                }
            }
            DataAccessLayer.SaveUpdatedCases(updatedCases);
            return true;
        }

    }


}
