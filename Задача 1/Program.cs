using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задача_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cat cat = new Cat();
            cat.ShowInfo();
            Console.WriteLine();
            Dog dog = new Dog();
            dog.ShowInfo();
            Console.ReadKey();
        }
    }
}
