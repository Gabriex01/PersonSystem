using System;

namespace SistemaPessoa
{
    public class Person
    {
        private string Name { get; set; }
        private int Age { get; set; }

        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public void DisplayData()
        {
            Console.WriteLine($"Name: {Name}, age: {Age}");
        }

        public void Major()
        {
            if (Age >= 18)
            {
                Console.WriteLine("You are a major");
            }
            else
            {
                Console.WriteLine("You are not a major");
            }
        }
    }
}