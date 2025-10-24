using System;

public class Magazine : LibraryItem
{
    public string IssueNumber { get; private set; }

    public Magazine(int name, string title, string Number)
        : base(name, title)
    {
        IssueNumber =Number;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine($"Magazine Name: {Name}, Title: {Title_name}, Issue: {IssueNumber}, Borrowed: {IsBorrowed}");
    }
}