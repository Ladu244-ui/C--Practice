using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DSW.DataLayer
{
    public class DataAccess
    {
        static void Main(string[] args)
        {
        }

        public static List<string> emailList = new List<string>();
        public static void AddEmailtoList(string email)
        {
            emailList.Add(email);
        }

        public static List<string> GetEmail() 
        { 
            return emailList;
        }

      
    }
}
