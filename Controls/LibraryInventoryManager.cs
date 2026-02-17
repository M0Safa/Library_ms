using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    internal class LibraryInventoryManager
    {
        public LibraryInventoryManager(List<Book> books ) 
        {
            this.Books = books;
        }
        public List<Book> Books { get; set; }

        public void AddBook(string tiltle,string authoar,int ISBN )
        {
            Book book = new Book(tiltle,authoar,ISBN);    
            Books.Add(book);
        }

        public void RemoveBook(string id)
        {
            Books.RemoveAll((Book book) => book.ID == id && book.Available);
        }
    }
}
