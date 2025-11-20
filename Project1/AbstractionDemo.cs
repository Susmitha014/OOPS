using System;

namespace OOPDemo
{
    public abstract class Shape
    {
        public abstract void Draw();   // abstract method
    }

    public class Circle : Shape
    {
        public override void Draw()
        {
            Console.WriteLine("Drawing Circle...");
        }
    }

    public class AbstractionDemo
    {
        public void Run()
        {
            Shape shape = new Circle();
            shape.Draw();
        }
    }
}
