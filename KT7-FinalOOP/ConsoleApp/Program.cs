using System;

namespace ConsoleApp
{
    class Program
    {
    
        static void Main(string[] args)
        {
            Car car = new Car("BMW", "M5", 9999, 5);
            Motorcicle mc = new Motorcicle("Kawasaki", "Cago", 2000, true);
            car.StartEngine();
            mc.StartEngine();

            Console.WriteLine();

            Console.WriteLine(car.GetInfo());

            Console.WriteLine();

            Console.WriteLine(mc.GetInfo());

            Console.WriteLine();
            
            car.Drive();
            mc.Drive();
            
        }
    } 

}