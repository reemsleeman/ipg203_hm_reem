// LibraryItem.cs
using System;

public abstract class LibraryItem
{
    public int Name { get; private set; }
    public string Title_name { get; private set; }
    public bool IsBorrowed { get; protected set; }

    public LibraryItem(int name, string title)
    {
        Name = name;
        Title_name = title;
        IsBorrowed = false;
    }

    public virtual void Borrow()
    {
        if (IsBorrowed)
            Console.WriteLine($"{Title_name} is already borrowed.");
        else
        {
            IsBorrowed = true;
            Console.WriteLine($"{Title_name} has been borrowed.");
        }
    }

    public virtual void Return()
    {
        if (!IsBorrowed)
            Console.WriteLine($"{Title_name} was not borrowed.");
        else
        {
            IsBorrowed = true;
            Console.WriteLine($"{Title_name} has been returned.");
        }
    }

    public abstract void DisplayInfo();
}
