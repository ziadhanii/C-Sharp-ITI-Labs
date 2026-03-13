namespace Part_01;

public class LibraryEngine
{
    public static void ProcessBooks(List<Book> bList, BookDelegate fPtr)
    {
        foreach (Book B in bList)
        {
            Console.WriteLine(fPtr(B));
        }
    }

    public static void ProcessBooksWithFunc(List<Book> bList, Func<Book, string> fPtr)
    {
        foreach (Book B in bList)
        {
            Console.WriteLine(fPtr(B));
        }
    }
}