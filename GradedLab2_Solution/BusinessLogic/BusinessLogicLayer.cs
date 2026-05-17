using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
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
    public class SupportCase
    {
        public static string CaseId { get; set; }
        public static string StudentEmail { get; set; }
        public static string IssueType { get; set; }
        public static string Status { get; set; }
    }
    public static class SessionContext
    {
        public static bool IsLoggedIn { get; set; }
        public static string CurrentUser { get; set; }

        public static void Login()
        {
            IsLoggedIn = true;
        }

        public static void Logout()
        {
            User.Email = null;
            User.Password = null;
            User.Name = null;
            User.Role = null;

            IsLoggedIn = false;
        }
    }

    public class BusinessLogicLayer
    {    
        public static string Authenticate(string email, string password)
        {
            List<string> users = DataAccessLayer.LoadUsers();

            foreach (string user in users)
            {
                string[] userDetails = user.Split(',');

                if (userDetails[0] == email)
                {
                    if(userDetails[1] == password)
                    {

                        User.Email = userDetails[0];
                        User.Password = userDetails[1];
                        User.Name = userDetails[2];
                        User.Role = userDetails[3];

                        return "Login Successfully";
                    }

                    return "Incorrect Password";
                }
            }

            return "User not found";
        }

        public static List<string> GetCases()
        {
            return DataAccessLayer.LoadCases();
        }

        public static List<string> GetStudentCases()
        {
            List<string> cases = DataAccessLayer.LoadCases();
            List<string> result = new List<string>();
            
            
            if (!SessionContext.IsLoggedIn)
            {
                return result;
            }
            //caseId,studentEmail,issueType,status

            foreach (string _case in cases)
            {
                string[] caseDetails = _case.Split(',');

                if (caseDetails[1] == User.Email)
                {
                    result.Add(_case);
                }
            }

            return result;
        }

        private static string GenerateCaseId()
        {
            List<string> cases = DataAccessLayer.LoadCases();
            int max = 0;

            foreach (string _case in cases)
            {
                string[] caseDetails = _case.Split(',');

                if (caseDetails[0].StartsWith("C"))
                {
                    string numberPart = caseDetails[0].Substring(1);
                    if (int.TryParse(numberPart, out int num))
                    {
                        if (num > max)
                        {
                            max = num;
                        }
                    }
                }
            }

            return "C" + (max + 1).ToString("D3");
        }

        public static bool CreateCase(string issueType)
        {
            if (!SessionContext.IsLoggedIn)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(issueType))
            {
                return false;
            }

            string newId = GenerateCaseId();

            string newCase = $"{newId},{User.Email},{issueType.Trim()},Open";

            DataAccessLayer.SaveNewCases(newCase);
            return true;
        }

        public static bool CloseCase(string caseId)
        {
            List<string> cases = DataAccessLayer.LoadCases();

            if (User.Role != "Administrator")
            {
                return false;
            }

            if (FindCase(caseId) == null)
            {
                return false;
            }

            string line;
            List<string> newCases = new List<string>();

            foreach (string _case in cases)
            {
                string[] caseDetails = _case.Split(',');

                if (caseDetails[0] == caseId)
                {
                    line = $"{caseDetails[0]},{caseDetails[1]},{caseDetails[2]},Closed";
                    newCases.Add(line);
                }
                else
                {
                    newCases.Add(_case);
                }   
            }

            DataAccessLayer.SaveUpdatedCases(newCases);

            return true;
        }

        public static bool DeleteCase(string caseId)
        {
            List<string> cases = DataAccessLayer.LoadCases();

            if (User.Role != "Administrator")
            {
                return false;
            }

            if (FindCase(caseId) == null)
            {
                return false;
            }

            if(FindCase(caseId) == "Closed")
            {
                return false;
            }

            List<string> newCases = new List<string>();

            foreach (string _case in cases)
            {
                string[] caseDetails = _case.Split(',');

                if (caseDetails[0] == caseId)
                {
                    continue;
                }
                else
                {
                    newCases.Add(_case);
                }
            }

            DataAccessLayer.SaveUpdatedCases(newCases);

            return true;
        }

        public static string FindCase(string caseId)
        {
            List<string> cases = DataAccessLayer.LoadCases();

            foreach (string _case in cases)
            {
                string[] caseDetails = _case.Split(',');
                if (caseDetails[0] == caseId)
                {
                    return caseDetails[3];
                }

            }
            return null;
        }
    }
}
