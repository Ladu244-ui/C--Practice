using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DSW.DataLayer;

namespace DSW.BusinessLogic
{
    public class BusinessLogicAcess
    {
        static void Main(string[] args)
        {
        }
        public static string createEmail(string firstName, string lastName, string choice)
        {
            string email = " ";
            if (choice == "1")
            {
                //acedemic staff email format
                email = $"{firstName.Substring(0, 1)}{lastName}@uj.ac.za";
                email = email.ToLower();
                DSW.DataLayer.DataAccess.AddEmailtoList(email);
                return $"Email Created Succesfully: {email}";


            }
            else if (choice == "2")
            {
                //administrative staff email format
                email = $"{firstName}{lastName.Substring(0, 1)}@uj.ac.za";
                email = email.ToLower();
                DSW.DataLayer.DataAccess.AddEmailtoList(email);
                return $"Email Created Succesfully: {email}";

            }
            else
            {
                return "Invalid choice. Please select either (1) for academic staff or (2) for administrative staff.";
            }
            

        }
        public static List<string> GetEmailList()
        {
            List<string> list =  DSW.DataLayer.DataAccess.GetEmail();

            return list;
        }
    }
}
