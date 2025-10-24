using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<LibraryItem> libraryItems = new List<LibraryItem>
        {
            new Book(1, "C# Programming", "Author A"),
            new Magazine(2, "Psychology", "Issue 60"),
            new CD(3, "Top Song ", "Artist B")
        };

        bool exit = false;

        while (!exit)
        {
            Console.WriteLine("\nLibrary Management ");
            Console.WriteLine("1. Display All Items");
            Console.WriteLine("2. Borrow an Item");
            Console.WriteLine("3. Return an Item");
            Console.WriteLine("4. Calculate Fine");
            Console.WriteLine("5. Exit");
            Console.Write("Choose your option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    foreach (var item in libraryItems)
                        item.DisplayInfo();
                    break;
                case "2":
                    Console.Write("Enter Item ID to borrow: ");
                    int borrowId = int.Parse(Console.ReadLine());
                    libraryItems.Find(item => item.Name == borrowId)?.Borrow();
                    break;
                case "3":
                    Console.Write("Enter Item ID to return: ");
                    int returnId = int.Parse(Console.ReadLine());
                    libraryItems.Find(item => item.Name == returnId)?.Return();
                    break;
                case "4":
                    Console.Write("Enter overdue days: ");
                    int days = int.Parse(Console.ReadLine());
                    Console.WriteLine($"Good: {LibraryUtils.CalculateFine(days)}");
                    break;
                case "5":
                    exit = true;
                    break;
                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
        }
    }
}
