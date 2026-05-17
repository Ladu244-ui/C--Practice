using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DSW.DataAccess
{
    public class DataAccessLayer
    {
        public static string usersFilePath = "./users.txt";
        public static string ticketsFilePath = "./tickets.txt";

        public static List<string> LoadUsers()
        {
            List<string> usersList = new List<string>();

            if (!File.Exists(usersFilePath))
                return usersList;


            using (StreamReader reader = new StreamReader(usersFilePath))
            {
                reader.ReadLine(); // Skip header line 

                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] userParts = line.Split(',');

                    // Only add record if it has exactly 4 fields
                    if (userParts.Length == 4)
                    {
                        usersList.Add(line);
                    }
                }
            }

            return usersList;
        }

        public static List<string> LoadTickets()
        {
            List<string> ticketsList = new List<string>();

            if (!File.Exists(ticketsFilePath))
                return ticketsList;

            using (StreamReader reader = new StreamReader(ticketsFilePath))
            {
                reader.ReadLine(); // Skip header line 

                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] ticketParts = line.Split(',');

                    //string TicketId = ticketParts[0];


                    // Only process records with exactly 5 fields
                    if (ticketParts.Length == 5)
                    {

                        if (!string.IsNullOrWhiteSpace(ticketParts[0]) && // TicketId
                            !string.IsNullOrWhiteSpace(ticketParts[1]) && // Username
                            !string.IsNullOrWhiteSpace(ticketParts[2]) && // Description
                            !string.IsNullOrWhiteSpace(ticketParts[3]) && // Priority
                            !string.IsNullOrWhiteSpace(ticketParts[4]))   // Status
                        {
                            ticketsList.Add(line);
                        }
                    }
                }
            }

            return ticketsList;
        }

        public static void AddTicket(string newTicketRecord)
        {
            // Open file in append mode (true = append, not overwrite)
            using (StreamWriter writer = new StreamWriter(ticketsFilePath, true))
            {
                writer.WriteLine(); // Ensure new record starts on a fresh line
                writer.Write(newTicketRecord);
            }
        }

        public static void SaveAllTickets(List<string> updatedTickets)
        {
            // Open file in overwrite mode (false = overwrite)
            using (StreamWriter writer = new StreamWriter(ticketsFilePath, false))
            {
                // Write header line first
                writer.WriteLine("TicketId,Username,Description,Priority,Status");

                foreach (string ticketRecord in updatedTickets)
                {
                    writer.WriteLine(ticketRecord);
                }
            }
        }
    }
}
