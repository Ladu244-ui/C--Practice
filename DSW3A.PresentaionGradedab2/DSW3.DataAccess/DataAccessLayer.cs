using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public class DataAccessLayer
    {
        static void Main(string[] args)
        { 
        
        }

        public static string usersFilePath = "./users.txt";
        public static string casesFilePath = "./cases.txt";

        public static List<string> users = new List<string>();
        public static List<string> cases = new List<string>();

        public static List<string> allowProgress = new List<string>()
        {
            "Open",
            "Closed",
            "in Progress"
        };

        public static List<string> LoadUsers()
        {
            users.Clear();

            if (!File.Exists(usersFilePath))
            {
                return users;
            }

            using(StreamReader reader = new StreamReader(usersFilePath))
            {
                string line;
                bool isFirstLine = true;

                while((line = reader.ReadLine()) != null)
                {
                    if (isFirstLine)
                    {
                        isFirstLine = false;
                        continue;
                    }

                    string[] parts = line.Split(",");
                    if(parts.Length != 4)
                    {
                        continue;
                    }
                    string email = parts[0].Trim();
                    string password = parts[1].Trim();
                    string name = parts[2].Trim();
                    string role = parts[3].Trim();

                    if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(role))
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
            if (!File.Exists(casesFilePath))
            {
                return cases;
            }

            using (StreamReader reader = new StreamReader(casesFilePath))
            {
                string line;
                bool isFirstLine = true;

                while((line = reader.ReadLine()) != null)
                {
                    if (isFirstLine)
                    {
                        isFirstLine = false;
                        continue;
                    }

                    string [] parts = line.Split(",");
                    if(parts.Length != 4)
                    {
                        continue;
                    }

                    string caseId = parts[0].Trim();
                    string studentEmail = parts[1].Trim();
                    string issueType = parts[2].Trim();
                    string status = parts[3].Trim();

                    if (string.IsNullOrWhiteSpace(caseId) || string.IsNullOrWhiteSpace(studentEmail) || string.IsNullOrWhiteSpace(issueType) || string.IsNullOrWhiteSpace(status))
                    {
                        continue;
                    }

                    if (!allowProgress.Contains(status))
                    {
                        continue;
                    }

                    cases.Add($"{caseId},{studentEmail},{issueType},{status}");
                }
            }
            return cases;
        }

        public static void SaveCases(string Newcases)
        {
            string[] parts = Newcases.Split(',');
            if (parts.Length == 4)
            {
                string status = parts[3].Trim();
                if (!allowProgress.Contains(status))
                {
                    throw new ArgumentException($"Invalid status '{status}'. Valid statuses are: {string.Join(", ", allowProgress)}");
                }
            }

            cases.Add(Newcases);
            using (StreamWriter writer = new StreamWriter(casesFilePath))
            {
                writer.WriteLine("CaseId,StudentEmail,IssueType,Status");
                foreach (string caseItem in cases)
                {
                    writer.WriteLine(caseItem);
                }
            }
        }

        public static void SaveUpdatedCases(List<string> cases)
        {
            foreach (string caseItem in cases)
            {
                string[] parts = caseItem.Split(',');
                if (parts.Length == 4)
                {
                    string status = parts[3].Trim();
                    if (!allowProgress.Contains(status))
                    {
                        throw new ArgumentException($"Invalid status '{status}' in case '{parts[0]}'. Valid statuses are: {string.Join(", ", allowProgress)}");
                    }
                }
            }

            using (StreamWriter writer= new StreamWriter(casesFilePath))
            {
                writer.WriteLine("CaseId,StudentEmail,IssueType,Status");
                foreach (string caseItem in cases)
                {
                    writer.WriteLine(caseItem);
                }
            }
        }

    }
}
