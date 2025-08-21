using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ass3
{
    public delegate string BookDelegate(Book B);

    public class Library
    {
        //public static void ProcessBooks(List<Book> list, BookDelegate fPtr)
        //{
        //    foreach (Book B in list)
        //    {
        //        Console.WriteLine(fPtr(B));
        //    }
        //}

        public static void ProcessBooks(List<Book> bList, Func<Book, string> fPtr)
        {
            foreach (Book B in bList)
            {
                Console.WriteLine(fPtr(B));
            }
        }

        

    }
}
