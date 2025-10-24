using System;

public class CD : LibraryItem
{
    public string Artist { get; private set; }

    public CD(int name, string title, string artist)
        : base(name, title)
    {
        Artist = artist;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine($"CD Name: {Name}, Title_name: {Title_name}, Artist: {Artist}, Borrowed: {IsBorrowed}");
    }
}
