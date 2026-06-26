using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_Basic_Programs
{
    public class Swap_Two_Numbers
    {
        // This method swaps two numbers without using a temporary variable
        public static void Swap_Numbers() 
        {
            Console.WriteLine("Swapping Two numbers");
            Console.WriteLine("----------------------------------------");
            int num1, num2, temp;
            Console.WriteLine("Enter the first number: ");
            num1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter the second number: ");
            num2 = Convert.ToInt32(Console.ReadLine());

            temp = num1;
            num1 = num2;
            num2 = temp;
            Console.WriteLine("After swapping: ");
            Console.WriteLine($"First number: {num1}");
            Console.WriteLine($"Second number: {num2}");
        }
    }
}
