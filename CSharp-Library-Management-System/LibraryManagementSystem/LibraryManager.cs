using System.Text.Json;
namespace LibraryManagementSystem;

public class LibraryManager
{
    private readonly List<Book> _books = new();
    private readonly string _filePath = Path.Combine(AppContext.BaseDirectory, "books.json");

    public void Load()
    {
        if (!File.Exists(_filePath)) return;
        try
        {
            var data = JsonSerializer.Deserialize<List<Book>>(File.ReadAllText(_filePath));
            if (data is not null) _books.AddRange(data);
        }
        catch (JsonException) { Console.WriteLine("Invalid books file. Starting with an empty catalog."); }
    }

    public void AddBook(string? title, string? author, string? isbn)
    {
        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author) || string.IsNullOrWhiteSpace(isbn))
        { Console.WriteLine("Title, author, and ISBN are required."); return; }
        if (_books.Any(b => b.Isbn.Equals(isbn.Trim(), StringComparison.OrdinalIgnoreCase)))
        { Console.WriteLine("A book with this ISBN already exists."); return; }

        int id = _books.Count == 0 ? 1 : _books.Max(b => b.Id) + 1;
        _books.Add(new Book { Id = id, Title = title.Trim(), Author = author.Trim(), Isbn = isbn.Trim() });
        Save();
        Console.WriteLine($"Book added. ID: {id}");
    }

    public void ListBooks()
    {
        if (_books.Count == 0) { Console.WriteLine("No books found."); return; }
        foreach (var b in _books.OrderBy(b => b.Title))
            Console.WriteLine($"{b.Id} | {b.Title} | {b.Author} | ISBN: {b.Isbn} | {(b.IsBorrowed ? $"Borrowed by {b.BorrowedBy}" : "Available")}");
    }

    public void SearchBooks(string? keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword)) { Console.WriteLine("Enter a search term."); return; }
        var matches = _books.Where(b => b.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase)
            || b.Author.Contains(keyword, StringComparison.OrdinalIgnoreCase)
            || b.Isbn.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();
        if (matches.Count == 0) { Console.WriteLine("No matching books found."); return; }
        foreach (var b in matches) Console.WriteLine($"{b.Id} - {b.Title} by {b.Author}");
    }

    public void BorrowBook(int id, string? borrower)
    {
        if (string.IsNullOrWhiteSpace(borrower)) { Console.WriteLine("Borrower name is required."); return; }
        var book = Find(id);
        if (book is null) { Console.WriteLine("Book not found."); return; }
        if (book.IsBorrowed) { Console.WriteLine("Book is already borrowed."); return; }
        book.IsBorrowed = true; book.BorrowedBy = borrower.Trim(); Save();
        Console.WriteLine("Book borrowed successfully.");
    }

    public void ReturnBook(int id)
    {
        var book = Find(id);
        if (book is null) { Console.WriteLine("Book not found."); return; }
        if (!book.IsBorrowed) { Console.WriteLine("Book is already available."); return; }
        book.IsBorrowed = false; book.BorrowedBy = null; Save();
        Console.WriteLine("Book returned successfully.");
    }

    public void DeleteBook(int id)
    {
        var book = Find(id);
        if (book is null) { Console.WriteLine("Book not found."); return; }
        if (book.IsBorrowed) { Console.WriteLine("Return the book before deleting it."); return; }
        _books.Remove(book); Save(); Console.WriteLine("Book deleted.");
    }

    private Book? Find(int id) => _books.FirstOrDefault(b => b.Id == id);
    private void Save() => File.WriteAllText(_filePath,
        JsonSerializer.Serialize(_books, new JsonSerializerOptions { WriteIndented = true }));
}