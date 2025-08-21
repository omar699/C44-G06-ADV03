using System;
using System.Collections.Generic;

namespace ass3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Book> books = new List<Book>
            {
                new Book("111", "C# Basics", new string[] { "omar" }, new DateTime(2020, 1, 1), 150),
                new Book("222", "Advanced C#", new string[] { "ahmed", "mohamed" }, new DateTime(2021, 5, 15), 250),
                new Book("333", "Database", new string[] { "hesham", "mostafa" }, new DateTime(2019, 7, 10), 300)
            };

            
            
            Library.ProcessBooks(books, BookFunctions.GetTitle);
            Library.ProcessBooks(books, BookFunctions.GetAuthors);
            Library.ProcessBooks(books, BookFunctions.GetPrice);



        }


    }

    
    


}
