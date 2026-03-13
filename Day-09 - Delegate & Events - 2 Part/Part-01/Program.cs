namespace Part_01;

class Program
{
    static void Main(string[] args)
    {
        List<Book> books = new List<Book>
        {
            new Book("978-0134685991", "Effective Java", ["Joshua Bloch"], new DateTime(2018, 1, 6),
                45.99m),

            new Book("978-0596009205", "Head First Design Patterns",
                ["Eric Freeman", "Elisabeth Robson"], new DateTime(2004, 10, 25), 39.99m),

            new Book("978-0132350884", "Clean Code", ["Robert C. Martin"], new DateTime(2008, 8, 1),
                42.50m)
        };

        LibraryEngine.ProcessBooks(books, BookFunctions.GetTitle);

        LibraryEngine.ProcessBooksWithFunc(books, BookFunctions.GetAuthors);

        BookDelegate getISBN = delegate(Book B) { return B.ISBN; };

        LibraryEngine.ProcessBooks(books, getISBN);

        Func<Book, string> getPublicationDate = (B) => B.PublicationDate.ToShortDateString();

        LibraryEngine.ProcessBooksWithFunc(books, getPublicationDate);

        LibraryEngine.ProcessBooks(books, BookFunctions.GetPrice);

        LibraryEngine.ProcessBooksWithFunc(books, (b) => b.ToString());
    }
}