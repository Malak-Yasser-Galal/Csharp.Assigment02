using Session02;
using System;
namespace Assigment02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1) enter a number and print it
            //Console.WriteLine("1) Enter a number:");
            //int num = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("You entered: " + num);
            //-----------------------------------------------------

            //2)
            //    string text = "123abc";
            //    int n = Convert.ToInt32(text);
            //    Console.WriteLine(n);
            //it will throw a FormatException because "123abc" is not a valid integer.
            //------------------------------------

            //3) Floating-point arithmetic operation

            //double a = 10.0, b = 4.0;
            //double result = a / b;
            //Console.WriteLine("Result = " + result); // 2.5
            //------------------------------------
            // 4) Extract substring
            //Console.WriteLine("4) Extract substring:");
            //string str = "Computer Science";
            //string sub = str.Substring(0, 11);
            //Console.WriteLine("Substring = " + sub);
            //------------------------------------

            // 5) Value type assignment
            //Console.WriteLine("5) Value type assignment:");
            //int x = 10;
            //int y = x;
            //x = 5;
            //Console.WriteLine("x = " + x);
            //Console.WriteLine("y = " + y); // y not affected
            //------------------------------------
            // 6) Reference type assignment
            //Class1 p1 = new Class1(5, 10);

            //// Assign reference of p1 to p2
            //Class1 p2 = p1;

            //Console.WriteLine("Before change:");
            //Console.WriteLine("p1.x = " + p1.x);
            //Console.WriteLine("p2.x = " + p2.x);

            //// Modify the object through p1
            //p1.x = 20;

            //Console.WriteLine("After changing p1.x:");
            //Console.WriteLine("p1.x = " + p1.x);
            //Console.WriteLine("p2.x = " + p2.x);
            //------------------------------------
            // 7) Combine two strings
            //Console.WriteLine("7) Combine two strings:");
            //string s1 = "Hello";
            //string s2 = "World";
            //string combined = s1 + " " + s2;
            //Console.WriteLine(combined);
            //------------------------------------
            #region mcq questions
            //8)
            //int d;
            //d = Convert.ToInt32(!(30 < 20));
            //Console.WriteLine("d = " + d);
            //the result will be 1 because the expression !(30 < 20) gives  true, which is converted to 1.
            //---------------------------------------
            //9)
            //Console.WriteLine("9) Output question:");
            //Console.WriteLine(13 / 2 + " " + 13 % 2);
            //the output: 6 1 as it string concatenation happens after the division and modulus operations.
            //---------------------------------------
            //10)
            //int num = 1, z = 5;
            //if (!(num <= 0))
            //    Console.WriteLine(++num + z++ + " " + ++z);
            //else
            //    Console.WriteLine(--num + z-- + " " + --z);
            //The output :7 7 as if condition is true, so it executes the first Console.WriteLine statement.





            #endregion
        }
    }
}
