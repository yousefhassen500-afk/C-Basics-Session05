using Microsoft.VisualBasic;
using System.Drawing;

namespace C__Basics_Session05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, Yousef !");

            Book b1 = new Book();


            #region Q1 
            //Add a private string password = "secret"; field to a Book class. Try to print it from Main
            //  (outside the class). What happens, and why?

            //   Book b1 =new Book();

            // Console.WriteLine(b1.password);  //  it won't appear from Beginging as it won't appear unless it is inside the class  as it is private 


            #endregion


            #region Q2

            //Add an internal int copiesInStock = 5; field to Book. Print it from Main. Does it compile  Why ?


            // Console.WriteLine(b1.copiesInStock);       // yes it \ll run and compile as it was  initialzed as internal and 'd be seen for the namespace 

            #endregion



            #region Q3

            //Add a public string Title; field to Book. Set it and print it from Main.

            //b1.title="Programming in New World ";
            //Console.WriteLine(b1.title);

            #endregion

            #region Q4
            //Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book,
            //  assign it Genre.Science, and print it.


            //  b1.genre = Genre.Science;
            //  Console.WriteLine(b1.genre);

            #endregion



            #region Q5
            //Using the Genre enum above, print the underlying int value of
            //  Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int.

            //Console.WriteLine(((int)Genre.Fiction));
            //Console.WriteLine(((int)Genre.NonFiction));
            //Console.WriteLine(((int)Genre.Science));

            #endregion


            #region Q6

            //Given int genreNumber = 1;, cast it into a Genre value and print the result.

            //int genreNumber =  1;

            //Genre g=new Genre();
            //g = (Genre)genreNumber;
            //Console.WriteLine(g);
            #endregion


            #region Q7

            //Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it.

            //Genre genre = Genre.Fiction;

            //Console.WriteLine(genre.ToString());
            #endregion


            #region Q8
            //Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and  print the result.

            //string genreText = "Science";

            //Genre g1 ;
            //g1= Enum.Parse<Genre>(genreText);

            //Console.WriteLine(g1);


            #endregion

            #region Q9

            //Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to
            //attempt the conversion.Print "Unknown genre" if it fails.

           // bool isparsed;
          //  string genreText = "Mystery";

          //  Genre g1;
          //  bool isparsed;
            //try
            //{
            //    g1 = (Genre)Enum.Parse(typeof(Genre), genreText);

            //    Console.WriteLine(g1);
            //}
            //catch (Exception)
            //{

            //    Console.WriteLine("Unknown Genre"); ;
            //}

            //isparsed = Enum.TryParse<Genre>(genreText,out g1);

            //if (isparsed) {

            //    Console.WriteLine(g1);
            //}
            //else
            //{
            //    Console.WriteLine("Unknown Genre");
            //}
            #endregion
        }
    }
}
