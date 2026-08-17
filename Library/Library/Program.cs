using LibrarySystem;
using System;
using System.Linq;
using System.Collections.Generic;

Library library = new Library();

RunMenu();

void RunMenu()
{
    bool isRunning = true;

    while (isRunning)
    {
        Console.Clear();
        DisplayHeader();
        DisplayMenu();

        string choice = ReadNonEmptyString("Enter your choice (number): ");

        try
        {
            switch (choice)
            {
                case "1":
                    RegisterStudent();
                    break;
                case "2":
                    AddBook();
                    break;
                case "3":
                    DisplayBooks();
                    break;
                case "4":
                    SearchBook();
                    break;
                case "5":
                    RemoveBook();
                    break;
                case "6":
                    CalculateTotalBorrowingFee();
                    break;
                case "7":
                    CompareTwoBooks();
                    break;
                case "8":
                    BorrowBook();
                    break;
                case "9":
                    ReturnBook();
                    break;

                case "0":
                    isRunning = false;
                    Console.WriteLine("Goodbye!");
                    break;
                default:
                    Console.WriteLine("Invalid option. Please choose a number from the menu.");
                    break;
            }

void BorrowBook()
{
    if (library.Student is null)
    {
        Console.WriteLine("No student registered. Please register a student first.");
        return;
    }

    int bookId = ReadInt("Enter Book Id to borrow: ");
    bool ok = library.BorrowBook(bookId);
    Console.WriteLine(ok ? "Book borrowed successfully." : "Failed to borrow book (not found or already borrowed).");
}

void ReturnBook()
{
    int bookId = ReadInt("Enter Book Id to return: ");
    bool ok = library.ReturnBook(bookId);
    Console.WriteLine(ok ? "Book returned successfully." : "Failed to return book (not found or already available).");
}

void SaveLibrary()
{
    Console.Write("Enter file path to save (e.g. library.json) [press Enter for default]: ");
    string? input = Console.ReadLine();
    string path = string.IsNullOrWhiteSpace(input) ? "library.json" : input.Trim();
    try
    {
        library.SaveToFile(path);
        Console.WriteLine($"Library saved to {path}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Failed to save library: {ex.Message}");
    }
}

void LoadLibrary()
{
    Console.Write("Enter file path to load (e.g. library.json) [press Enter for default]: ");
    string? input = Console.ReadLine();
    string path = string.IsNullOrWhiteSpace(input) ? "library.json" : input.Trim();
    try
    {
        library.LoadFromFile(path);
        Console.WriteLine($"Library loaded from {path}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Failed to load library: {ex.Message}");
    }
}

void ShowInputSuggestions()
{
    Console.WriteLine("Input Suggestions and Examples:");
    Console.WriteLine();
    Console.WriteLine("Student Number:");
    Console.WriteLine("  - Short code or prefixed id. Examples: S2023-001, 12345");
    Console.WriteLine();
    Console.WriteLine("Full Name:");
    Console.WriteLine("  - First and last name. Example: Jane Doe");
    Console.WriteLine();
    Console.WriteLine("Course:");
    Console.WriteLine("  - Course or program name. Example: Computer Science");
    Console.WriteLine();
    Console.WriteLine("Book Id:");
    Console.WriteLine("  - Positive integer. Example: 1 or 100");
    Console.WriteLine();
    Console.WriteLine("Title/Author:");
    Console.WriteLine("  - Use full readable titles and author names. Example Title: Introduction to Algorithms. Example Author: Thomas H. Cormen");
    Console.WriteLine();
    Console.WriteLine("Daily Fee:");
    Console.WriteLine("  - Decimal number, optional cents. Example: 5.50 or 10");
    Console.WriteLine();
    Console.WriteLine("Category Selection:");
    Console.WriteLine("  - Choose the number shown next to category. Example: 1 for Technology");
    Console.WriteLine();
    Console.WriteLine("File paths:");
    Console.WriteLine("  - Use relative or absolute paths. Default file name: library.json (press Enter to use default)");
    Console.WriteLine();
    Console.WriteLine("If you get an 'Invalid option' message, check that you entered the menu number and pressed Enter.");
}

void ListAvailableBooks()
{
    var available = library.GetAvailableBooks().ToList();
    if (!available.Any())
    {
        Console.WriteLine("No available books.");
        return;
    }

    Console.WriteLine($"Available books ({available.Count}):");
    foreach (var b in available)
        Console.WriteLine(b.ToString());
}

void ListBorrowedBooks()
{
    var borrowed = library.GetBorrowedBooks().ToList();
    if (!borrowed.Any())
    {
        Console.WriteLine("No borrowed books.");
        return;
    }

    Console.WriteLine($"Borrowed books ({borrowed.Count}):");
    foreach (var b in borrowed)
        Console.WriteLine(b.ToString());
}
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        if (isRunning)
        {
            Console.WriteLine();
            Console.WriteLine("Press any key to return to the menu...");
            Console.ReadKey(true);
        }
    }
}

void DisplayHeader()
{
    Console.WriteLine("=====================================");
    Console.WriteLine("       UNIVERSITY LIBRARY SYSTEM     ");
    Console.WriteLine("=====================================");
    Console.WriteLine();
}

void DisplayMenu()
{
    Console.WriteLine("1. Register Student");
    Console.WriteLine("2. Add Book");
    Console.WriteLine("3. Display Books");
    Console.WriteLine("4. Search Book");
    Console.WriteLine("5. Remove Book");
    Console.WriteLine("6. Calculate Total Borrowing Fee");
    Console.WriteLine("7. Compare Two Books");
    Console.WriteLine("8. Borrow Book");
    Console.WriteLine("9. Return Book");
   
    Console.WriteLine("0. Exit");
    Console.WriteLine();
}

string ReadNonEmptyString(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(input))
            return input.Trim();

        Console.WriteLine("Input cannot be empty. Please try again.");
    }
}

