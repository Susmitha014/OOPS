using System;

namespace OOPDemo
{
    // Compile-time polymorphism → Method Overloading
    public class Calculator
    {
        public int Add(int a, int b)
        {
            return a + b;
        }

        public int Add(int a, int b, int c)   // Overloaded method
        {
            return a + b + c;
        }
    }

    // Runtime polymorphism → Method Overriding
    public class Animal
    {
        public virtual void Sound()
        {
            Console.WriteLine("Animal makes sound.");
        }
    }

    public class Dog : Animal
    {
        public override void Sound()
        {
            Console.WriteLine("Dog barks.");
        }
    }

    public class PolymorphismDemo
    {
        public void Run()
        {
            Calculator calc = new Calculator();
            Console.WriteLine("Add two numbers: " + calc.Add(5, 10));
            Console.WriteLine("Add three numbers: " + calc.Add(2, 4, 6));

            Animal a = new Dog();  // Upcasting
            a.Sound();             // Runtime polymorphism
        }
    }
}
