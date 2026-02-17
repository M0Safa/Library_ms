using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    internal class Program
    {
        public static void Main()
        {
            AdminOperator admin = new AdminOperator("12345678");
            string name, Id;
            int n = 0, n1 = 0, n2 = 0;
            while (n != 4)
            {
                Console.WriteLine("Choose how do you want to acess:\n1:Register a new member\n2:Login as member:\n3:Login as admin\n4:Exit");
                while (!int.TryParse(Console.ReadLine(), out n))
                {
                    Console.WriteLine("That's not a valid integer. Please enter a valid integer:");
                }
                switch (n)
                {
                    case 1:
                        {
                            Console.WriteLine("Enter your name:");
                            string Name = Console.ReadLine();
                            admin.RegisterMember(Name);
                            break;
                        }
                    case 2:
                        {
                            n1 = 0;
                            Console.WriteLine("Enter your Name:");
                            name = Console.ReadLine();
                            Console.WriteLine("Enter your ID:");
                            Id = Console.ReadLine();
                            while (n1 != 5)
                            {
                                if (admin.CheckLogin(name, Id))
                                {
                                    Console.WriteLine($"Hello {name} choose  what task do you want:\n 1:Borrow a book\n 2:Return a book\n 3:Check your borrow record\n 4:Search by ISBN \n 5:Exit");
                                    while (!int.TryParse(Console.ReadLine(), out n1))
                                    {
                                        Console.WriteLine("That's not a valid integer. Please enter a valid integer:");
                                    }
                                    switch (n1)
                                    {
                                        case 1:
                                            {
                                                Console.WriteLine("this is the list of availables books:");
                                                foreach (Book book in admin.LibraryInventoryManager.Books)
                                                {
                                                    if (book.Available != false)
                                                    {
                                                        Console.WriteLine($"{book.Title} Writed by {book.Author} ISBN:{book.ISBN} ID:{book.ID}");
                                                    }
                                                }
                                                Console.WriteLine("Enter book's ID:");
                                                string Bookid = Console.ReadLine();
                                                Console.WriteLine("Enter Maxduration in days:");
                                                uint max;
                                                while (!uint.TryParse(Console.ReadLine(), out max))
                                                {
                                                    Console.WriteLine("That's not a valid integer. Please enter a valid integer:");
                                                }
                                                admin.BorrowBook(Bookid, Id, max);
                                                break;

                                            }
                                        case 2:
                                            {
                                                Console.WriteLine("Enter book's ID:");
                                                string id = Console.ReadLine();
                                                admin.ReturnBook(id);
                                                break;
                                            }
                                        case 3:
                                            {
                                                admin.CheckBorrowlist(Id);
                                                break;
                                            }
                                        case 4:
                                            {
                                                int isbn;
                                                Console.WriteLine("Enter the ISBN:");
                                                while (!int.TryParse(Console.ReadLine(), out isbn))
                                                {
                                                    Console.WriteLine("That's not a valid integer. Please enter a valid integer:");
                                                }
                                                admin.Search(isbn);
                                                break;
                                            }
                                    }

                                }
                                else
                                {
                                    Console.WriteLine("wrong name or password");
                                    n1 = 5;
                                }
                            }
                            break;
                        }
                    case 3:
                        {
                            n2 = 0;
                            Console.WriteLine("Enter admin's password");
                            string password = Console.ReadLine();
                            if (password == admin.Password)
                            {
                                while (n2 != 4)
                                {
                                    Console.WriteLine("Welcome back sir choose what task do you want:\n 1:Add a new book \n 2:Remove a book \n 3:Check overdue borrow \n 4:Exit");
                                    while (!int.TryParse(Console.ReadLine(), out n2))
                                    {
                                        Console.WriteLine("That's not a valid integer. Please enter a valid integer:");
                                    }
                                    switch (n2)
                                    {
                                        case 1:
                                            {
                                                Console.WriteLine("Enter book's title:");
                                                string title = Console.ReadLine();
                                                Console.WriteLine("Enter book's author:");
                                                string author = Console.ReadLine();
                                                Console.WriteLine("Enter book's ISBN:");
                                                int ISBN;
                                                while (!int.TryParse(Console.ReadLine(), out ISBN))
                                                {
                                                    Console.WriteLine("That's not a valid integer. Please enter a valid integer:");
                                                }
                                                admin.AddBook(title, author, ISBN);
                                                break;
                                            }
                                        case 2:
                                            {
                                                Console.WriteLine("Enter book's ID:");
                                                string id = Console.ReadLine();
                                                admin.RemoveBook(id);
                                                break;

                                            }
                                        case 3:
                                            {
                                                admin.CheckOverdueBorrow();
                                                break;
                                            }
                                    }
                                }
                            }
                            else
                            {
                                Console.WriteLine("Wrong password!!!");
                            }
                            break;
                        }
                    case 4:
                        {
                            admin.SaveOnExit();
                            break;
                        }
                }
            }
        }
    }
}
