using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ContactBook.DataAccess
{
    public class ContactRepository
    {
        public static string filePath = "contacts.csv";

        // Read all contacts from CSV file
        public List<Contact> ReadAllContacts()
        {
            List<Contact> contacts = new List<Contact>();

            if (!File.Exists(filePath))
            {
                return contacts;
            }

            try
            {
                using (StreamReader sr = new StreamReader(filePath))
                {
                    string headerLine = sr.ReadLine(); // Skip header
                    string line;

                    while ((line = sr.ReadLine()) != null)
                    {
                        if (string.IsNullOrWhiteSpace(line))
                            continue;

                        string[] parts = line.Split('\t');

                        // Skip malformed records (must have exactly 5 fields)
                        if (parts.Length != 5)
                            continue;

                        // Skip records with empty fields
                        if (parts.Any(p => string.IsNullOrWhiteSpace(p)))
                            continue;

                        Contact contact = new Contact(
                            parts[0].Trim(),
                            parts[1].Trim(),
                            parts[2].Trim(),
                            parts[3].Trim(),
                            parts[4].Trim()
                        );

                        contacts.Add(contact);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error reading contacts file: " + ex.Message);
            }

            return contacts;
        }

        // Write all contacts to CSV file
        public void WriteAllContacts(List<Contact> contacts)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(filePath, false))
                {
                    // Write header
                    sw.WriteLine("contactId\tname\tphone\temail\tcategory");

                    // Write all contacts
                    foreach (Contact contact in contacts)
                    {
                        sw.WriteLine($"{contact.ContactId}\t{contact.Name}\t{contact.Phone}\t{contact.Email}\t{contact.Category}");
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error writing contacts file: " + ex.Message);
            }
        }

        // Get the next contact ID (e.g., C005 -> C006)
        public string GetNextContactId()
        {
            List<Contact> contacts = ReadAllContacts();

            if (contacts.Count == 0)
            {
                return "C001";
            }

            // Find the highest contact ID number
            int maxId = 0;
            foreach (Contact contact in contacts)
            {
                if (contact.ContactId.StartsWith("C") && contact.ContactId.Length > 1)
                {
                    string numPart = contact.ContactId.Substring(1);
                    int num;
                    if (int.TryParse(numPart, out num))
                    {
                        if (num > maxId)
                        {
                            maxId = num;
                        }
                    }
                }
            }

            // Generate next ID
            int nextId = maxId + 1;
            return "C" + nextId.ToString("D3"); // Format as C001, C002, etc.
        }

        // Add a new contact
        public void AddContact(Contact contact)
        {
            List<Contact> contacts = ReadAllContacts();
            contacts.Add(contact);
            WriteAllContacts(contacts);
        }

        // Delete a contact by ID
        public bool DeleteContact(string contactId)
        {
            List<Contact> contacts = ReadAllContacts();
            Contact contactToRemove = contacts.FirstOrDefault(c => c.ContactId.Equals(contactId, StringComparison.OrdinalIgnoreCase));

            if (contactToRemove == null)
            {
                return false;
            }

            contacts.Remove(contactToRemove);
            WriteAllContacts(contacts);
            return true;
        }

        // Search contacts by name (case-insensitive)
        public List<Contact> SearchContactsByName(string searchTerm)
        {
            List<Contact> allContacts = ReadAllContacts();
            List<Contact> results = new List<Contact>();

            foreach (Contact contact in allContacts)
            {
                if (contact.Name.IndexOf(searchTerm, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    results.Add(contact);
                }
            }

            return results;
        }

        // Find contact by ID
        public Contact FindContactById(string contactId)
        {
            List<Contact> contacts = ReadAllContacts();
            return contacts.FirstOrDefault(c => c.ContactId.Equals(contactId, StringComparison.OrdinalIgnoreCase));
        }
    }
}
