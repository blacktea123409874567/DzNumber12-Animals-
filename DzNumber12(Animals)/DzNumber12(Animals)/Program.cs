using DzNumber12_Animals_;

class Program
{
    static void Main(string[] args)
    {
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Animal[] animals = { new Lion (), new Fish() ,new Bird() };

        foreach (var animal in animals) 
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(animal+":");
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            animal.MakeSound();
            animal.Move();
            animal.Sleep();
        }

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        Console.WriteLine("   Эксперимент с new и override: \n при Animal animalLion = new Lion(); ");

        Console.WriteLine();
        Console.WriteLine();


        Animal animalLion = new Lion();
        animalLion.Sleep();
        Console.WriteLine("   при Lion lion = new Lion();");
        Lion lion = new Lion();
        lion.Sleep();
    }
}