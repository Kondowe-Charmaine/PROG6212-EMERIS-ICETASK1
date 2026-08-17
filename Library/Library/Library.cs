using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace LibrarySystem;

public class Library
{
    public StudentRecord? Student { get; private set; }
    public List<Book> Books { get; } = new List<Book>();

    public void RegisterStudent(StudentRecord student)
    {
        Student = student ?? throw new ArgumentNullException(nameof(student));
    }

    public bool BorrowBook(int bookId)
    {
        if (Student is null)
            throw new InvalidOperationException("No student is registered. Register a student before borrowing books.");

        var book = Books.FirstOrDefault(b => b.BookId == bookId);
        if (book is null)
            return false;

        if (!book.IsAvailable)
            return false;

        book.IsAvailable = false;
        book.BorrowedByStudentNumber = Student.StudentNumber;
        book.BorrowedDate = DateTime.UtcNow;
        return true;
    }

    public bool ReturnBook(int bookId)
    {
        var book = Books.FirstOrDefault(b => b.BookId == bookId);
        if (book is null)
            return false;

        if (book.IsAvailable)
            return false; // already returned

        book.IsAvailable = true;
        book.BorrowedByStudentNumber = null;
        book.BorrowedDate = null;
        return true;
    }

    public IEnumerable<Book> GetAvailableBooks()
    {
        return Books.Where(b => b.IsAvailable);
    }

    public IEnumerable<Book> GetBorrowedBooks()
    {
        return Books.Where(b => !b.IsAvailable);
    }

    public void SaveToFile(string path)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        var dto = new LibraryDto { Student = this.Student, Books = this.Books };
        string json = JsonSerializer.Serialize(dto, options);
        File.WriteAllText(path, json);
    }

    public void LoadFromFile(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException("Library file not found.", path);

        string json = File.ReadAllText(path);
        var dto = JsonSerializer.Deserialize<LibraryDto>(json);
        if (dto is null)
            throw new InvalidOperationException("Failed to deserialize library data.");

        this.Student = dto.Student;
        this.Books.Clear();
        if (dto.Books is not null)
            this.Books.AddRange(dto.Books);
    }

    private class LibraryDto
    {
        public StudentRecord? Student { get; set; }
        public List<Book>? Books { get; set; }
    }

    public void AddBook(Book book)
    {
        if (book is null)
            throw new ArgumentNullException(nameof(book));

        if (Books.Any(existing => existing.BookId == book.BookId))
            throw new InvalidOperationException($"A book with BookId {book.BookId} already exists.");

        Books.Add(book);
    }

    public bool RemoveBook(int bookId)
    {
        Book? bookToRemove = Books.FirstOrDefault(book => book.BookId == bookId);

        if (bookToRemove is null)
            return false;

        Books.Remove(bookToRemove);
        return true;
    }

    public Book? SearchBook(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Search title cannot be empty.", nameof(title));

        return Books.FirstOrDefault(book => book.Title.Contains(title, StringComparison.OrdinalIgnoreCase));
    }

    public void DisplayBooks()
    {
        if (Books.Count == 0)
        {
            Console.WriteLine("No books have been added yet.");
            return;
        }

        foreach (Book book in Books)
        {
            Console.WriteLine(book);
        }
    }

    public decimal CalculateTotalBorrowingFee()
    {
        decimal total = 0m;

        foreach (Book book in Books)
        {
            total += book.DailyFee;
        }

        return total;
    }
}
