using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4.Models
{
    internal class Library
    {
        private List<Book> books = new List<Book>();
        private List<AbstractPerson> members = new List<AbstractPerson>();

        public void AddBook(Book book)
        {
            books.Add(book);
        }

        public void AddMember(AbstractPerson member)
        {
            members.Add(member);
        }

        public Book FindBookById(int id)
        {
            return books.Find(b => b.Id == id);
        }

        public AbstractPerson FindMemberById(int id)
        {
            return members.Find(m => m.Id == id);
        }
        public void DisplayAllBooks()
        {
            Console.WriteLine("Books in Library:");
            foreach (var book in books)
            {
                book.DisplayInfo();
            }
        }

        public void DisplayAllMembers()
        {
            Console.WriteLine("Library Members:");
            foreach (var member in members)
            {
                member.DisplayInfo();
            }
        }

    }
}
