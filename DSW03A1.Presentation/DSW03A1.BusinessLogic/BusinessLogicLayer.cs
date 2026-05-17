using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DSW03A1.DataAccess;

namespace DSW03A1.BusinessLogic
{
    public class BusinessLogicLayer
    {
        static void Main(string[] args)
        {
        }

        public class CaseService
        {
            private static string currentEmail = "";
            private static string currentName = "";
            private static string currentRole = "";
            private static bool loggedIn = false;

            public static bool IsLoggedIn()
            {
                return loggedIn;
            }

            public static string GetCurrentEmail()
            {
                return currentEmail;
            }

            public static string GetCurrentName()
            {
                return currentName;
            }

            public static string GetCurrentRole()
            {
                return currentRole;
            }

            public static bool Login(string email, string password)
            {
                List<string[]> users = DataAccessLayer.FileData.ReadUsers();

                for (int i = 0; i < users.Count; i++)
                {
                    string userEmail = users[i][0].Trim();
                    string userPassword = users[i][1].Trim();
                    string userName = users[i][2].Trim();
                    string userRole = users[i][3].Trim();
                   

                    if (userEmail.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase) &&
                        userPassword == password.Trim())
                    {
                        currentEmail = userEmail;
                        currentName = userName;
                        currentRole = userRole;
                        loggedIn = true;
                        return true;
                    }
                }

                return false;
            }

            public static void Logout()
            {
                currentEmail = "";
                currentName = "";
                currentRole = "";
                loggedIn = false;
            }

            public static List<string[]> GetValidCases()
            {
                List<string[]> rawCases = DataAccessLayer.FileData.ReadRawCases();
                List<string[]> validCases = new List<string[]>();

                for (int i = 0; i < rawCases.Count; i++)
                {
                    if (IsValidCaseRecord(rawCases[i]))
                    {
                        string[] cleanCase = new string[4];
                        cleanCase[0] = rawCases[i][0].Trim();
                        cleanCase[1] = rawCases[i][1].Trim();
                        cleanCase[2] = rawCases[i][2].Trim();
                        cleanCase[3] = rawCases[i][3].Trim();

                        validCases.Add(cleanCase);
                    }
                }

                return validCases;
            }

            public static bool IsValidCaseRecord(string[] parts)
            {
                if (parts.Length != 4)
                {
                    return false;
                }

                for (int i = 0; i < parts.Length; i++)
                {
                    if (string.IsNullOrWhiteSpace(parts[i]))
                    {
                        return false;
                    }
                }

                string status = parts[3].Trim();

                if (status != "Open" && status != "Closed" && status != "In Progress")
                {
                    return false;
                }

                return true;
            }

            public static List<string[]> GetStudentCases(string studentEmail)
            {
                List<string[]> allCases = GetValidCases();
                List<string[]> studentCases = new List<string[]>();

                for (int i = 0; i < allCases.Count; i++)
                {
                    if (allCases[i][1].Equals(studentEmail, StringComparison.OrdinalIgnoreCase))
                    {
                        studentCases.Add(allCases[i]);
                    }
                }

                return studentCases;
            }

            public static string CreateCase(string issueType)
            {
                if (!loggedIn)
                {
                    return "You must login first.";
                }

                if (currentRole != "Student")
                {
                    return "Only students can create cases.";
                }

                if (string.IsNullOrWhiteSpace(issueType))
                {
                    return "Issue type cannot be empty.";
                }

                List<string[]> allCases = GetValidCases();

                string newId = GenerateNextCaseId(allCases);

                string[] newCase = new string[4];
                newCase[0] = newId;
                newCase[1] = currentEmail;
                newCase[2] = issueType.Trim();
                newCase[3] = "Open";

                allCases.Add(newCase);
                DataAccessLayer.FileData.WriteCases(allCases);

                return "Case created successfully. New Case ID: " + newId;
            }

            public static string CloseCase(string caseId)
            {
                if (!loggedIn)
                {
                    return "You must login first.";
                }

                if (currentRole != "Administrator")
                {
                    return "Only administrators can close cases.";
                }

                List<string[]> allCases = GetValidCases();

                for (int i = 0; i < allCases.Count; i++)
                {
                    if (allCases[i][0].Equals(caseId.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        allCases[i][3] = "Closed";
                        DataAccessLayer.FileData.WriteCases(allCases);
                        return "Case closed successfully.";
                    }
                }

                return "Case not found.";
            }

            public static string DeleteCase(string caseId)
            {
                if (!loggedIn)
                {
                    return "You must login first.";
                }

                if (currentRole != "Administrator")
                {
                    return "Only administrators can delete cases.";
                }

                List<string[]> allCases = GetValidCases();

                for (int i = 0; i < allCases.Count; i++)
                {
                    if (allCases[i][0].Equals(caseId.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        if (allCases[i][3] == "Closed")
                        {
                            return "Closed cases cannot be deleted.";
                        }

                        allCases.RemoveAt(i);
                        DataAccessLayer.FileData.WriteCases(allCases);
                        return "Case deleted successfully.";
                    }
                }

                return "Case not found.";
            }

            private static string GenerateNextCaseId(List<string[]> cases)
            {
                int maxNumber = 0;

                for (int i = 0; i < cases.Count; i++)
                {
                    string id = cases[i][0];

                    if (id.StartsWith("C"))
                    {
                        int number;
                        bool success = int.TryParse(id.Substring(1), out number);

                        if (success && number > maxNumber)
                        {
                            maxNumber = number;
                        }
                    }
                }

                int nextNumber = maxNumber + 1;
                return "C" + nextNumber.ToString("D3");
            }
        }
    }
}
