using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DzNumber12_Animals_
{
    public class Lion : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("raaav");
        }

        public override void Move()
        {
            Console.WriteLine("walk");
        }
        public new void Sleep()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("can't sleep");
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.White;
        }
        public override string ToString()
        {
            return "Lion";
        }
    }
}
