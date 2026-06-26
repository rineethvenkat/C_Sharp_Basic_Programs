using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_Basic_Programs
{
    public class Given_Number_Is_Even_or_Odd
    {

        public static void Even_Odd()
        {
            Console.WriteLine("Check whether the given number is Even or Odd");
            Console.WriteLine("----------------------------------------------------");
            Console.Write("Enter a number : ");
            int num = Convert.ToInt32(Console.ReadLine());
            if (num % 2 == 0)
                Console.WriteLine($"{num} is Even number");
            else
                Console.WriteLine($"{num} is Odd number");

            //using tenerary operator
            Console.WriteLine(num % 2 == 0 ? "Number is even." : "Number is odd.");
        }
    }
}
