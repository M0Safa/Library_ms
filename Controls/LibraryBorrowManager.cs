using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    internal class LibraryBorrowManager
    {
        public LibraryBorrowManager(List<Borrow> borrowrecord)
        {
            this.BorrowRecords = borrowrecord;
        }

        public List<Borrow> BorrowRecords { get; set; }

        public void BorrowBook (Member member,Book book, DateOnly borrowdate,TimeSpan maxborrow)
        {
            if(!book.Available)
            {
                Console.WriteLine("this book is not available");
                return;
            }
            Borrow borrow = new Borrow(member.ID, book.ID, borrowdate, DateOnly.MaxValue, maxborrow);
            book.Available = false;
            BorrowRecords.Add(borrow);
            Console.WriteLine("Enjoy your reading!");
        }
        public void ReturnBook (Book book, DateOnly returndate)
        {
            Borrow? borrow = BorrowRecords.Find((Borrow borrow) => borrow.BookID == book.ID && borrow.ReturnDate == DateOnly.MaxValue);
            if (borrow != null)
            {
                TimeSpan difference = DateTime.Now - borrow.BorrowDate.ToDateTime(TimeOnly.MinValue);
                if (difference > borrow.Maxborrow)
                {
                    Console.WriteLine("this borrow has surpassed their allowed borrow duration we are gonna overcharge you :)");
                }
                else
                {
                    Console.WriteLine("Thanks for getting the book back on time!");
                }
                borrow.ReturnDate = returndate;
                book.Available = true;
            }
            else
            {
                Console.WriteLine("wrong Id");

            }
        }

    }
}
