using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DzNumber12_Animals_
{
    public class Fish : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("bool bool");
        }
        public override void Move()
        {
            Console.WriteLine("sweam");
        }
        public override string ToString()
        {
            return "Fish";
        }
    }
}
