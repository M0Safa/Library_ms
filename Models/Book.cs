using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Library
{
    internal class Book
    {
        [JsonConstructor]
        public Book(string id,string title, string author, int ISBN, bool available)
        {
            this.ID = id;
            this.Title = title;
            this.Author = author;
            this.ISBN = ISBN;
            this.Available = available;
        }
        public Book(string title, string author, int ISBN) : this(Guid.NewGuid().ToString(), title, author, ISBN, true) { }
        public string ID { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int ISBN { get; set; }
        public bool Available { get; set; }
        

    }
}
