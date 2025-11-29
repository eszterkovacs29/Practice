using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Practice
{
    internal class Program

    {
        public class Book
        {
            public string Title { get; private set; }
            public string Author { get; private set; }
            public int Year { get; private set; }
            public List<string> Tags { get; private set; }
            public Book(string title, string author, int year, List<string> tags)
            {
                this.Title = title;
                this.Author = author;
                this.Year = year;
                this.Tags = tags;
            }
            public override string ToString()
            {
                string helper = "";
                foreach(string tag in Tags)
                {
                    helper += tag + " ";
                }
                return $"{this.Title} {this.Year} - {this.Author} ({helper})";
            }
            

        }
        public class LibraryCatalogue
        {
            private List<Book> books;
            public LibraryCatalogue(List<Book> books)
            {
                this.books = books;
            }
            public List<Book> SearchByAuthor(string author)
                
            {
                List<Book> helper = new List<Book>();
                foreach(Book book in books)
                {
                    if (book.Author == author)
                    {
                        helper.Add(book);
                    }
                }
                return helper;
            }
        }


        static void Main(string[] args)
        {

            List<Book> books = new List<Book>
            {
                new Book("Rómeó és Júlia", "Shékszpír", 1625, new List<string> { "romance", "tragedy", "drama" }),
                new Book("Hamlet", "Shékszpír", 1628, new List<string> { "murder-mystery", "tragedy", "ghost story" }),
                new Book("The LAst Wish", "Andrzej VeryPolishName", 1993, new List<string> { "fantasy", "sexy time", "monsters" }),
                new Book("The Door", "Magda Szabó", 1987, new List<string> { "hungary", "friendship", "character death" })
            };
            LibraryCatalogue lc = new LibraryCatalogue(books);
            foreach(Book book in lc.SearchByAuthor("Shékszpír"))
            {
                Console.WriteLine(book.ToString());
            }
            Console.ReadKey();
        }
    }
}
