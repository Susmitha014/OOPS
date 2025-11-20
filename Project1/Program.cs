using System;

namespace OOPDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== CLASS & OBJECT ===");
            new ClassObjectDemo().Run();

            Console.WriteLine("\n=== ENCAPSULATION ===");
            new EncapsulationDemo().Run();

            Console.WriteLine("\n=== INHERITANCE ===");
            new InheritanceDemo().Run();

            Console.WriteLine("\n=== POLYMORPHISM ===");
            new PolymorphismDemo().Run();

            Console.WriteLine("\n=== ABSTRACTION ===");
            new AbstractionDemo().Run();

            Console.ReadLine();
        }
    }
}
