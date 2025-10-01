using System;

namespace Module5Challenge
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create library and members
            Library library = new Library("City Library");
            Member alice = new Member("Alice", 1);
            Member bob = new Member("Bob", 2);

            // Add books to the library
            library.AddBook(new Book("The Great Gatsby", "F. Scott Fitzgerald", "9780743273565"));
            library.AddBook(new Book("To Kill a Mockingbird", "Harper Lee", "9780446310789"));
            library.AddBook(new Book("1984", "George Orwell", "9780451524935"));

            // Show all books
            library.DisplayAvailableBooks();

            // Borrow books
            Console.WriteLine("Borrowing books:");
            alice.BorrowBook(library, "9780743273565");
            bob.BorrowBook(library, "9780446310789");
            Console.WriteLine();

            // Show updated status
            library.DisplayAvailableBooks();
            alice.DisplayBorrowedBooks();
            bob.DisplayBorrowedBooks();

            // Return a book
            Console.WriteLine("Returning a book:");
            alice.ReturnBook(library, "9780743273565");
            Console.WriteLine();

            // Final status
            library.DisplayAvailableBooks();
        }
    }
}
