public class Book
{
    //Auto-implemented properties for a book's details
    public string Title { get; set; }
    public string Author { get; set; }
    public string ISBN { get; set; }

    // Constructor: called when creating a new Book object
    public Book(string title, string author, string isbn)
    {
        Title = title;
        Author = author;
        ISBN = isbn;
    }

    // Override ToString: provides a readable string format for the book
    public override string ToString()
    {
        return $"{Title} by {Author} (ISBN: {ISBN})";
    }
}