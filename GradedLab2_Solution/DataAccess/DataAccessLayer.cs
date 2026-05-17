using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace DataAccess
{
    public class DataAccessLayer
    {
        public static string usersFilePath = "./users.txt";
        public static string casesFilePath = "./cases.txt";


        public static List<string> users = new List<string>();
        public static List<string> cases = new List<string>();

        public static List<string> allowedStatuses = new List<string>()
        {
            "Open",
            "Closed",
            "In Progress"
        };

        public static List<string> LoadUsers()
        {
            using (StreamReader reader = new StreamReader(usersFilePath))
            {
                string line;
                bool firstLine = true;

                while ((line = reader.ReadLine()) != null)
                {
                    if (firstLine)
                    {
                        firstLine = false;
                        continue;
                    }

                    string[] userDetails = line.Split(',');

                    if(userDetails.Length != 4)
                    {
                        continue;
                    }

                    string email = userDetails[0].Trim();
                    string password = userDetails[1].Trim();
                    string name = userDetails[2].Trim();
                    string role = userDetails[3].Trim();

                    if (string.IsNullOrWhiteSpace(email) || 
                        string.IsNullOrWhiteSpace(password) ||
                        string.IsNullOrWhiteSpace(name) ||
                        string.IsNullOrWhiteSpace(role))
                    {
                        continue;
                    }

                    users.Add($"{email},{password},{name},{role}");
                }
            }
            return users;
        }

        public static List<string> LoadCases()
        {
            cases.Clear();
            using (StreamReader reader = new StreamReader(casesFilePath))
            {
                string line;
                bool firstLine = true;

                while ((line = reader.ReadLine()) != null)
                {
                    if (firstLine)
                    {
                        firstLine = false;
                        continue;
                    }

                    string[] fields = line.Split(',');

                    if (fields.Length != 4)
                    {
                        continue;
                    }

                    string caseId = fields[0].Trim();
                    string studentEmail = fields[1].Trim();
                    string issueType = fields[2].Trim();
                    string status = fields[3].Trim();

                    if (string.IsNullOrWhiteSpace(caseId) ||
                        string.IsNullOrWhiteSpace(studentEmail) ||
                        string.IsNullOrWhiteSpace(issueType) ||
                        string.IsNullOrWhiteSpace(status))
                    {
                        continue;
                    }

                    if (!allowedStatuses.Contains(status))
                    {
                        continue;
                    }

                    cases.Add($"{caseId},{studentEmail},{issueType},{status}");
                }
            }
            return cases;
        }

        public static void SaveNewCases(string newCase)
        {
            cases.Add(newCase);

            using (StreamWriter writer = new StreamWriter(casesFilePath, false))
            {
                writer.WriteLine("caseId,studentEmail,issueType,status");

                foreach (string _case in cases)
                {
                    writer.WriteLine(_case);
                }      
            }
        }

        public static void SaveUpdatedCases(List<string> cases_)
        {
            using (StreamWriter writer = new StreamWriter(casesFilePath, false))
            {
                writer.WriteLine("caseId,studentEmail,issueType,status");

                foreach (string _case in cases_)
                {
                    writer.WriteLine(_case);
                }
            }
        }

    }
}
