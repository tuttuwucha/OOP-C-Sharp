using System;

namespace ConsoleApp
{
    class Program
    {
        public static void Swap(ref int a, ref int b)
        {
            int temp = a;
            a = b;
            b = temp;
        }
    
        static void Main(string[] args)
        {
            
            int a = 10;
            int b = 20;
            Swap(ref a, ref b);
            Console.WriteLine(a + " " + b);
        }
    } 

}