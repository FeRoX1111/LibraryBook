using Microsoft.Data.Sqlite;

namespace Library;

public class Database
{
    public static string connectionString = "Data Source=library.db";

    public static void CreateDatabase()
    {
        try
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
                    CREATE TABLE IF NOT EXISTS Books (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Title TEXT NOT NULL,
                        Author TEXT,
                        Year INTEGER,
                        Price REAL
                    );";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.ExecuteNonQuery();
                }
            }

            Console.WriteLine("База данных готова!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка базы данных: " + ex.Message);
        }
    }
}
