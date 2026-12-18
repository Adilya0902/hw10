using System;
using System.Collections.Generic;

public class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public string Publisher { get; set; }

    public Book(string title, string author, string publisher)
    {
        Title = title; Author = author; Publisher = publisher;
    }
    public override string ToString() => $"{Title} — {Author} ({Publisher})";
}

public class Library
{
    private readonly List<Book> _books = new List<Book>();
    public void Add(Book b) => _books.Add(b);
    public delegate int BookComparer(Book a, Book b);

    public void Sort(BookComparer comparer)
    {
        _books.Sort(new Comparison<Book>(comparer));
    }

    public void Print() => _books.ForEach(Console.WriteLine);
}

class Program
{
    static void Main()
    {
        var lib = new Library();
        lib.Add(new Book("A", "Author2", "Pub1"));
        lib.Add(new Book("B", "Author1", "Pub2"));
        lib.Add(new Book("C", "Author3", "Pub1"));
        lib.Sort((a, b) => string.Compare(a.Author, b.Author));
        lib.Print();
    }
}