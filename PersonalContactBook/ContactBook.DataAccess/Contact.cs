using System;

namespace ContactBook.DataAccess
{
    public class Contact
    {
        public string ContactId { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Category { get; set; }

        public Contact()
        {
        }

        public Contact(string contactId, string name, string phone, string email, string category)
        {
            ContactId = contactId;
            Name = name;
            Phone = phone;
            Email = email;
            Category = category;
        }

        public override string ToString()
        {
            return $"{ContactId,-10} {Name,-25} {Phone,-15} {Email,-30} {Category,-15}";
        }
    }
}
