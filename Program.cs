using System;
using System.Collections.Generic;

namespace LibraryManagementSystem
{
public enum BookStatus
{
    Available,
    Borrowed,
    Reserved
}

public class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public string ISBN { get; set; }
    public BookStatus Status { get; set; }
    public DateTime? BorrowDate { get; set; }
    public string Borrower { get; set; }

    public Book(string title,string author, string isbn)
    {
        Title = title;
        Author = author;
        ISBN = isbn;
        Status = BookStatus.Available;
        BorrowDate = null;
        Borrower = null;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"Title : {Title}");
        Console.WriteLine($"Author: {Author}");
        Console.WriteLine($"ISBN  : {ISBN}");
        Console.WriteLine($"Status: {Status}");
        if (Status == BookStatus.Borrowed && Borrower != null)
            Console.WriteLine($"Borrower: {Borrower}, BorrowDate: {BorrowDate:yyyy-MM-dd HH:mm}");
        Console.WriteLine("----------------------------------");
    }
 }

public class Library
{
    private List<Book> Books = new List<Book>();

    public void AddBook(Book b)
    {
        if(FindBook(b.ISBN)!=null)
        {
             Console.WriteLine("A book with this ISBN already exists.");
             return;
        }
     
        Books.Add(b);
        Console.WriteLine($"Book '{b.Title}' added successfully.");
    }

    public Book FindBook(string isbn)
    {

        foreach(var book in Books)
        {
            if (book.ISBN == isbn)
                return book;
        }
        return null;
    }

    public void ListBooks()
    {
        Console.WriteLine("\n=== Library Books ===");
            if(Books.Count ==0)
            {
                Console.WriteLine("No books available.");
                return;
            }
        foreach(var book in Books)
        {
            book.DisplayInfo();
        }
    }

    public bool BorrowBook(string isbn, string borrower)
    {
        Book book = FindBook(isbn);
        if(book != null && book.Status == BookStatus.Available)
        {
            book.Status = BookStatus.Borrowed;
            book.Borrower = borrower;
            book.BorrowDate = DateTime.Now;
            Console.WriteLine($"Book '{book.Title}' borrowed by {borrower}.");
            return true;
        }
        Console.WriteLine("Book not available for borrowing.");
        return false;
    }

    public bool ReturnBook(string isbn)
    {
        Book book = FindBook(isbn);
        if (book != null && book.Status == BookStatus.Borrowed)
        {
            book.Status = BookStatus.Available;
            book.Borrower = null;
            book.BorrowDate = null;
            Console.WriteLine($"Book '{book.Title}' returned successfully.");
            return true;
        }
        Console.WriteLine("Book was not borrowed.");
        return false;
    }
}


    internal class Program
    {
        static void PauseAndClear()
        {
            Console.WriteLine("\nPress any key to return to menu...");
            Console.ReadKey();
            Console.Clear();
        }

        static void Start()
        {
            Library lib = new Library();

            bool running = true;

            while (running)
            {
                Console.WriteLine("\n===============================");
                Console.WriteLine("   Library Management System");
                Console.WriteLine("===============================");

                Console.WriteLine("1- Add a new book");
                Console.WriteLine("2- Find a book");
                Console.WriteLine("3- List all books");
                Console.WriteLine("4- Borrow a book");
                Console.WriteLine("5- Return a book");
                Console.WriteLine("6- Exit");
                Console.Write("Enter your choice: ");
                string choice = Console.ReadLine();
                Console.WriteLine(); ;

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("Enter title: ");
                        string title = Console.ReadLine();
                        Console.WriteLine("Enter author: ");
                        string author = Console.ReadLine();
                        Console.WriteLine("Enter ISBN: ");
                        string isbn = Console.ReadLine();
                        lib.AddBook(new Book(title, author, isbn));
                        PauseAndClear();
                        break;

                    case "2":
                        Console.WriteLine("Enter ISBN to find: ");
                        string ISBN = Console.ReadLine();
                        Book foundBook = lib.FindBook(ISBN);
                        if (foundBook != null)
                        {
                            Console.WriteLine("\nBook found: ");
                            foundBook.DisplayInfo();
                        }
                        else
                            Console.WriteLine("No book found with this ISBN.");
                        PauseAndClear();
                        break;

                    case "3":
                        lib.ListBooks();
                        PauseAndClear();
                        break;

                    case "4":
                        Console.WriteLine("Enter ISBN to borrow: ");
                        string Isbn = Console.ReadLine();
                        Console.WriteLine("Enter your name: ");
                        string borrower = Console.ReadLine();
                        lib.BorrowBook(Isbn, borrower);
                        PauseAndClear();
                        break;

                    case "5":
                        Console.WriteLine("Enter ISBN to return: ");
                        string returnIsbn = Console.ReadLine();
                        lib.ReturnBook(returnIsbn);
                        PauseAndClear();
                        break;

                    case "6":
                        running = false;
                        Console.WriteLine("Exiting program...");
                        PauseAndClear();
                        break;

                    default:
                        Console.WriteLine("Invalid choice, try again.");
                        PauseAndClear();
                        break;
                }
            }

            Console.WriteLine("Goodbye");
            Console.ReadKey();
        }

        static void Main(string[] args)
        {
            Start();
        }
    }
}