int ReadInt(string prompt, int? min = null)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        if (int.TryParse(input, out int value))
        {
            if (min.HasValue && value < min.Value)
            {
                Console.WriteLine($"Value must be at least {min.Value}.");
                continue;
            }
            return value;
        }

        Console.WriteLine("Please enter a valid integer.");
    }
}

decimal ReadDecimal(string prompt, decimal? min = null)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        if (decimal.TryParse(input, out decimal value))
        {
            if (min.HasValue && value < min.Value)
            {
                Console.WriteLine($"Value must be at least {min.Value}.");
                continue;
            }
            return value;
        }

        Console.WriteLine("Please enter a valid number (e.g. 12.50).");
    }
}

void RegisterStudent()
{
    Console.WriteLine("Example Student Number: S2023-001 or 12345");
    string studentNumber = ReadNonEmptyString("Enter Student Number: ");

    Console.WriteLine("Example Full Name: Jane Doe");
    string fullName = ReadNonEmptyString("Enter Full Name: ");

    Console.WriteLine("Example Course: Computer Science");
    string course = ReadNonEmptyString("Enter Course: ");

    library.RegisterStudent(new StudentRecord(studentNumber, fullName, course));
    Console.WriteLine("Student registered successfully.");
}

void AddBook()
{
    int bookId;
    while (true)
    {
        Console.WriteLine("Example Book Id: 1 or 100");
        bookId = ReadInt("Enter Book Id (positive integer): ", min: 1);
        if (library.Books.Any(b => b.BookId == bookId))
        {
            Console.WriteLine($"A book with Id {bookId} already exists. Choose a different Id.");
            continue;
        }

        break;
    }

    Console.WriteLine("Example Title: Introduction to Algorithms");
    string title = ReadNonEmptyString("Enter Title: ");

    Console.WriteLine("Example Author: Thomas H. Cormen");
    string author = ReadNonEmptyString("Enter Author: ");
    BookCategory category = PromptForCategory();
    Console.WriteLine("Example Daily Fee: 5.50 or 10");
    decimal dailyFee = ReadDecimal("Enter Daily Fee: ", min: 0m);

    library.AddBook(new Book(bookId, title, author, category, dailyFee));
    Console.WriteLine("Book added successfully.");
}

