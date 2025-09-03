using System;

namespace Exercise3
{
   
    class Vehicle
    {
        public string Brand { get; set; }

        public Vehicle(string brand) // learn.2025
        {
            Brand = brand;
        }

        public virtual void Drive()
        {
            Console.WriteLine($"The {Brand} vehicle is driving...");
        }
    }

    // Derived class Car
    class Car : Vehicle
    {
        public Car(string brand) : base(brand) { }

        public override void Drive()
        {
            Console.WriteLine($"The {Brand} car is driving .");
        }
    }

    // Derived class Bike
    class Bike : Vehicle
    {
        public Bike(string brand) : base(brand) { }

        public override void Drive()
        {
            Console.WriteLine($"The {Brand} bike is zooming .");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Vehicle myVehicle;

            myVehicle = new Car("Toyota");
            myVehicle.Drive();

            myVehicle = new Bike("Yamaha");
            myVehicle.Drive();

            // Optional: plain Vehicle
            myVehicle = new Vehicle("Generic");
            myVehicle.Drive();
        }
    }
}

//Microsoft learn,2025 abstract (C# Reference), 20 August 2025 [online] available: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/abstract 