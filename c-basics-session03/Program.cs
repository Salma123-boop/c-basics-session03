using System;
using System.Text;

namespace CSharpAssignment02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Q01
            Console.WriteLine("--- Q01 ---");
            string title = "clean code";
            string upperTitle = title.ToUpper();
            Console.WriteLine(title);
            Console.WriteLine(upperTitle);

            // Q02
            Console.WriteLine("\n--- Q02 ---");
            string str1 = "Clean Code";
            string str2 = "Clean Code";
            Console.WriteLine(object.ReferenceEquals(str1, str2));

            // Q03
            Console.WriteLine("\n--- Q03 ---");
            StringBuilder sb = new StringBuilder();
            sb.Append("Book List");
            sb.Append(" - Updated");
            Console.WriteLine(sb.ToString());

            // Q04
            Console.WriteLine("\n--- Q04 ---");
            sb.Replace("Book List", "Library");
            Console.WriteLine(sb.ToString());

            // Q05
            Console.WriteLine("\n--- Q05 ---");
            string bookTitle = "Clean Code";
            int pages = 464;
            string sentence1 = "Book: " + bookTitle + ", Pages: " + pages;
            Console.WriteLine(sentence1);

            // Q06
            Console.WriteLine("\n--- Q06 ---");
            string sentence2 = $"Book: {bookTitle}, Pages: {pages}";
            Console.WriteLine(sentence2);

            // Q07
            Console.WriteLine("\n--- Q07 ---");
            string sentence3 = string.Format("Book: {0}, Pages: {1}", bookTitle, pages);
            Console.WriteLine(sentence3);

            // Q08
            Console.WriteLine("\n--- Q08 ---");
            int bookPages = 464;
            if (bookPages > 300)
            {
                Console.WriteLine("Long Book");
            }
            else
            {
                Console.WriteLine("Short Book");
            }

            // Q09
            Console.WriteLine("\n--- Q09 ---");
            bool isAvailable = true;
            if (bookPages > 300 && isAvailable)
            {
                Console.WriteLine("You can borrow this book");
            }

            // Q10
            Console.WriteLine("\n--- Q10 ---");
            string selectedTitle = "Refactoring";
            switch (selectedTitle)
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

            // Q11
            Console.WriteLine("\n--- Q11 ---");
            string sizeLabel = (bookPages > 300) ? "Long Book" : "Short Book";
            Console.WriteLine(sizeLabel);

            // Q12
            Console.WriteLine("\n--- Q12 ---");
            string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
            for (int i = 0; i < books.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {books[i]}");
            }

            // Q13
            Console.WriteLine("\n--- Q13 ---");
            int index = 0;
            while (index < books.Length)
            {
                Console.WriteLine(books[index]);
                index++;
            }

            // Q14
            Console.WriteLine("\n--- Q14 ---");
            int count = 0;
            do
            {
                Console.WriteLine("Checking book...");
                count++;
            } while (count < 3);

            // Q15
            Console.WriteLine("\n--- Q15 ---");
            foreach (string b in books)
            {
                Console.WriteLine(b);
            }

            // Q16
            Console.WriteLine("\n--- Q16 ---");
            foreach (string b in books)
            {
                if (b == "Refactoring")
                {
                    break;
                }
                Console.WriteLine(b);
            }

            // Q17
            Console.WriteLine("\n--- Q17 ---");
            foreach (string b in books)
            {
                if (b == "The Pragmatic Programmer")
                {
                    continue;
                }
                Console.WriteLine(b);
            }

            // Q18
            Console.WriteLine("\n--- Q18 ---");
            PrintFirstBook(books);
        }

        static void PrintFirstBook(string[] books)
        {
            if (books == null || books.Length == 0)
            {
                return;
            }
            Console.WriteLine(books[0]);
        }
    }
}