using System;

namespace Lab3SebastienR
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Smartphone Lab 3 ===");

            Smartphone phone1 = new Smartphone();
            phone1.Brand = "Apple";
            phone1.Model = "iPhone 15";
            phone1.BatteryLevel = 45;

            phone1.ShowInfo();
            phone1.ChargeBattery(30);
            phone1.ShowInfo();

            Console.WriteLine();

            Smartphone phone2 = new Smartphone("Samsung", "Galaxy S24", 80);

            phone2.ShowInfo();
            phone2.ChargeBattery(25);
            phone2.ShowInfo();
        }
    }
}
