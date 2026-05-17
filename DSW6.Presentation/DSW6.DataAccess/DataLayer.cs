using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace DSW6.DataAccess
{
    public  class DataLayer
    {
        static void Main(string[] args)
        {
        }

        public static string usersFilePath = "./users.txt";
        public static string casesFilePath = "./cases.txt";

        public static List<string> cases = new List<string>();
        public static List<string> users = new List<string>();

        public static List<string> allowedStatus = new List<string>()
        {
            "Open",
            "In Progress",
            "Closed"
        };

        public static List<string> loadUsers()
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

                while((line=reader.ReadLine()) != null)
                {
                   if(isFirstLine)
                   {
                        isFirstLine = false;
                        continue;
                   }

                    string[] parts = line.Split(',');
                    if(parts.Length != 4)
                    {
                        continue;
                    }
                    string email = parts[0].Trim();
                    string password = parts[1].Trim();
                    string name = parts[2].Trim();
                    string role = parts[3].Trim();

                    if(string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(role))
                    {
                        continue;
                    }

                    string userinfo = $"{email},{password},{name},{role}";


                    users.Add(userinfo);
                }
            }
            return users;


        }

        public static List<string> LoadCases()
        {
            List<string> loadedCases = new List<string>();

            if (!File.Exists(casesFilePath))
            {
                return loadedCases;
            }
            using (StreamReader reader =  new StreamReader(casesFilePath))
            {
                string line;
                bool isFirstLine = true;

                while((line=reader.ReadLine()) != null)
                {
                    if(isFirstLine)
                    {
                        isFirstLine= false;
                        continue;
                    }

                    string[] parts = line.Split(',');

                    string CaseId = parts[0].Trim();
                    string StudentEmail = parts[1].Trim();
                    string IssueType = parts[2].Trim();
                    string Status = parts[3].Trim();

                    if (string.IsNullOrWhiteSpace(CaseId) || string.IsNullOrWhiteSpace(StudentEmail) || string.IsNullOrWhiteSpace(IssueType) || string.IsNullOrWhiteSpace(Status))
                    {
                        continue;
                    }

                    loadedCases.Add($"{CaseId}, {StudentEmail},{IssueType},{Status}");
                }
            }
            return loadedCases;
        }

        public static void SaveCases(string cases)
        {
            using (StreamWriter writer = new StreamWriter(casesFilePath, true))
            {
 
                writer.WriteLine(cases);
            };
        
        }

        public static void SaveUpdated(List<string> cases)
        {
            using (StreamWriter writer = new StreamWriter(casesFilePath))
            {
                writer.WriteLine("CaseId,StudentEmail,IssueType,Status");

                foreach(string _case in cases)
                {
                    writer.WriteLine(_case);
                }

               
            }
            ;
        }
       
    }
}
