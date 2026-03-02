using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using BookCrudApp.Models;

namespace BookCrudApp.Services;

public class BookService
{
    private List<Book> books = new();
    private int nextId = 1;
    private readonly string filePath = "books.json";

    public BookService()
    {
        LoadFromFile();
    }

    public void AddBook(string title, string author, int year, string genre, decimal price)
    {
        var book = new Book
        {
            Id = nextId++,
            Title = title,
            Author = author,
            Year = year,
            Genre = genre,
            Price = price
        };

        books.Add(book);
        SaveToFile();
        Console.WriteLine("Книга добавлена!");
    }

    public void GetAllBooks()
    {
        if (!books.Any())
        {
            Console.WriteLine("Список книг пуст.");
            return;
        }

        foreach (var book in books)
        {
            Console.WriteLine($"ID: {book.Id}, {book.Title} - {book.Author}, {book.Year}, Жанр: {book.Genre}, Цена: {book.Price:C}");
        }
    }

    public void UpdateBook(int id, string title, string author, int year, string genre, decimal price)
    {
        var book = books.FirstOrDefault(b => b.Id == id);
        if (book == null)
        {
            Console.WriteLine("Книга не найдена.");
            return;
        }

        book.Title = title;
        book.Author = author;
        book.Year = year;
        book.Genre = genre;
        book.Price = price;

        SaveToFile();
        Console.WriteLine("Книга обновлена.");
    }

    public void DeleteBook(int id)
    {
        var book = books.FirstOrDefault(b => b.Id == id);
        if (book == null)
        {
            Console.WriteLine("Книга не найдена.");
            return;
        }

        books.Remove(book);
        SaveToFile();
        Console.WriteLine("Книга удалена.");
    }

    private void SaveToFile()
    {
        string json = JsonConvert.SerializeObject(books, Formatting.Indented);
        File.WriteAllText(filePath, json);
    }

    private void LoadFromFile()
    {
        if (!File.Exists(filePath))
            return;

        string json = File.ReadAllText(filePath);
        books = JsonConvert.DeserializeObject<List<Book>>(json) ?? new();

        if (books.Any())
            nextId = books.Max(b => b.Id) + 1;
    }
}