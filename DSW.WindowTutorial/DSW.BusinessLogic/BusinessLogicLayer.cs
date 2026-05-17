using DSW.DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DSW.BusinessLogic
{
    public static class User
    {
        public static string userName;
        public static string name;
        public static string surname;
    }

    public static class Session
    {
        public static bool IsLoggedIn; // True if a user is logged in, false otherwise

        public static void Login()
        {
            IsLoggedIn = true;
        }

        public static void Logout()
        {
            User.userName = null;
            User.name = null;
            User.surname = null;

            IsLoggedIn = false;
        }
    }

    public class BusinessLogicLayer
    {
        //public static int GetUserCount()
        //{
        //    return DataAccessLayer.LoadUsers().Count;
        //}

        public static bool Login(string username, string password)
        {
            List<string> users = DataAccessLayer.LoadUsers();

            foreach (string userRecord in users)
            {
                string[] userParts = userRecord.Split(',');

                string fileUsername = userParts[0].Trim();
                string fileName = userParts[1].Trim();
                string fileSurname = userParts[2].Trim();
                string filePassword = userParts[3].Trim();

                if (fileUsername == username.Trim() &&
                    filePassword == password.Trim())
                {
                    // Store matched user's details in session
                    User.userName = fileUsername;
                    User.name = fileName;
                    User.surname = fileSurname;

                    // Mark session as active
                    Session.Login();
                    return true;
                }
            }

            // No matching record found
            return false;
        }

        public static List<string> GetMyTickets()
        {
            List<string> myTickets = new List<string>();

            List<string> allTickets = DataAccessLayer.LoadTickets();

            foreach (string ticketRecord in allTickets)
            {
                string[] ticketParts = ticketRecord.Split(',');

                string ticketUsername = ticketParts[1]; // Username field

                // Only add ticket if it belongs to the logged-in user
                if (ticketUsername == User.userName)
                {
                    myTickets.Add(ticketRecord);
                }
            }

            return myTickets;
        }

        public static List<string> GetAllTickets()
        {
            return DataAccessLayer.LoadTickets();
        }

        public static bool IsValidPriority(string priority)
        {
            return priority == "Low" ||
                   priority == "Medium" ||
                   priority == "High";
        }

        public static string CreateTicket(string description, string priority)
        {
            if (!Session.IsLoggedIn)
                return "Please login first";

            if (string.IsNullOrWhiteSpace(description))
                return "Description cannot be empty";

            if (!IsValidPriority(priority))
                return "Invalid priority (Low/Medium/High only)";

            string newTicketId = GenerateTicketId();

            // Build the ticket record in the correct format
            string newTicketRecord =
                $"{newTicketId},{User.userName},{description},{priority},Open";

            // Save the new ticket to file
            DataAccessLayer.AddTicket(newTicketRecord);

            return "Ticket created successfully";
        }

        public static string GenerateTicketId()
        {
            List<string> tickets = DataAccessLayer.LoadTickets();

            int highestNumber = 0;

            foreach (string ticketRecord in tickets)
            {
                string[] ticketParts = ticketRecord.Split(',');

                try
                {
                    // Strip the "T" prefix and parse the numeric part
                    string numericPart = ticketParts[0].Replace("T", "");
                    int ticketNumber = int.Parse(numericPart);

                    // Track the highest number found
                    if (ticketNumber > highestNumber)
                        highestNumber = ticketNumber;
                }
                catch
                {
                    // Ignore any records with invalid ticket IDs
                }
            }

            // Increment highest number to get next available ID
            int nextNumber = highestNumber + 1;

            //Format valid ID
            return "T" + nextNumber.ToString("D3");
        }
    }
}
