using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4.Models
{
    internal abstract class AbstractPerson
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Book> BorrowedBooks { get; set; }

        public AbstractPerson(int id, string name)
        {
            Id = id;
            Name = name;
            BorrowedBooks = new List<Book>();
        }

        public abstract void DisplayInfo();

        public void BorrowBook(Book book)
        {
            if (book.IsAvailable)
            {
                BorrowedBooks.Add(book);
                book.IsAvailable = false;
                Console.WriteLine($"{Name} borrowed \"{book.Title}\".");
            }
            else
            {
                Console.WriteLine($"Book \"{book.Title}\" is not available.");
            }
        }
        public void ReturnBook(Book book)
        {
            if (BorrowedBooks.Contains(book))
            {
                BorrowedBooks.Remove(book);
                book.IsAvailable = true;
                Console.WriteLine($"{Name} returned \"{book.Title}\".");
            }
            else
            {
                Console.WriteLine($"{Name} did not borrow \"{book.Title}\".");
            }
        }

        public void DisplayBorrowedBooks()
        {
            Console.WriteLine($"{Name}'s Borrowed Books:");
            if (BorrowedBooks.Count == 0)
            {
                Console.WriteLine("No books borrowed.");
            }
            else
            {
                foreach (var book in BorrowedBooks)
                {
                    book.DisplayInfo();
                }
            }
        }

    }
}
