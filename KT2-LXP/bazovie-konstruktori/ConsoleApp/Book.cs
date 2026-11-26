using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }

        public Book()
        {
            Title = "Затычка";
            Author = "Затычка";
            Year = 2026;
        }

        public Book(string title, string author, int year)
        {
            Title = title;
            Author = author;
            Year = year;
        }

        public Book(string title, string author)
        {
            Title = title;
            Author = author;
            Year = 2024;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Title: {Title}\nAuthor: {Author}\nYear: {Year}");
        }
    }
}
