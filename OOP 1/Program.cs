using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //PART 1
           Person p1=new Person();
            p1.Name = "ahmed";
           Person p2 = p1;
            p2.Name = "mohamed";
            Console.WriteLine(p1.Name);

            ///q2
            Student s = new Student();

            s.Name = "Ali"; // public 
                            // s.Age = 20;   error =>private

            s.SetAge(20);
            s.PrintAge();

        }
        //Q1
        //class copy referance
        // struct : coopy value 
        class Person
        {
            public string Name;
        }

        struct Car
        {
            public string Model;
        }

        //////////////////q2
        ///
        class Student
{
    public string Name;
    private int Age;

    public void SetAge(int a)
    {
        Age = a;
    }

    public void PrintAge()
    {
        Console.WriteLine(Age);
            }




            ///////////q3
            /// 1 Open Visual Studio
            //2️ Click on Create a new project
            //3️ Select Class Library
            //4️ Select C# Language
            //5️ Enter the project name
            //6️ Click Create

            //Example


            //        namespace MathLibrary
            //{
            //    public class Calculator
            //    {
            //        public int Add(int a, int b)
            //        {
            //            return a + b;
            //        }
            //    }
            ////////// q4 
            //////////Class Library :=>It is a project that contains classes and methods that can be used in other projects
            ///why :=>Code Reusability
//2️ Organizing the Large Project
//3️ Dividing the Project into Parts
//4️ Facilitating Maintenance and Development

        }
    }
}
