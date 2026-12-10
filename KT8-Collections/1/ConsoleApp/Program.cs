using System;
using System.Collections;

namespace ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            List<int> list = new List<int>();
            while(!(list.Count() == 10))
            {
                int temp;
                Console.WriteLine($"Введите {list.Count() + 1}е число: ");
                try
                {
                    temp = Convert.ToInt32(Console.ReadLine());
                    list.Add(temp);
                }
                catch(FormatException)
                {
                    Console.WriteLine("Ошибка! Неверный формат данных");
                }
            }
            Console.Write($"Исходный список:");
            foreach(int item in list){
                Console.Write($" {item}");
            }
            Console.WriteLine();
            Console.WriteLine($"Максимум: {list.Max()}");
            Console.WriteLine($"Минимум: {list.Min()}");
            Console.WriteLine($"Среднее значение: {list.Average()}");
            
            Console.Write($"Итоговый список:");
            list.RemoveAll(x => x % 2 == 0);
            list.Sort();
            foreach(int item in list){
                Console.Write($" {item}");
            }
            Console.WriteLine();
        }
    }
}