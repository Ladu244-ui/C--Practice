using DSW03A1.DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DSW03A1.BusinessLogic
{
    public class BusinessLogicLayer
    {
        private DataAccessLayer dataAccess;
        private List<Contact> contacts;

        public BusinessLogicLayer(string csvFilePath)
        {
            dataAccess = new DataAccessLayer(csvFilePath);
            contacts = new List<Contact>();
            LoadContacts();
        }

        private void LoadContacts()
        {
            contacts.Clear();
            List<string[]> rawData = dataAccess.ReadAllContacts();

            foreach (string[] fields in rawData)
            {
                if (IsValidContact(fields) && fields.Length >= 5)
                {
                    try
                    {
                        Contact contact = new Contact
                        {
                            ContactId = fields[0]?.Trim() ?? "",
                            Name = fields[1]?.Trim() ?? "",
                            Phone = fields[2]?.Trim() ?? "",
                            Email = fields[3]?.Trim() ?? "",
                            Category = fields[4]?.Trim() ?? ""
                        };
                        contacts.Add(contact);
                    }
                    catch
                    {
                        // Skip this record if there's any error
                    }
                }
            }
        }

        private bool IsValidContact(string[] fields)
        {
            // Requirement: Skip invalid or incomplete records

            // 1. Check for complete record (5 fields)
            if (fields == null || fields.Length != 5)
                return false;

            // 2. Skip header row
            if (fields[0] == "ContactId" || fields[0] == "contactId")
                return false;

            // 3. Check all fields are not empty (no incomplete records)
            for (int i = 0; i < fields.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(fields[i]))
                    return false;
            }

            // 4. Validate category (only valid categories)
            string category = fields[4].Trim();
            if (category != "Work" && category != "Personal" && category != "Family")
                return false;

            // Valid contact - has all fields and valid category
            return true;
        }

        public List<Contact> GetAllContacts()
        {
            return new List<Contact>(contacts);
        }

        public bool AddContact(string name, string phone, string email, string category)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(category))
            {
                return false;
            }

            name = name.Trim();
            phone = phone.Trim();
            email = email.Trim();
            category = category.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                return false;
            }

            if (category != "Work" && category != "Personal" && category != "Family")
            {
                return false;
            }

            if (!IsValidEmail(email))
            {
                return false;
            }

            if (!IsValidPhone(phone))
            {
                return false;
            }

            string newId = GenerateNextContactId();
            Contact newContact = new Contact(newId, name, phone, email, category);
            contacts.Add(newContact);
            SaveContacts();
            return true;
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            if (!email.Contains("@"))
                return false;

            int atIndex = email.IndexOf('@');
            if (atIndex == 0 || atIndex == email.Length - 1)
                return false;

            string domainPart = email.Substring(atIndex + 1);
            if (!domainPart.Contains("."))
                return false;

            int dotIndex = domainPart.LastIndexOf('.');
            if (dotIndex == 0 || dotIndex == domainPart.Length - 1)
                return false;

            return true;
        }

        private bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            int digitCount = 0;
            foreach (char c in phone)
            {
                if (char.IsDigit(c))
                {
                    digitCount++;
                }
                else if (c != '-' && c != '(' && c != ')' && c != ' ' && c != '+')
                {
                    return false;
                }
            }

            return digitCount >= 7;
        }

        private string GenerateNextContactId()
        {
            if (contacts.Count == 0)
            {
                return "C001";
            }

            int maxNumber = 0;
            foreach (Contact contact in contacts)
            {
                if (contact.ContactId.StartsWith("C"))
                {
                    string numberPart = contact.ContactId.Substring(1);
                    int number;
                    if (int.TryParse(numberPart, out number))
                    {
                        if (number > maxNumber)
                        {
                            maxNumber = number;
                        }
                    }
                }
            }

            int nextNumber = maxNumber + 1;
            return "C" + nextNumber.ToString("D3");
        }

        public List<Contact> SearchContactsByName(string searchTerm)
        {
            List<Contact> results = new List<Contact>();

            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return results;
            }

            string lowerSearchTerm = searchTerm.ToLower();

            foreach (Contact contact in contacts)
            {
                if (contact.Name.ToLower().Contains(lowerSearchTerm))
                {
                    results.Add(contact);
                }
            }

            return results;
        }

        public bool DeleteContact(string contactId)
        {
            if (string.IsNullOrWhiteSpace(contactId))
            {
                return false;
            }

            Contact contactToRemove = null;
            foreach (Contact contact in contacts)
            {
                if (contact.ContactId.Equals(contactId, StringComparison.OrdinalIgnoreCase))
                {
                    contactToRemove = contact;
                    break;
                }
            }

            if (contactToRemove != null)
            {
                contacts.Remove(contactToRemove);
                SaveContacts();
                return true;
            }

            return false;
        }

        public bool ContactExists(string contactId)
        {
            foreach (Contact contact in contacts)
            {
                if (contact.ContactId.Equals(contactId, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        private void SaveContacts()
        {
            List<string[]> rawData = new List<string[]>();

            foreach (Contact contact in contacts)
            {
                string[] fields = new string[]
                {
                    contact.ContactId,
                    contact.Name,
                    contact.Phone,
                    contact.Email,
                    contact.Category
                };
                rawData.Add(fields);
            }

            dataAccess.WriteAllContacts(rawData);
        }
    }
}