BookCategory PromptForCategory()
{
    var values = Enum.GetValues<BookCategory>();
    Console.WriteLine("Select Category:");
    for (int i = 0; i < values.Length; i++)
    {
        Console.WriteLine($"{i + 1}. {values[i]}");
    }

    while (true)
    {
        Console.WriteLine("Example: enter 1 for Technology");
        int choice = ReadInt("Enter choice number: ", min: 1);
        if (choice >= 1 && choice <= values.Length)
            return values[choice - 1];

        Console.WriteLine("Invalid selection. Try again.");
    }
}

void DisplayBooks()
{
    if (library.Student is not null)
    {
        Console.WriteLine($"Student Number : {library.Student.StudentNumber}");
        Console.WriteLine($"Student Name   : {library.Student.FullName}");
        Console.WriteLine($"Course         : {library.Student.Course}");
        Console.WriteLine();
    }

    if (!library.Books.Any())
    {
        Console.WriteLine("No books have been added yet.");
        return;
    }

    Console.WriteLine("Books in Library:");
    Console.WriteLine("ID | Title - Author (Category) - Daily Fee - Availability");
    foreach (var book in library.Books)
    {
        Console.WriteLine(book.ToString());
    }
}

void SearchBook()
{
    string title = ReadNonEmptyString("Enter title to search for (partial allowed): ");
    var matches = library.Books
        .Where(b => b.Title.Contains(title, StringComparison.OrdinalIgnoreCase))
        .ToList();

    if (!matches.Any())
    {
        Console.WriteLine("No books found matching that title.");
        return;
    }

    Console.WriteLine($"Found {matches.Count} book(s):");
    foreach (var b in matches)
        Console.WriteLine(b.ToString());
}

void RemoveBook()
{
    if (!library.Books.Any())
    {
        Console.WriteLine("No books to remove.");
        return;
    }

    int bookId = ReadInt("Enter Book Id to remove: ");
    var book = library.Books.FirstOrDefault(b => b.BookId == bookId);
    if (book is null)
    {
        Console.WriteLine("No book found with that Id.");
        return;
    }

    Console.WriteLine($"You are about to remove: {book}");
    string confirm = ReadNonEmptyString("Type 'yes' to confirm removal: ");
    if (string.Equals(confirm, "yes", StringComparison.OrdinalIgnoreCase))
    {
        bool removed = library.RemoveBook(bookId);
        Console.WriteLine(removed ? "Book removed successfully." : "Failed to remove the book.");
    }
    else
    {
        Console.WriteLine("Removal cancelled.");
    }
}

void CalculateTotalBorrowingFee()
{
    decimal totalFee = library.CalculateTotalBorrowingFee();
    Console.WriteLine($"Total Borrowing Fee : R{totalFee:F2}");
}

void CompareTwoBooks()
{
    if (library.Books.Count < 2)
    {
        Console.WriteLine("At least two books are required to compare.");
        return;
    }

    Console.WriteLine("Available books:");
    foreach (var b in library.Books)
        Console.WriteLine(b.ToString());

    int firstId = ReadInt("Enter first Book Id: ");
    int secondId = ReadInt("Enter second Book Id: ");

    var firstBook = library.Books.FirstOrDefault(b => b.BookId == firstId);
    var secondBook = library.Books.FirstOrDefault(b => b.BookId == secondId);

    if (firstBook is null || secondBook is null)
    {
        Console.WriteLine("One or both Book Ids were not found.");
        return;
    }

    Console.WriteLine($"Combined Daily Fee : R{firstBook + secondBook:F2}");
    Console.WriteLine($"Book 1 == Book 2 : {firstBook == secondBook}");
    Console.WriteLine($"Book 1 != Book 2 : {firstBook != secondBook}");
    Console.WriteLine($"Book 1 > Book 2  : {firstBook > secondBook}");
    Console.WriteLine($"Book 1 < Book 2  : {firstBook < secondBook}");
}
