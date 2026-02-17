using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static System.Reflection.Metadata.BlobBuilder;

namespace Library
{
    internal class AdminOperator
    {
        private static string BooksFilePath = "books.json";
        private static string MembersFilePath = "members.json";
        private static string BorrowsFilePath = "borrows.json";

        public AdminOperator(string password)
        {
            this.Password = password;
            List<Book>? books = JsonSerializer.Deserialize<List<Book>>(File.ReadAllText(BooksFilePath));
            LibraryInventoryManager = new LibraryInventoryManager(books ?? []);

            List<Member>? members = JsonSerializer.Deserialize<List<Member>>(File.ReadAllText(MembersFilePath));
            LibraryMemberManager = new LibraryMemberManager(members ?? []);

            List<Borrow>? borrows = JsonSerializer.Deserialize<List<Borrow>>(File.ReadAllText(BorrowsFilePath));
            BorrowManager = new LibraryBorrowManager(borrows ?? []);
        }
        public void SaveOnExit()
        {
            File.WriteAllText(BooksFilePath, JsonSerializer.Serialize(LibraryInventoryManager.Books));
            File.WriteAllText(MembersFilePath, JsonSerializer.Serialize(LibraryMemberManager.Members));
            File.WriteAllText(BorrowsFilePath, JsonSerializer.Serialize(BorrowManager.BorrowRecords));
        }

        public LibraryInventoryManager LibraryInventoryManager { get; set; }
        public LibraryMemberManager LibraryMemberManager { get; set; }
        public LibraryBorrowManager BorrowManager { get; set; }
        public string Password { get; set; }
        public void RegisterMember(string name)
        {
            LibraryMemberManager.Register(name);
        }
        public void BorrowBook(string bookID, string memberID, uint maxBorrowDays)
        {
            DateOnly borrowDate = DateOnly.FromDateTime(DateTime.Now);
            TimeSpan maxBorrow = TimeSpan.FromDays(maxBorrowDays);
            Book? selectedBook = LibraryInventoryManager.Books.Find((Book book) => book.ID == bookID);
            Member? selectedMember = LibraryMemberManager.Members.Find((Member member) => member.ID == memberID);
            if (selectedBook == null || selectedMember == null)
                return;

            BorrowManager.BorrowBook(selectedMember, selectedBook, borrowDate, maxBorrow);
        }
        public void ReturnBook(string bookID)
        {
            DateOnly returnDate = DateOnly.FromDateTime(DateTime.Now);
            Book? selectedBook = LibraryInventoryManager.Books.Find((Book book) => book.ID == bookID);
            if (selectedBook == null)
            {
                Console.WriteLine("wrong Id");
                return;
            }

            BorrowManager.ReturnBook(selectedBook, returnDate);
        }
        public void AddBook(string title, string author, int ISBN)
        {
            LibraryInventoryManager.AddBook(title, author, ISBN);
        }
        public void RemoveBook (string bookID)
        {
            LibraryInventoryManager.RemoveBook (bookID);
        }
        public void CheckOverdueBorrow ()
        {
            foreach(Borrow borrow in BorrowManager.BorrowRecords)
            {
                if (borrow.ReturnDate == DateOnly.MaxValue)
                {
                    TimeSpan difference= DateTime.Now - borrow.BorrowDate.ToDateTime(TimeOnly.MinValue);
                    if (difference > borrow.Maxborrow)
                    {
                        Console.WriteLine($"the member with ID:{borrow.MemberID} has surpassed their allowed borrow duration off book with ID:{borrow.BookID}");
                    }

                }
                
            }

        }
        public void CheckBorrowlist (string id)
        {
            bool f= false;
            foreach (Borrow borrow in BorrowManager.BorrowRecords)
            {
                if(borrow.MemberID == id)
                {
                    f = true;
                    Book? selectedBook = LibraryInventoryManager.Books.Find((Book book) => book.ID ==borrow.BookID);
                    Console.Write($"The book:{selectedBook.Title} with  ID:{selectedBook.ID} was borrowed in {borrow.BorrowDate} ");
                    if (borrow.ReturnDate == DateOnly.MaxValue)
                    {
                        TimeSpan difference = DateTime.Now - borrow.BorrowDate.ToDateTime(TimeOnly.MinValue);
                        if (difference > borrow.Maxborrow)
                        {
                            Console.WriteLine("this borrow has surpassed their allowed borrow duration");
                        }
                        else
                        {
                            int n=(int)borrow.Maxborrow.Days - (int)difference.Days;
                            Console.WriteLine($"you still have {n} day to return this book");
                        }

                    }
                    else
                    {
                        Console.WriteLine("has been returned");
                    }
                }
            }
            if (!f) Console.WriteLine("No borrow record.");
        }
        public bool CheckLogin (string name, string id)
        {
            Member? selectedMember = LibraryMemberManager.Members.Find((Member member) => member.ID == id && member.Name==name);
            if (selectedMember != null) return true;
            return false;

        }
        public void Search (int isbn)
        {
            Book? selectedBook = LibraryInventoryManager.Books.Find((Book book) => book.ISBN == isbn && book.Available);
            if (selectedBook != null)
            {
                Console.WriteLine($"the book with this ISBN is available to borrow with ID:{selectedBook.ID}");
            }
            else
            {
                Console.WriteLine("this book is not available");
            }

        }
            



    }
}
