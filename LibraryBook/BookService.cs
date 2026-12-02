using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace Library;

public class DbContext
{
    private readonly string _connectionString;

    public DbContext(string connectionString)
    {
        _connectionString = connectionString;
    }

    public void CreateDatabase()
    {
        using var db = new SqliteConnection(_connectionString);
        db.Open();

        string sql = @"
            CREATE TABLE IF NOT EXISTS Books (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Title TEXT NOT NULL,
                Author TEXT NOT NULL,
                Year INTEGER NOT NULL,
                Price REAL NOT NULL
            )";

        using var command = new SqliteCommand(sql, db);
        command.ExecuteNonQuery();
    }

    public void AddBook(Book book)
    {
        using var db = new SqliteConnection(_connectionString);
        db.Open();

        string sql = @"INSERT INTO Books (Title, Author, Year, Price)
                       VALUES (@title, @author, @year, @price)";

        using var command = new SqliteCommand(sql, db);

        command.Parameters.AddWithValue("@title", book.Title);
        command.Parameters.AddWithValue("@author", book.Author);
        command.Parameters.AddWithValue("@year", book.Year);
        command.Parameters.AddWithValue("@price", book.Price);

        command.ExecuteNonQuery();
    }

    public List<Book> GetAllBooks()
    {
        const string sql = "SELECT * FROM Books";

        using var db = new SqliteConnection(_connectionString);
        db.Open();

        using var command = new SqliteCommand(sql, db);
        using var reader = command.ExecuteReader();

        var books = new List<Book>();

        while (reader.Read())
        {
            books.Add(new Book()
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                Title = reader.GetString(reader.GetOrdinal("Title")),
                Author = reader.GetString(reader.GetOrdinal("Author")),
                Year = reader.GetInt32(reader.GetOrdinal("Year")),
                Price = reader.GetDouble(reader.GetOrdinal("Price"))
            });
        }

        return books;
    }

    public List<Book> FindByAuthor(string author)
    {
        const string sql = "SELECT * FROM Books WHERE Author LIKE @author";

        using var db = new SqliteConnection(_connectionString);
        db.Open();

        using var command = new SqliteCommand(sql, db);
        command.Parameters.AddWithValue("@author", "%" + author + "%");

        using var reader = command.ExecuteReader();

        var books = new List<Book>();

        while (reader.Read())
        {
            books.Add(new Book()
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                Title = reader.GetString(reader.GetOrdinal("Title")),
                Author = reader.GetString(reader.GetOrdinal("Author")),
                Year = reader.GetInt32(reader.GetOrdinal("Year")),
                Price = reader.GetDouble(reader.GetOrdinal("Price"))
            });
        }

        return books;
    }

    public void UpdatePrice(int id, double price)
    {
        using var db = new SqliteConnection(_connectionString);
        db.Open();

        string sql = "UPDATE Books SET Price = @price WHERE Id = @id";

        using var command = new SqliteCommand(sql, db);

        command.Parameters.AddWithValue("@price", price);
        command.Parameters.AddWithValue("@id", id);

        command.ExecuteNonQuery();
    }

    public void DeleteBook(int id)
    {
        using var db = new SqliteConnection(_connectionString);
        db.Open();

        string sql = "DELETE FROM Books WHERE Id = @id";

        using var command = new SqliteCommand(sql, db);
        command.Parameters.AddWithValue("@id", id);

        command.ExecuteNonQuery();
    }
}
