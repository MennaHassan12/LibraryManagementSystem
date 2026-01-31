using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem
{
    internal class Book
    {
       
        public Book(string title, string author, string iSBN)
        {
           Title = title;
            Author = author;
            ISBN = iSBN;
            Availability = true; ;
        }

        public string Title
        {
            get;
            set;
        }
        public string Author
        {
            get;
            set;
        }
        public string ISBN
        {
            get;
            set;
        }
        public bool Availability
        {
            get;
            set;
        }

    }
   
}
