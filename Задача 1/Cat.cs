using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задача_1
{
    class Cat : Animal
    {
        public override string Name { get; set; }

        public Cat() 
            : base("Кошка")
        { 
        }
        public override void Say()
        {
            Console.WriteLine("Мяу");
        }
    }
}
