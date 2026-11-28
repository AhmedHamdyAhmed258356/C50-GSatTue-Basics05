namespace C50_GSatTue_Basics05
{
    enum Genre { Fiction,NonFiction,Science}
    class Book
    {
        private string password = "secret";
        internal int copiesInStock = 5;
        public string Title;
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
            Book book = new Book();
            Console.WriteLine(book.password);//error!!!!
            #endregion
    }
}
}
