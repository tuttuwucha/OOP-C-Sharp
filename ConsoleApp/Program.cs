using System;
using System.Linq;
using System.Collections;

namespace ConsoleApp
{
    class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Изначанльное");
            List<int> iznachalnoe = new List<int>(25);
            Random rnd = new Random();
            for(int i = 0; i < 25; i++)
            {
                iznachalnoe.Add(rnd.Next(1, 26));
            }
            Console.WriteLine(string.Join(",", iznachalnoe));
            Console.WriteLine();

            Console.WriteLine("задание 3");
            List<int> zad3 = iznachalnoe.OrderByDescending(x => x).ToList();
            Console.WriteLine(string.Join(",", zad3));
            Console.WriteLine();

            Console.WriteLine("задание 4");
            List<int> zad4 = iznachalnoe.Where(x => x % 2 == 0).ToList();
            int sum4 = zad4.Sum();
            Console.WriteLine(sum4);
            Console.WriteLine();

            Console.WriteLine("задание 5");
            List<int> zad5 = iznachalnoe.Select(x => x*x).ToList();
            Console.WriteLine(string.Join(",", zad5));
            Console.WriteLine();

            Console.WriteLine("задание 6");
            List<int> zad6 = iznachalnoe.OrderByDescending(x => x).Take(3).ToList();
            Console.WriteLine(string.Join(",", zad6));
            Console.WriteLine();

            Console.WriteLine("задание 7");
            int zad7 = iznachalnoe.Count(x => !(x % 2 == 0));
            Console.WriteLine(zad7);
            Console.WriteLine();

            Console.WriteLine("задание 8яе");
            int zad8 = iznachalnoe.FirstOrDefault(x => x > 10);
            Console.WriteLine(zad8);
            Console.WriteLine();
        }
    }
}