using SistemaPessoa;

namespace PersonSystem
{
    class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Write your name");
            string name = Console.ReadLine();
            Console.WriteLine("Now, write your age");
            int age = int.Parse(Console.ReadLine());

            Person person = new Person(name, age);

            Console.WriteLine("\n");
            Console.WriteLine("---------Display Data---------");
            person.DisplayData();
            person.Major();
        }
    }
}

