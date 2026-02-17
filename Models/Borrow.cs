using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Library
{
    internal class Borrow
    {
        [JsonConstructor]
        public Borrow(string memberID, string bookID, DateOnly borrowdate,DateOnly returndate ,TimeSpan maxborrow) 
        { 
            this.Maxborrow = maxborrow;
            this.MemberID = memberID;
            this.BookID = bookID;
            this.BorrowDate = borrowdate;
            this.ReturnDate = returndate;
        
        }
        public string MemberID { get; set; }

        public string BookID { get; set; }
        public DateOnly BorrowDate { get; set; }
        public DateOnly ReturnDate { get; set; }
        public TimeSpan Maxborrow { get; set; }

    }
}
