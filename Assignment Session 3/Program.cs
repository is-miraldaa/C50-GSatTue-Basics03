using System.Security.Cryptography;
using System.Text;

namespace Assignment_Session_3
{
    #region Q1
    /*Declare string title = "clean code";. Call title.ToUpper() and store it in a new variable upperTitle. Print
    both title and upperTitle to show that title did not change.*/

    //internal class Program
    //{

    //static void Main(string[] args)
    //{

    //    string title = "clean code";
    //    string UpperTitle = title.ToUpper();
    //    Console.WriteLine(title);
    //    Console.WriteLine(UpperTitle);

    //}

    //}
    #endregion

    #region Q2
    /* Declare two separate string variables, both set to the literal "Clean Code". Use ReferenceEquals()
    to check if they point to the same object in memory.*/

    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        string s1 = "Clean Code";
    //        string s2 = "Clean Code";

    //        Console.WriteLine(object.ReferenceEquals(s1,s2));
    //    }
    //}
    #endregion

    #region Q3
    /* Create a StringBuilder, Append() the text "Book List", then Append() " - Updated" onto the same
    object. Print the final result.*/

    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        StringBuilder sb = new StringBuilder();
    //        sb.Append("Book List");
    //        sb.Append(" - Updated");

    //        Console.WriteLine(sb);
    //    }
    //}
    #endregion

    #region Q4
    /* Using the StringBuilder from the question above, use Replace() to change "Book List" into "Library".
    Print the result.*/

    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        StringBuilder sb = new StringBuilder();
    //        sb.Append("Book List");
    //        sb.Append(" - Updated");

    //        sb.Replace("Book List", "Library");

    //        Console.WriteLine(sb);
    //    }
    //}
    #endregion

    #region Q5
    /* Given string title = "Clean Code"; and int pages = 464;, build the sentence "Book: Clean Code,
    Pages: 464" using the + operator.*/

    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        string title = "clean code";
    //        int pages = 464;

    //        Console.WriteLine("Book: " +title+ "pages: "+ pages);
    //    }
    //}
    #endregion

    #region Q6
    /* Build the same sentence as above, but using string interpolation ($"...").*/

    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        string title = "clean code";
    //        int pages = 464;

    //        Console.WriteLine($"Book: {title},Pages: :{pages}");
    //    }
    //}
    #endregion

    #region Q8
    /* Given int pages = 464;, write an if / else statement that prints "Long Book" if pages is greater than
    300, otherwise prints "Short Book". */

    //internal class Program
    //       {
    //        static void Main (string[] args)
    //                 {
    //                  int pages = 464;

    //                  if (pages > 300) 
    //                  Console.WriteLine("Long Book");
    //                  else
    //                  Console.WriteLine("short Book");
    //                     }
    //       }
    #endregion

    #region Q9
    /* Given int pages = 464; and bool isAvailable = true;, print "You can borrow this book" only if pages is
    greater than 300 and isAvailable is true. Use the && operator. */

    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        int pages = 464;
    //        bool isAvailable = true;

    //        if (pages > 300 && isAvailable == true)
    //            Console.WriteLine("You can borrow this book");
    //    }
    //}
    #endregion

    #region Q10
    /* Given string title = "Refactoring";, write a switch statement that prints "Great choice!" if the title is
    "Clean Code", "Nice pick!" if it's "Refactoring", and "Never heard of it" for anything else. */

    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        string title = "Refactoring";

    //        if (title == "clean code")
    //            Console.WriteLine("Great Choice!");

    //        else if (title == "Refactoring")
    //            Console.WriteLine("Nice Pick!");

    //        else Console.WriteLine("Never heard of it");
    //    }
    //}
    #endregion

    #region Q11
    /* Given int pages = 464;, use the ternary operator to store "Long Book" or "Short Book" into a
    variable sizeLabel (same rule as question 8: long if pages > 300).*/

    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        int pages = 464;
    //        string sizeLabel = (pages > 300 ? "Long Book" : "Short Book");
    //        Console.WriteLine(sizeLabel);
    //    }
    //}
    #endregion

    #region Q12
    /* Given string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };, use a for loop
    to print each book with its position number, like 1. Clean Code.*/

    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        string[] books = { "Clean Code", "The Progmatic Program", "Refactoring" };

    //        for (int i = 0; i < books.Length; i++)
    //        {
    //            Console.WriteLine(books[i]);
    //        }
    //    }
    //}
    #endregion

    #region Q13
    /* Using the same books array, use a while loop to print every book title. */

    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        string[] books = { "Clean Code", "The Progmatic Program", "Refactoring" };
    //        int i = 0;
    //        while (i < books.Length)
    //        {
    //            Console.WriteLine(books[i]);
    //        }
    //        i++;
    //    }
    //}
    #endregion

    #region Q14
    /* Write a do-while loop that prints "Checking book..." exactly 3 times.*/

    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        int i = 0;

    //        do
    //        {
    //            Console.WriteLine("Checking Book ...");
    //            i++;
    //        }
    //        while (i < 3);
    //    }
    //}
    #endregion

    #region Q15
    /* Using the same books array, use a foreach loop to print every book title.*/


    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        string[] books = { "Clean Code", "The Progmatic Program", "Refactoring" };

    //        foreach (string book in books)
    //        {
    //            Console.WriteLine(book);
    //        }
    //    }
    //}
    #endregion

    #region Q16
    /*Using the same books array, loop through it and print each title, but stop completely (break) once
    you reach "Refactoring".*/

    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        string[] books = { "Clean Code", "The Progmatic Program", "Refactoring" };

    //        for (int i = 0; i < books.Length; i++)
    //        {
    //            Console.WriteLine(books[i]);

    //            if (books[i] == "Refactoring")
    //                break;
    //        }
    //    }
    #endregion

    #region Q17
    /* Using the same books array, print every title except "The Pragmatic Programmer" (skip it with
    continue, don't stop the loop).*/

    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        string[] books = { "Clean Code", "The Progmatic Program", "Refactoring" };

    //        for (int i = 0; i < books.Length; i++)
    //        {
    //            if (books[i] == "The Pragmatic Programmer")
    //                continue;

    //            Console.WriteLine(books[i]);
    //        }
    //    }
    //}
    #endregion

}