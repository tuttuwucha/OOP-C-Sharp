using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    class Program
    {
        static void ResetPersonWithoutRef(Person? p)
        {
            p = null;
            Console.WriteLine("Внутри ResetPersonWithoutRef: person установлен в null.");
        }

        static void ResetPersonWithRef(ref Person p)
        {
            p.Name = null;
            p.Age = null;
            p = null;
            Console.WriteLine("Внутри ResetPersonWithRef: person установлен в null.");
        }

        static void Main(string[] args)
        {
            Person? person1 = new Person("Избашко", 30);
            Person? person2 = new Person("ксайлов", 25);
            Console.WriteLine($"Исходные данные:\nName: {person1.Name}, Age: {person1.Age}");
            Console.WriteLine($"Name: {person2.Name}, Age: {person2.Age}");
            Console.WriteLine();
            Console.WriteLine("--- Попытка сброса БЕЗ ref ---");
            ResetPersonWithoutRef(person1);
            Console.WriteLine($"person1 не null: Name: {person1.Name}, Age: {person1.Age}");
            Console.WriteLine();
            Console.WriteLine("--- Попытка сброса С ref ---");
            ResetPersonWithRef(ref person2);
            Console.WriteLine($"person2 is null : Name: null, Age: null;");


        }
    }
}