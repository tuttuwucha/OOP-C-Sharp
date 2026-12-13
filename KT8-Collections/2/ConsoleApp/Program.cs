using System;
using System.Collections;

namespace ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, string> dickt = new Dictionary<string, string>();
            Console.Clear();
            int choise;
            while (true)
            {
                Console.WriteLine("1. Добавить контакт\n2. Удалить контакт\n3. Найти контакт по имени\n4. Изменить номер телефона\n5. Вывести все контакты\n0. Выйти из программы");
                choise = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine();
                switch(choise){
                    case 1:
                        Console.Write("Введите имя: ");
                        string tempName = Console.ReadLine();
                        Console.Write("Введите номер: ");
                        string tempNumber = Console.ReadLine();
                        dickt.TryAdd(tempName, tempNumber);
                        Console.WriteLine();
                        break;
                    case 2:
                        Console.Write("Введите того, кто не заслуживает быть в вашей телефонной книге: ");
                        string tempRemove = Console.ReadLine();
                        dickt.Remove(tempRemove);
                        Console.WriteLine();
                        break;
                    case 3:
                        Console.Write("Введите имя: ");
                        string tempFind = Console.ReadLine();
                        if (dickt.TryGetValue(tempFind, out string foundNumber))
                        {
                            Console.WriteLine($"Номер: {foundNumber}");
                        }
                        else
                        {
                            Console.WriteLine("Контакт не найден");
                        }
                        Console.WriteLine();
                        break;
                    case 4:
                        Console.Write("Введите имя: ");
                        string tempKey = Console.ReadLine();
                        if (dickt.ContainsKey(tempKey))
                        {
                            Console.Write("Введите новый номер: ");
                            string newNumber = Console.ReadLine();
                            dickt[tempKey] = newNumber;
                        }
                        else
                        {
                            Console.WriteLine("Такого номера нет");
                        }
                        Console.WriteLine();
                        break;
                    case 5:
                        foreach(var (name, number) in dickt){
                            Console.WriteLine($"{name}: {number}");
                        }
                        Console.WriteLine();
                        break;
                    case 0:
                        return;
                }
            }
        }
    }
}