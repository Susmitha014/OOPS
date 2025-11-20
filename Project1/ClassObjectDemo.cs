using System;

namespace OOPDemo
{
    public class Student
    {
        public string Name;
        public int RollNo;

        public void PrintStudent()
        {
            Console.WriteLine($"Student: {Name}, RollNo: {RollNo}");
        }
    }

    public class ClassObjectDemo
    {
        public void Run()
        {
            Student s1 = new Student();  // Object creation
            s1.Name = "John";
            s1.RollNo = 101;

            s1.PrintStudent();
        }
    }
}
