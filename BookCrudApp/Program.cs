using BookCrudApp.Services;

namespace BookCrudApp;

class Program
{
    static void Main(string[] args)
    {
        var bookService = new BookService();
        bool exit = false;

        while (!exit)
        {
            Console.WriteLine("\n===== БИБЛИОТЕКА: МЕНЮ =====");
            Console.WriteLine("1. Добавить книгу");
            Console.WriteLine("2. Показать все книги");
            Console.WriteLine("3. Обновить информацию о книге");
            Console.WriteLine("4. Удалить книгу");
            Console.WriteLine("5. Выход");
            Console.Write("Выберите действие: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    Console.Write("Название: ");
                    string title = Console.ReadLine() ?? "";
                    Console.Write("Автор: ");
                    string author = Console.ReadLine() ?? "";
                    Console.Write("Год издания: ");
                    if (!int.TryParse(Console.ReadLine(), out int year))
                    {
                        Console.WriteLine("Неверный год.");
                        break;
                    }
                    Console.Write("Жанр: ");
                    string genre = Console.ReadLine() ?? "";
                    Console.Write("Цена: ");
                    if (!decimal.TryParse(Console.ReadLine(), out decimal price))
                    {
                        Console.WriteLine("Неверная цена.");
                        break;
                    }

                    bookService.AddBook(title, author, year, genre, price);
                    break;

                case "2":
                    bookService.GetAllBooks();
                    break;

                case "3":
                    Console.Write("Введите ID книги для обновления: ");
                    if (!int.TryParse(Console.ReadLine(), out int updateId))
                    {
                        Console.WriteLine("Неверный ID.");
                        break;
                    }

                    Console.Write("Новое название: ");
                    string newTitle = Console.ReadLine() ?? "";
                    Console.Write("Новый автор: ");
                    string newAuthor = Console.ReadLine() ?? "";
                    Console.Write("Новый год издания: ");
                    if (!int.TryParse(Console.ReadLine(), out int newYear))
                    {
                        Console.WriteLine("Неверный год.");
                        break;
                    }
                    Console.Write("Новый жанр: ");
                    string newGenre = Console.ReadLine() ?? "";
                    Console.Write("Новая цена: ");
                    if (!decimal.TryParse(Console.ReadLine(), out decimal newPrice))
                    {
                        Console.WriteLine("Неверная цена.");
                        break;
                    }

                    bookService.UpdateBook(updateId, newTitle, newAuthor, newYear, newGenre, newPrice);
                    break;

                case "4":
                    Console.Write("Введите ID книги для удаления: ");
                    if (!int.TryParse(Console.ReadLine(), out int deleteId))
                    {
                        Console.WriteLine("Неверный ID.");
                        break;
                    }
                    bookService.DeleteBook(deleteId);
                    break;

                case "5":
                    exit = true;
                    break;

                default:
                    Console.WriteLine("Неверный выбор.");
                    break;
            }
        }
    }
}