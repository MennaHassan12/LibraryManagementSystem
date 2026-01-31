using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace LibraryManagementSystem
{
    internal class Library
    {
        List<Book> books = new List<Book>();

        public void AddBook(Book newBook)
        {
            books.Add(newBook);
            Console.WriteLine($"Book '{newBook.Title}' added.");
        }
        public void SearchBook(string input)
        {
            bool found = false;

            for (int i = 0; i < books.Count; i++)
            {
                string bookTitle = books[i].Title;
                string bookAuthor = books[i].Author;

               
                for (int k = 0; k <= bookTitle.Length - input.Length; k++)
                {
                    bool match = true;
                    for (int j = 0; j < input.Length; j++)
                    {
                        if (input[j] != bookTitle[k + j])
                        {
                            match = false;
                            break;
                        }
                    }

                    if (match)
                    {
                        Console.WriteLine($"Found: {books[i].Title} by {books[i].Author}");
                        found = true;
                        break; 
                               }
                }

                if (found) continue; 

                
                for (int k = 0; k <= bookAuthor.Length - input.Length; k++)
                {
                    bool match = true;
                    for (int j = 0; j < input.Length; j++)
                    {
                        if (input[j] != bookAuthor[k + j])
                        {
                            match = false;
                            break;
                        }
                    }

                    if (match)
                    {
                        Console.WriteLine($"Found: {books[i].Title} by {books[i].Author}");
                        found = true;
                        break; 
                    }
                }
            }

            if (!found)
            {
                Console.WriteLine("No book found with that title or author.");
            }
        }
        public void BorrowBook(string input)
        {
            bool found = false;

            for (int i = 0; i < books.Count; i++)
            {
                string bookTitle = books[i].Title;

                
                for (int k = 0; k <= bookTitle.Length - input.Length; k++)
                {
                    bool match = true;
                    for (int j = 0; j < input.Length; j++)
                    {
                        if (input[j] != bookTitle[k + j])
                        {
                            match = false;
                            break;
                        }
                    }

                    if (match)
                    {
                        found = true;
                        if (books[i].Availability)
                        {
                            books[i].Availability = false;
                            Console.WriteLine("You borrowed '" + books[i].Title + "'");
                        }
                        else
                        {
                            Console.WriteLine("Book already borrowed");
                        }
                        break;
                    }
                }

                if (found) break; 
            }

            if (!found)
            {
                Console.WriteLine("Book not found");
            }
        }
        public void ReturnBook(string input)
        {
            bool found = false;

            for (int i = 0; i < books.Count; i++)
            {
                string bookTitle = books[i].Title;

                for (int k = 0; k <= bookTitle.Length - input.Length; k++)
                {
                    bool match = true;
                    for (int j = 0; j < input.Length; j++)
                    {
                        if (input[j] != bookTitle[k + j])
                        {
                            match = false;
                            break;
                        }
                    }

                    if (match)
                    {
                        found = true;
                        if (!books[i].Availability)
                        {
                            books[i].Availability = true;
                            Console.WriteLine($"You returned '{ books[i].Title }'");
                        }
                        else
                        {
                            Console.WriteLine("Book was not borrowed");
                        }
                        break; 
                    }
                }

                if (found) break; 
            }

            if (!found)
            {
                Console.WriteLine("Book not found");
            }
        }
    }
}
