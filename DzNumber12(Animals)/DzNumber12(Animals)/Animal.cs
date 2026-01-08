using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DzNumber12_Animals_
{
    public class Animal
    {
        public virtual void MakeSound()
        {
            Console.WriteLine("Animal sound");
        }
        public virtual void Move()
        {
            Console.WriteLine("Moving in space");
        }
        public void Sleep() 
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("sleep");
            for (int i = 0; i < 3; i++) 
            {
                Thread.Sleep(700);
                Console.Write(".");
            }
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.DarkCyan;

        }   


    }
}
