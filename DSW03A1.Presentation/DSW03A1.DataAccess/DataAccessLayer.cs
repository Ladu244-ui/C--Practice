using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace DSW03A1.DataAccess
{
    public class DataAccessLayer
    {
        static void Main(string[] args)
        {
        }
        public class FileData
        {
            public static string usersFilePath = "./users.txt";
            public static string casesFilePath = "./cases.txt";

            public static List<string[]> ReadUsers()
            {
                List<string[]> users = new List<string[]>();

                if (!File.Exists(usersFilePath))
                {
                    return users;
                }

                
             

                using (StreamReader reader = new StreamReader(usersFilePath))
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

                        if (string.IsNullOrWhiteSpace(line))
                        {
                            continue;
                        }

                        string[] parts = line.Split(',');

                        if (parts.Length == 4)
                        {
                            users.Add(parts);
                        }
                    }
                }

                return users;
            }

            public static List<string[]> ReadRawCases()
            {
                List<string[]> cases = new List<string[]>();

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

                        if (string.IsNullOrWhiteSpace(line))
                        {
                            continue;
                        }

                        string[] parts = line.Split(',');
                        cases.Add(parts);
                    }
                }

                return cases;
            }

            public static void WriteCases(List<string[]> cases)
            {
                
                using (StreamWriter writer = new StreamWriter(casesFilePath))
                {
                    writer.WriteLine("caseId,studentEmail,issueType,status");

                    for (int i = 0; i < cases.Count; i++)
                    {
                        writer.WriteLine(cases[i][0] + "," + cases[i][1] + "," + cases[i][2] + "," + cases[i][3]);
                    }
                }
            }
        }
    }
}
