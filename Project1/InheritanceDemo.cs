using System;

namespace OOPDemo
{
    public class Vehicle
    {
        public void Start()
        {
            Console.WriteLine("Vehicle starting...");
        }
    }

    public class Car : Vehicle   // Inheritance
    {
        public void Drive()
        {
            Console.WriteLine("Car is driving...");
        }
    }

    public class InheritanceDemo
    {
        public void Run()
        {
            Car car = new Car();
            car.Start(); // inherited from Vehicle
            car.Drive();
        }
    }
}
