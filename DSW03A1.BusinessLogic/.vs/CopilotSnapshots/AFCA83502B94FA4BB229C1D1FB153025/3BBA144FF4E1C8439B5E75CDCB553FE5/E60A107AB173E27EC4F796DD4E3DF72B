using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DSW03A1.DataAccess
{
    public class DataAccessLayer
    {
        private string filePath;

        public DataAccessLayer(string csvFilePath)
        {
            filePath = csvFilePath;
        }

        public List<string[]> ReadAllContacts()
        {
            List<string[]> contacts = new List<string[]>();

            try
            {
                if (!File.Exists(filePath))
                {
                    return contacts;
                }

                using (StreamReader reader = new StreamReader(filePath))
                {
                    string line = reader.ReadLine();

                    while ((line = reader.ReadLine()) != null)
                    {
                        if (!string.IsNullOrWhiteSpace(line))
                        {
                            string[] fields = line.Split(',');
                            contacts.Add(fields);
                        }
                    }
                }
            }
            catch (Exception)
            {
            }

            return contacts;
        }

        public void WriteAllContacts(List<string[]> contacts)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(filePath, false))
                {
                    writer.WriteLine("ContactId,Name,Phone,Email,Category");

                    foreach (string[] contact in contacts)
                    {
                        string line = string.Join(",", contact);
                        writer.WriteLine(line);
                    }
                }
            }
            catch (Exception)
            {
            }
        }
    }
}
