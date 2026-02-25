using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Demo_Session_01
{
    internal class Student
    {
        public string? Name { get; set; }

        public int Age { get; set; }


        
        public Student(string name, int age)
        {
            Name = name;
            Age = age;
        }

        //public Student(string name)
        //{
        //    Name = name;
        //}
        //public Student(int age)
        //{
        //    Age = age;
        //}

        #region CTOR Chaining
        public Student(int age): this ("Unknown", age)
        {
            
        }

        public Student(string name) : this(name, 15)
        {

        }

        #endregion
        public void displayInfo()
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}");
        }
    }
}
