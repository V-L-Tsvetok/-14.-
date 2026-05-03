using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задача_1
{
    class Dog : Animal
    {
        public override string Name { get; set; }

        public Dog()
            : base("Собака")
        {
        }
        public override void Say()
        {
            Console.WriteLine("Гав");
        }
    }
}
