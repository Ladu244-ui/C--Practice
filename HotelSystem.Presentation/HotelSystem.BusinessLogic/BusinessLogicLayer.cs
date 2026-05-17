using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using HotelSystem.DataAccess;

namespace HotelSystem.BusinessLogic
{
    public class BusinessLogicLayer
    {
        static void Main(string[] args)
        {
        }

        public static string GenerateReservationCode(string firstName,string lastName, string branchCode, string roomType, string date)
        {
            string month = date.Substring(2, 4);
            string year = date.Substring(4);
            string reservationCode;
            string roomTypeCode;
            firstName.Trim().ToUpper();
            lastName.Trim().ToUpper();
            branchCode.Trim().ToUpper();
            roomTypeCode = roomType.ToUpper();


            if(roomType.ToUpper() == "STANDARD")
            {
                roomTypeCode = "STD";
            }
            else if (roomType.ToUpper() == "DELUXE")
            {
                roomTypeCode = "DLX";
            }
            else if (roomType.ToUpper() == "SUITE")
            {
                roomTypeCode = "STE";
            }
            else
            {
               return "INVALID ROOMTYPE";
            }

            reservationCode = branchCode+roomTypeCode+firstName.Substring(0,1)+lastName.Substring(0,1)+month+year;
            reservationCode = reservationCode.Trim().ToUpper();
            string reservationRecord = $"{branchCode}, {firstName}, {lastName}, {roomType}, {date}, {reservationCode}";
            DataAccessLayer.SaveReservationRecord(reservationRecord);
            return $"Reservation created successfully: <{reservationCode}>";


        }

        public static List<string> GetAllReservationRecords()
        {
            return DataAccessLayer.GetReservationRepo();
        }
    }
}
