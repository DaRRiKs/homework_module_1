using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryApp
{
    public class Book
    {
        public string Title { get; }
        public string Author { get; }
        public string Isbn { get; }
        public int TotalCopies { get; private set; }
        public int AvailableCopies { get; private set; }

        public Book(string title, string author, string isbn, int copies)
        {
            if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title required");
            if (string.IsNullOrWhiteSpace(author)) throw new ArgumentException("Author required");
            if (string.IsNullOrWhiteSpace(isbn)) throw new ArgumentException("ISBN required");
            if (copies < 0) throw new ArgumentOutOfRangeException(nameof(copies));
            Title = title.Trim();
            Author = author.Trim();
            Isbn = isbn.Trim();
            TotalCopies = copies;
            AvailableCopies = copies;
        }

        public bool TryBorrow()
        {
            if (AvailableCopies <= 0) return false;
            AvailableCopies--;
            return true;
        }

        public bool TryReturn()
        {
            if (AvailableCopies >= TotalCopies) return false;
            AvailableCopies++;
            return true;
        }
    }

    public class Reader
    {
        public string Id { get; }
        public string Name { get; }

        public Reader(string id, string name)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Id required");
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name required");
            Id = id.Trim();
            Name = name.Trim();
        }
    }

    public class Library
    {
        private readonly Dictionary<string, Book> _books = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, Reader> _readers = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, int> _borrowedCounts = new(StringComparer.OrdinalIgnoreCase);

        public void AddBook(Book book)
        {
            if (book is null) throw new ArgumentNullException(nameof(book));
            if (!_books.ContainsKey(book.Isbn))
            {
                _books[book.Isbn] = book;
            }
        }

        public bool RemoveBook(string isbn)
        {
            if (!_books.TryGetValue(isbn, out var b)) return false;
            if (b.AvailableCopies != b.TotalCopies) return false;
            return _books.Remove(isbn);
        }

        public void RegisterReader(Reader reader)
        {
            if (reader is null) throw new ArgumentNullException(nameof(reader));
            if (_readers.ContainsKey(reader.Id)) throw new InvalidOperationException("Reader already exists");
            _readers[reader.Id] = reader;
            _borrowedCounts[reader.Id] = 0;
        }

        public bool UnregisterReader(string readerId)
        {
            if (!_readers.ContainsKey(readerId)) return false;
            if (_borrowedCounts.TryGetValue(readerId, out var cnt) && cnt > 0) return false;
            _readers.Remove(readerId);
            _borrowedCounts.Remove(readerId);
            return true;
        }

        public bool LendBook(string isbn, string readerId)
        {
            if (!_books.TryGetValue(isbn, out var book)) return false;
            if (!_readers.ContainsKey(readerId)) return false;
            if (!book.TryBorrow()) return false;
            if (!_borrowedCounts.ContainsKey(readerId)) _borrowedCounts[readerId] = 0;
            _borrowedCounts[readerId]++;
            return true;
        }

        public bool ReturnBook(string isbn, string readerId)
        {
            if (!_books.TryGetValue(isbn, out var book)) return false;
            if (!_readers.ContainsKey(readerId)) return false;
            if (!_borrowedCounts.TryGetValue(readerId, out var cnt) || cnt <= 0) return false;
            if (!book.TryReturn()) return false;
            _borrowedCounts[readerId] = cnt - 1;
            return true;
        }

        public IEnumerable<Book> Books => _books.Values;
        public IEnumerable<Reader> Readers => _readers.Values;
    }

    public class Program
    {
        public static void Main()
        {
            var lib = new Library();

            lib.AddBook(new Book("Clean Code", "Robert C. Martin", "9780132350884", 2));
            lib.AddBook(new Book("CLR via C#", "Jeffrey Richter", "9780735667457", 1));

            lib.RegisterReader(new Reader("r1", "Darkhan"));
            lib.RegisterReader(new Reader("r2", "Dana"));

            Console.WriteLine("Выдача Clean Code Darkhan: " + lib.LendBook("9780132350884", "r1"));
            Console.WriteLine("Повторная выдача Clean Code Darkhan: " + lib.LendBook("9780132350884", "r1"));
            Console.WriteLine("Третья попытка Clean Code Darkhan: " + lib.LendBook("9780132350884", "r1"));

            Console.WriteLine("Возврат Clean Code Darkhan: " + lib.ReturnBook("9780132350884", "r1"));
            Console.WriteLine("Удаление книги с занятыми экз.: " + lib.RemoveBook("9780132350884"));

            Console.WriteLine("Повторный возврат Clean Code Darkhan: " + lib.ReturnBook("9780132350884", "r1"));
            Console.WriteLine("Удаление книги без занятых экз.: " + lib.RemoveBook("9780132350884"));

            Console.WriteLine("Удаление читателя с нулём книг: " + lib.UnregisterReader("r1"));

            Console.WriteLine("\nКниги:");
            foreach (var b in lib.Books) Console.WriteLine($"{b.Title} — {b.Author} (ISBN {b.Isbn}) {b.AvailableCopies}/{b.TotalCopies}");

            Console.WriteLine("\nЧитатели:");
            foreach (var r in lib.Readers) Console.WriteLine($"[{r.Id}] {r.Name}");
        }
    }
}