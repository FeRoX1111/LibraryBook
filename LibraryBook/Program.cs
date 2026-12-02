using System;
using System.Collections.Generic;
using Library;

const string connectionString = @"Data Source=library.db;";

var db = new DbContext(connectionString);

try
{
    db.CreateDatabase();

    while (true)
    {
        Console.WriteLine("\n БИБЛИОТЕКА ");
        Console.WriteLine("1. Добавить книгу");
        Console.WriteLine("2. Показать все книги");
        Console.WriteLine("3. Найти по автору");
        Console.WriteLine("4. Изменить цену");
        Console.WriteLine("5. Удалить книгу");
        Console.WriteLine("0. Выход");
        Console.Write("Выберите действие: ");

        string choice = Console.ReadLine() ?? "";

        if (choice == "1")
        {
            Console.Write("Название: ");
            string title = Console.ReadLine() ?? "";

            Console.Write("Автор: ");
            string author = Console.ReadLine() ?? "";

            Console.Write("Год: ");
            if (!int.TryParse(Console.ReadLine(), out int year))
            {
                Console.WriteLine("Неверный год!");
                continue;
            }

            Console.Write("Цена: ");
            if (!double.TryParse(Console.ReadLine(), out double price))
            {
                Console.WriteLine("Неверная цена!");
                continue;
            }

            if (string.IsNullOrWhiteSpace(title) ||
                string.IsNullOrWhiteSpace(author))
            {
                Console.WriteLine("Заполните все поля!");
                continue;
            }

            db.AddBook(new Book()
            {
                Title = title,
                Author = author,
                Year = year,
                Price = price
            });

            Console.WriteLine("Книга добавлена!");
        }
        else if (choice == "2")
        {
            PrintBooks(db.GetAllBooks());
        }
        else if (choice == "3")
        {
            Console.Write("Введите автора: ");
            string author = Console.ReadLine() ?? "";

            PrintBooks(db.FindByAuthor(author));
        }
        else if (choice == "4")
        {
            Console.Write("ID книги: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
                continue;

            Console.Write("Новая цена: ");
            if (!double.TryParse(Console.ReadLine(), out double price))
                continue;

            db.UpdatePrice(id, price);
            Console.WriteLine("Цена изменена!");
        }
        else if (choice == "5")
        {
            Console.Write("ID книги: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
                continue;

            db.DeleteBook(id);
            Console.WriteLine("Книга удалена!");
        }
        else if (choice == "0")
        {
            break;
        }
        else
        {
            Console.WriteLine("Неверный пункт!");
        }
    }
}
catch (Exception ex)
{
    Console.WriteLine("Ошибка: " + ex.Message);
}

void PrintBooks(List<Book> books)
{
    if (books.Count == 0)
    {
        Console.WriteLine("Книги не найдены.");
        return;
    }

    foreach (var book in books)
    {
        Console.WriteLine(
            $"# {book.Id}: {book.Title} | " +
            $"{book.Author} | {book.Year} | {book.Price}");
    }
}
