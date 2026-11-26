using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            
            Book b1 = new Book();
            Book b2 = new Book("Мифы Ктулху", "Говард Лавкрафт", 1926);
            Book b3 = new Book("Проект Аве Мария", "Энди Вейер");

            b1.DisplayInfo();
            Console.WriteLine();
            b2.DisplayInfo();
            Console.WriteLine();
            b3.DisplayInfo();

            
        }
    }
}
