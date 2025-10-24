using System;

public class Book : LibraryItem
{
    public string Author { get; private set; }

    public Book(int name, string title, string writer)
        : base(name, title)
    {
        Author = writer;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine($"Book Name: {Name}, Title_name: {Title_name}, Writer: {Author}, Borrowed: {IsBorrowed}");
    }
}
