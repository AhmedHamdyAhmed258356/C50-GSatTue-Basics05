using Microsoft.VisualBasic;
using System.Drawing;

namespace C50_GSatTue_Basics05
{
    enum Genre { Fiction,NonFiction,Science}
    class Book
    {
        private string password = "secret";
        internal int copiesInStock = 5;
        public string? Title;
        public Genre Genre {  get; set; }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //Add a private string password = "secret"; field to a Book class. Try to print it from Main
            // (outside the class). What happens, and why?
            // Answer: Compilation error because 'password' is private and only accessible inside Book
            //Book book = new Book();
            //Console.WriteLine(book.password);//error!!!!
            #endregion
            #region Q2
            //Add an internal int copiesInStock = 5; field to Book. Print it from Main. Does it compile?
            // Why ?
            //// Answer: Yes, it compiles and prints 5 because 'internal' allows access anywhere in the same project
            //Book book = new Book();
            //Console.WriteLine(book.copiesInStock);
            #endregion
            #region Q3
            //Add a public string Title; field to Book. Set it and print it from Main
            //Book book = new Book();
            //book.Title = "clean code";
            //Console.WriteLine($"Title is:{book.Title}");
            #endregion
            #region Q4
            //Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book,
            //assign it Genre.Science, and print it.
            //Book book = new Book();
            //book.Genre = Genre.Science;
            //Console.WriteLine($"Q4: Genre = {book.Genre}");
            #endregion
            #region Q5
            ////Using the Genre enum above, print the underlying int value of
            ////Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int
            //Console.WriteLine((int)Genre.Fiction);
            //Console.WriteLine((int)Genre.NonFiction);
            //Console.WriteLine((int)Genre.Science);
            #endregion
            #region Q6
            //Given int genreNumber = 1;, cast it into a Genre value and print the result.
            //int genreNumber = 1;
            //Genre g = (Genre)genreNumber;
            //Console.WriteLine(g);
            #endregion
            #region Q7
            //Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it.
            //Genre genre = Genre.Fiction;
            //string text = genre .ToString();
            //Console.WriteLine(text);
            #endregion
            #region Q8
            //Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and
            // print the result.
            //string genreText = "Science";
            //Genre parsed=(Genre)Enum.Parse(typeof(Genre), genreText);
            //Console.WriteLine(parsed);

            #endregion
            #region Q9
            //Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to
            // attempt the conversion.Print "Unknown genre" if it fails.
            string genreText ="Mystery";
            if (Enum.TryParse(genreText, true, out Genre result))

            {
                Console.WriteLine(result);
            }
            else 
            {
                Console.WriteLine("Unkniw genre");
            }
            #endregion
        }
    }
}
