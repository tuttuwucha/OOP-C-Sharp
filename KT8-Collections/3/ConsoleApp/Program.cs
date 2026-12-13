using System;
using System.Collections.Generic;

namespace ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Queue<string> queue = new Queue<string>();
            Stack<string> history = new Stack<string>();
            Console.Clear();
            int choise;

            while (true)
            {
                Console.WriteLine("1. Добавить клиента в очередь\n2. Обслужить следующего клиента\n3. Показать текущую очередь\n4. Показать историю обслуживания\n5. Отменить последнее обслуживание\n6. Показать количество ожидающих клиентов\n0. Выйти из программы");
                try
                {
                    choise = Convert.ToInt32(Console.ReadLine());
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ошибка! Неверный формат данных\n");
                    continue;
                }
                Console.WriteLine();

                switch (choise)
                {
                    case 1:
                        Console.Write("Введите имя клиента: ");
                        string clientName = Console.ReadLine();
                        queue.Enqueue(clientName);
                        Console.WriteLine();
                        break;

                    case 2:
                        if (queue.Count > 0)
                        {
                            string servedClient = queue.Dequeue();
                            history.Push(servedClient);
                            Console.WriteLine($"Обслужен клиент: {servedClient}");
                        }
                        else
                        {
                            Console.WriteLine("Очередь пуста");
                        }
                        Console.WriteLine();
                        break;

                    case 3:
                        if (queue.Count > 0)
                        {
                            Console.Write("Текущая очередь:");
                            foreach (string client in queue)
                            {
                                Console.Write($" {client}");
                            }
                            Console.WriteLine();
                        }
                        else
                        {
                            Console.WriteLine("Очередь пуста");
                        }
                        Console.WriteLine();
                        break;

                    case 4:
                        if (history.Count > 0)
                        {
                            Console.Write("История обслуживания:");
                            foreach (string client in history)
                            {
                                Console.Write($" {client}");
                            }
                            Console.WriteLine();
                        }
                        else
                        {
                            Console.WriteLine("История обслуживания пуста");
                        }
                        Console.WriteLine();
                        break;

                    case 5:
                        if (history.Count > 0)
                        {
                            string lastServed = history.Pop();
                            // Ставим клиента в начало очереди: создаём новую очередь,
                            // добавляем его первым, а затем перекладываем остальных
                            Queue<string> tempQueue = new Queue<string>();
                            tempQueue.Enqueue(lastServed);
                            foreach (string client in queue)
                            {
                                tempQueue.Enqueue(client);
                            }
                            queue = tempQueue;
                            Console.WriteLine($"Обслуживание клиента {lastServed} отменено, он возвращён в начало очереди");
                        }
                        else
                        {
                            Console.WriteLine("История обслуживания пуста");
                        }
                        Console.WriteLine();
                        break;

                    case 6:
                        Console.WriteLine($"Количество ожидающих клиентов: {queue.Count}");
                        Console.WriteLine();
                        break;

                    case 0:
                        return;
                }
            }
        }
    }
}
