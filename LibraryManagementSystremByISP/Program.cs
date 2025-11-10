using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystremByISP
{
    internal class Program
    {
        public class Book
        {
            public string BookId {  get; set; }
            public string Title { get; set; }
            public string ISBN { get; set; }
            public string Author { get; set; }
            public override string ToString()
            {
                return $"Book ID: {BookId} ,  Title: {Title} , Author:{Author} , ISBN: {ISBN}";
            }
        }
        public interface IBorrowReturn
        {
            void BorrowBook(string bookId);
            void ReturnBook(string bookId);
        }
        public interface ISearchable
        {
            void SearchBook(string SearchTerm);
        }
        public interface IManageInventory
        {
            void AddBook(Book book);
            void RemoveBook(string bookId);
        }
        public class Member:IBorrowReturn,ISearchable{
        public void BorrowBook(string bookId)
            {
                Console.WriteLine($"Member Borrowed Book , Book ID:{bookId}");
            }
            public void ReturnBook(string bookId)
            {
                Console.WriteLine($"Member Returned Book , Book ID:{bookId}");
            }
        
        public void SearchBook (string SearchTerm)
            {
                Console.WriteLine($"Member Search Book , Search Catalog:{SearchTerm}");
            }
        }
        public class Librarian : IManageInventory, ISearchable, IBorrowReturn
        {
            public void BorrowBook(string bookId)
            {
                Console.WriteLine($"Librarian Borrowed Book , Book Id:{bookId}");
            }
            public void ReturnBook(String bookId)
            {
                Console.WriteLine($"Librarian Return Book , Book Id:{bookId}");
            }
            public void SearchBook(string SearchTerm)
            {
                Console.WriteLine($"Librarian Search Book , Search Catalog : {SearchTerm}");
            }
            public void AddBook(Book book)
            {
                Console.WriteLine($"Librarian Added Book , Book:{book}");
            }
            public void RemoveBook(string bookId)
            {
                Console.WriteLine($"Librarian Removed Book , Book Id:{bookId}");
            }
        }
        public class Guest : ISearchable
        {
            public void SearchBook(string SearchTerm)
            {
                Console.WriteLine($"Guest Search Book , Search Catalog :{SearchTerm}");
            }
        }
        public class Run
        {
            public void RunApp()
            {
                Console.WriteLine("Librarian:");
                Librarian lib = new Librarian();
                Book book = new Book() {
                    BookId = "0011",
                    ISBN="8899",
                    Author="kul",
                    Title="Maths"
                };
                lib.AddBook(book);
                lib.BorrowBook(book.BookId);
                lib.SearchBook("Solid");
                lib.ReturnBook(book.BookId);
                lib.ReturnBook(book.BookId);

                Console.WriteLine("Member");
                Member mem = new Member();
                mem.BorrowBook(book.BookId);
                mem.SearchBook("Solid");
                mem.ReturnBook(book.BookId);

                Console.WriteLine("Guest");
                Guest guest = new Guest();
                guest.SearchBook("Solid");

                Console.ReadLine();

            }
        }
        static void Main(string[] args)
        {
            Run run = new Run();
            run.RunApp();
        }
    }
}
