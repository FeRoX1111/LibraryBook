CREATE TABLE IF NOT EXISTS Books (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Title TEXT NOT NULL,
    Author TEXT NOT NULL,
    Year INTEGER NOT NULL,
    Price REAL NOT NULL
);

INSERT INTO Books (Title, Author, Year, Price)
VALUES
('Война и мир', 'Лев Толстой', 1869, 500),
('Преступление и наказание', 'Федор Достоевский', 1866, 450),
('Мастер и Маргарита', 'Михаил Булгаков', 1967, 600);
