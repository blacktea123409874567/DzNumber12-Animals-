using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DzNumber12_Animals_
{
    public class Bird : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("chirik chirik");
        }
        public override void Move()
        {
            Console.WriteLine("fly");
        }
        public override string ToString()
        {
            return "Bird";
        }
    }
}
