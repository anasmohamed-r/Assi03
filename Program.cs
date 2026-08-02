using Microsoft.VisualBasic;
using System;
using System.Text;
using static System.Reflection.Metadata.BlobBuilder;

namespace Assi1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1, Q2
            /*double[] prices = {25.5 , 40.0 , 33.75 };

              Console.WriteLine(prices[1]); //40*/


            /* int[,] shelfcopy = { { 3, 5 }, { 1, 4 } };
             Console.WriteLine(shelfcopy[1, 0]); //1*/




            #endregion

            #region Q3,Q4
            // PrintWelcomeMessage();

            //PrintBookTitle("Clean Code");

            #endregion

            #region Q5,Q6
            //  int pages = 400;
            // AddBounsPages(pages); //expexted to see 400 because this is pass by value when you pass by value a copy is made Modifying the copy inside the method does not affect the original variable in Main 

            /*   double[] prices2 = { 25.5, 40.0 };
               ApplyDiscount(prices2);
               Console.WriteLine("Q6 Output (prices2[0]): " + prices2[0]); //expected to see 20.5 Arrays are reference types Passing it by value passes a copy of the reference which still points to the same object */

            #endregion

            #region Q7
            /*   int pages = 400;
               AddBounsPagesByRef(ref pages);
               Console.WriteLine("Pages :" + pages);*/

            #endregion


            #region Q8
            /*  double[] prices3 = { 25.5, 40.0 };
              ReplaceArray(ref prices3);
              Console.WriteLine("Q8 Output (prices3.Length): " + prices3.Length); */

            #endregion



            #region Q9
            /*  if (TryGetPrice("Clean Code", out double price))
              {
                  Console.WriteLine("Q9 Output: Found price: " + price);
              }*/
            #endregion




            #region Q10,Q11
            /* PrintBookInfo("The Pragmatic Programmer");
             PrintBookInfo("Design Patterns", 450);


             PrintBookInfo(pages: 500, title: "Refactoring"); */
            #endregion





            #region Q12
            //  PrintAllTitles("Clean Code", "Design Patterns", "Refactoring");
            #endregion
















        }

        #region Q3,Q4

        /*static void PrintWelcomeMessage()
        {
            Console.WriteLine("hello to library");
        }*/

        /*static void PrintBookTitle(string title)
       {
           Console.WriteLine("book TiTle :" + title);
       }*/

        #endregion

        #region Q5,Q6
        /* static void AddBounsPages(int pages)
         {
             pages += 50;
         }*/

        /*  static void ApplyDiscount(double[] prices)
          {
              prices[0] -= 5;
          }*/

        #endregion


        #region Q7

        /*  static void AddBounsPagesByRef(ref int pages)
          {
              pages += 50;
          }*/

        #endregion


        #region Q8
        /* static void ReplaceArray(ref double[] prices)
         {
             prices = new double[] { 10.0, 12.5, 15.0 };
         }*/
        #endregion

        #region Q9
        /*  static bool TryGetPrice(string title, out double price)
          {
              if (title == "Clean Code")
              {
                  price = 25.5;
                  return true;
              }
              price = 0;
              return false;
          }*/
        #endregion




        #region Q10,Q11
        /*  static void PrintBookInfo(string title, int pages = 300)
          {
              Console.WriteLine($"Title: {title}, Pages: {pages}");
          }*/
        #endregion


        #region Q12
        /*   static void PrintAllTitles(params string[] titles)
           {
               foreach (string title in titles)
               {
                   Console.WriteLine(title);
               }
           }*/
        #endregion
























































































    }
}



