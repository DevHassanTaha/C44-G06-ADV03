namespace ConsoleApp13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Book> books = new List<Book>
            {
                new Book("978-3-16-148410-0", "C# Programming", new string[] { "John Doe", "Jane Smith" }, new DateTime(2020, 1, 1), 29.99m),
                new Book("978-1-23-456789-7", "Learning ASP.NET Core", new string[] { "Alice Johnson" }, new DateTime(2021, 5, 15), 39.99m),
                new Book("978-0-12-345678-9", "Mastering Entity Framework", new string[] { "Bob Brown", "Charlie White" }, new DateTime(2019, 8, 20), 49.99m)
            };
            LibraryEngine.ProcessBooks(books, BookFunctions.GetTitle);
            Console.WriteLine("--------------------------------------------------");
            LibraryEngine2.ProcessBooks(books, BookFunctions.GetAuthors);



        }
    }
}
