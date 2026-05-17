using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Tutorial1b
{
    abstract class  Vehicle
    {
        private string brand;
        private string registrationNumber;

        public Vehicle(string brand, string registrationNumber)
        {
            this.brand = brand;
            this.registrationNumber = registrationNumber;
        }

        public string getBrand()
        {
            return brand;
        }

        public abstract decimal calculateRentalCost();
    }

    class Car:Vehicle
    {
        private decimal dailyRate;
        private int numberOfDays;

        public Car(string brand, string registrationNumber, decimal dailyRate, int numberOfDays) : base (brand,registrationNumber)
        {
                       this.dailyRate = dailyRate;
                       this.numberOfDays = numberOfDays;
            

        }
        public override decimal calculateRentalCost()
        {
            return dailyRate * numberOfDays;
        }

    }

    class Motorbike : Vehicle
    {
        private decimal dailyRate;
        private int numberOfHours;
        public Motorbike(string brand, string registrationNumber, decimal dailyRate, int numberOfHours) : base(brand, registrationNumber)
        {
            this.dailyRate = dailyRate;
            this.numberOfHours = numberOfHours;
        }
        public override decimal calculateRentalCost()
        {
            return (dailyRate * numberOfHours + 1.2m);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("enter the number of people");
            int count = int.Parse(Console.ReadLine());

            List<Vehicle> list = new List<Vehicle>();

            for (int i = 0; i < count ; i++)
            {
                Console.WriteLine("Enter the type of vehicle (Car/Motorbike):");
                string vehicleType = Console.ReadLine();

                Console.WriteLine("Enter brand:");
                string brand = Console.ReadLine();

                Console.WriteLine("Enter registration number:");
                string registrationNumber = Console.ReadLine();

                Console.WriteLine("Enter daily rate:");
                decimal dailyRate = decimal.Parse(Console.ReadLine());

                if (vehicleType.ToLower() == "car")
                {
                    Console.WriteLine("Enter number of days:");
                    int numberOfDays = int.Parse(Console.ReadLine());
                    list.Add(new Car(brand, registrationNumber, dailyRate, numberOfDays));
                }
                else if (vehicleType.ToLower() == "motorbike")
                {
                    Console.WriteLine("Enter number of hours:");
                    int numberOfHours = int.Parse(Console.ReadLine());
                    list.Add(new Motorbike(brand, registrationNumber, dailyRate, numberOfHours));
                }
                else
                {
                    Console.WriteLine("Invalid vehicle type. Skipping...");
                    i--;
                }
            }

            foreach (Vehicle v in list)
            {
                Console.WriteLine("Brand: " + v.getBrand() + ", Rental Cost: " + v.calculateRentalCost());
            }
        }
    }
}
