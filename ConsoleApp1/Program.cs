//Assignment
//Q1
/*
class Program
{
    static void Main()
    {
        int pages = 464;
        if (pages > 300)
        {
            Console.WriteLine("Long Book");
        }
        else
        {
            Console.WriteLine("Short Book");
        }
    }
}*/
/*
  using System;

class Program
{
    static void Main()
    {
        int pages = 464;
        bool isAvaliable = true;
        if (pages > 300 && isAvaliable)
        {
            Console.WriteLine("You can borrow this book");
        }
    }
}*/
/*
using System;

class Program
{
    static void Main()
    {
        string title = "Refactoring";

        switch (title)
        {
            case "Clean Code":
                Console.WriteLine("Great choice!");
                break;

            case "Refactoring":
                Console.WriteLine("Nice pick!");
                break;

            default:
                Console.WriteLine("Never heard of it");
                break;
        }
    }
}
 */
/*
using System;

class Program
{
    static void Main()
    {
        int pages = 464;
        string sizeLabel = (pages > 300) ? "Long Book" : "Short Book";
    }
}
*/

/*using System;
class Program
{
    static void Main()
    {
        string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
        for (int i = 0; i < books.Length; i++)
        {
            Console.WriteLine($"{i + 1}.{books[i]}");
        }
    }
}
*/
/*
  using System;
class Program
{
    static void Main()
    {
        string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
        int i = 0;
        while (i < books.Length)
        {
            Console.WriteLine(books[i]);
            i++;
        }
    }
}
*/

/*using System;
class Program
{
    static void Main()
    {
        int j = 0;
        do
        {
            Console.WriteLine("Checking book...");
            j++;
        }
        while (j < 3);


        }
}
*/
/*
using System;
class Program
{
    static void Main()
    {
        string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
        foreach (string book in books)
        {
            Console.WriteLine(book);
        }
    }
}
*/
/*
 
 using System;
class Program
{
    static void Main()
    {
        string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
        foreach (string book in books)
        {
            Console.WriteLine(book);
            if (book == "Refactoring")
                break;
        } 
    }
}
*/
/*
 
using System;
class Program
{
    static void Main()
    {
        string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
        for (int i = 0; i < books.Length; i++)
        {
            
            if (books[i] == "The Pragmatic Programmer")
            {
                continue;
            }
            
            Console.WriteLine(books[i]);
        }
    }
}
*/
/*
 
using System;
class Program
{

    static void PrintFirstBook()
    {
        string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
        if (books.Length == 0)
        {
            return;
        }
        Console.WriteLine(books[0]);

    }
    static void Main()
    {
        PrintFirstBook();
    }
}
*/

