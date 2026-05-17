using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelSystem.DataAccess
{
    public class DataAccessLayer
    {
        static void Main(string[] args)
        {
        }
        private static List<string> reservationRepo = new List<string>();

        public static void SaveReservationRecord(string reservationRecord)
        {
            reservationRepo.Add(reservationRecord);
        }

        public static List<string> GetReservationRepo()
        {
            return reservationRepo; 
        }
    }
}
