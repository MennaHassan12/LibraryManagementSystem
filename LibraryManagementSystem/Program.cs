namespace LibraryManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
                Library library = new Library();

                
                library.AddBook(new Book("The Great Gatsby", "F. Scott Fitzgerald", "9780743273565"));
                library.AddBook(new Book("To Kill a Mockingbird", "Harper Lee", "9780061120084"));
                library.AddBook(new Book("1984", "George Orwell", "9780451524935"));

               
                Console.WriteLine("\nSearching and borrowing books");
                library.BorrowBook("Gatsby");
                library.BorrowBook("1984");
                library.BorrowBook("Harry Potter"); 

                
                Console.WriteLine("\nReturning books");
                library.ReturnBook("Gatsby");
                library.ReturnBook("Harry Potter"); 

                Console.ReadLine();
            }
        }
    }
