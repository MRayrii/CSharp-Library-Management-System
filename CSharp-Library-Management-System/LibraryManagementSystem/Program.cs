using LibraryManagementSystem;

var library = new LibraryManager();
library.Load();

while (true)
{
    Console.Clear();
    Console.WriteLine("===== LIBRARY MANAGEMENT SYSTEM =====");
    Console.WriteLine("1 - List books");
    Console.WriteLine("2 - Add book");
    Console.WriteLine("3 - Search books");
    Console.WriteLine("4 - Borrow book");
    Console.WriteLine("5 - Return book");
    Console.WriteLine("6 - Delete book");
    Console.WriteLine("0 - Exit");
    Console.Write("\nChoose: ");

    switch (Console.ReadLine())
    {
        case "1": library.ListBooks(); break;
        case "2":
            Console.Write("Title: "); var title = Console.ReadLine();
            Console.Write("Author: "); var author = Console.ReadLine();
            Console.Write("ISBN: "); var isbn = Console.ReadLine();
            library.AddBook(title, author, isbn); break;
        case "3":
            Console.Write("Search term: "); library.SearchBooks(Console.ReadLine()); break;
        case "4":
            Console.Write("Book ID: ");
            if (int.TryParse(Console.ReadLine(), out int borrowId))
            { Console.Write("Borrower: "); library.BorrowBook(borrowId, Console.ReadLine()); }
            else Console.WriteLine("Invalid ID.");
            break;
        case "5":
            Console.Write("Book ID: ");
            if (int.TryParse(Console.ReadLine(), out int returnId)) library.ReturnBook(returnId);
            else Console.WriteLine("Invalid ID.");
            break;
        case "6":
            Console.Write("Book ID: ");
            if (int.TryParse(Console.ReadLine(), out int deleteId)) library.DeleteBook(deleteId);
            else Console.WriteLine("Invalid ID.");
            break;
        case "0": return;
        default: Console.WriteLine("Invalid option."); break;
    }
    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}