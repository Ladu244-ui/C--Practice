using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DSW7.DataAccess
{
    public class DataLayer
    {
        static void Main(string[] args)
        {
        }

        public static string usersFilePath = "./users.txt";
        public static string casesFilePath = "./cases.txt";

        public static List<string> users = new List<string>();
        public static List <string> cases = new List<string>();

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

                    string[] parts = line.Split(',');
                    if(parts.Length != 4)
                    {
                        continue;
                    }
                    string email= parts[0].Trim();
                    string password = parts[1].Trim();
                    string name = parts[2].Trim();
                    string role = parts[3].Trim();

                    if(string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(role))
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

                while ((line = reader.ReadLine()) != null)
                {
                    if (isFirstLine)
                    {
                        isFirstLine = false;
                        continue;
                    }

                    string[] parts = line.Split(',');
                    if (parts.Length != 4)
                    {
                        continue;
                    }
                    string CaseId = parts[0].Trim();
                    string StudentEmail = parts[1].Trim();
                    string IssueType = parts[2].Trim();
                    string Status = parts[3].Trim();

                    if (string.IsNullOrWhiteSpace(CaseId) || string.IsNullOrWhiteSpace(StudentEmail) || string.IsNullOrWhiteSpace(IssueType) || string.IsNullOrWhiteSpace(Status))
                    {
                        continue;
                    }

                    cases.Add($"{CaseId},{StudentEmail},{IssueType},{Status}");
                }
            }
            return cases;
        }

        public static void SaveCases(string _case)
        {
            using (StreamWriter writer = new StreamWriter(casesFilePath, true))
            {
                writer.WriteLine(_case);
            }
        }

        public static void SaveUpdatedCases(List<string> cases)
        {
            using (StreamWriter writer = new StreamWriter(casesFilePath, false))
            {
                writer.WriteLine("CaseId,StudentEmail,IssueType,Status");

                foreach(var _case in cases)
                {
                    
                    writer.WriteLine(_case);
                }
            }
        }
    }
}
