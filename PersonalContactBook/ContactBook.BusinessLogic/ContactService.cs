using System;
using System.Collections.Generic;
using ContactBook.DataAccess;

namespace ContactBook.BusinessLogic
{
    public class ContactService
    {
        private ContactRepository repository;
        private static readonly string[] ValidCategories = { "Work", "Personal", "Family" };

        public ContactService()
        {
            repository = new ContactRepository();
        }

        // Get all valid contacts
        public List<Contact> GetAllContacts()
        {
            List<Contact> contacts = repository.ReadAllContacts();
            List<Contact> validContacts = new List<Contact>();

            foreach (Contact contact in contacts)
            {
                if (IsValidContact(contact))
                {
                    validContacts.Add(contact);
                }
            }

            return validContacts;
        }

        // Add a new contact with validation
        public string AddContact(string name, string phone, string email, string category)
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(name))
            {
                return "Error: Name cannot be empty.";
            }

            if (string.IsNullOrWhiteSpace(phone))
            {
                return "Error: Phone cannot be empty.";
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                return "Error: Email cannot be empty.";
            }

            if (string.IsNullOrWhiteSpace(category))
            {
                return "Error: Category cannot be empty.";
            }

            // Validate category
            if (!IsValidCategory(category))
            {
                return $"Error: Invalid category. Valid categories are: {string.Join(", ", ValidCategories)}";
            }

            // Validate phone format (basic validation)
            if (!IsValidPhone(phone))
            {
                return "Error: Invalid phone format. Phone should contain 10 digits.";
            }

            // Validate email format (basic validation)
            if (!IsValidEmail(email))
            {
                return "Error: Invalid email format.";
            }

            try
            {
                // Generate next contact ID
                string contactId = repository.GetNextContactId();

                // Create and add contact
                Contact newContact = new Contact(contactId, name, phone, email, category);
                repository.AddContact(newContact);

                return $"Success: Contact added with ID {contactId}";
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        // Search contacts by name
        public List<Contact> SearchContactsByName(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return new List<Contact>();
            }

            List<Contact> results = repository.SearchContactsByName(searchTerm);
            List<Contact> validResults = new List<Contact>();

            foreach (Contact contact in results)
            {
                if (IsValidContact(contact))
                {
                    validResults.Add(contact);
                }
            }

            return validResults;
        }

        // Delete a contact
        public string DeleteContact(string contactId)
        {
            if (string.IsNullOrWhiteSpace(contactId))
            {
                return "Error: Contact ID cannot be empty.";
            }

            try
            {
                // Check if contact exists
                Contact contact = repository.FindContactById(contactId);
                if (contact == null)
                {
                    return $"Error: Contact with ID {contactId} not found.";
                }

                // Validate contact before deletion
                if (!IsValidContact(contact))
                {
                    return $"Error: Contact with ID {contactId} is invalid and cannot be deleted.";
                }

                // Delete contact
                bool success = repository.DeleteContact(contactId);
                if (success)
                {
                    return $"Success: Contact {contactId} deleted successfully.";
                }
                else
                {
                    return $"Error: Failed to delete contact {contactId}.";
                }
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        // Validate contact
        private bool IsValidContact(Contact contact)
        {
            if (contact == null)
                return false;

            if (string.IsNullOrWhiteSpace(contact.ContactId))
                return false;

            if (string.IsNullOrWhiteSpace(contact.Name))
                return false;

            if (string.IsNullOrWhiteSpace(contact.Phone))
                return false;

            if (string.IsNullOrWhiteSpace(contact.Email))
                return false;

            if (string.IsNullOrWhiteSpace(contact.Category))
                return false;

            if (!IsValidCategory(contact.Category))
                return false;

            return true;
        }

        // Validate category
        private bool IsValidCategory(string category)
        {
            foreach (string validCategory in ValidCategories)
            {
                if (validCategory.Equals(category, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        // Basic phone validation
        private bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            // Remove spaces and common separators
            string cleanPhone = phone.Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "");

            // Check if it contains only digits and is 10 digits long
            if (cleanPhone.Length != 10)
                return false;

            foreach (char c in cleanPhone)
            {
                if (!char.IsDigit(c))
                    return false;
            }

            return true;
        }

        // Basic email validation
        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            // Basic validation: must contain @ and a dot after @
            int atIndex = email.IndexOf('@');
            if (atIndex <= 0 || atIndex == email.Length - 1)
                return false;

            int dotIndex = email.LastIndexOf('.');
            if (dotIndex <= atIndex || dotIndex == email.Length - 1)
                return false;

            return true;
        }

        // Get valid categories
        public string[] GetValidCategories()
        {
            return ValidCategories;
        }
    }
}
