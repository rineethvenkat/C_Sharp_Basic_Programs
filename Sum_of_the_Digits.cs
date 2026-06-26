using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_Basic_Programs
{
    public class Sum_of_the_Digits
    {
        public static void Calculate_Sum_of_Digits()
        {
            Console.WriteLine("Calculating the sum of the digits of a number");
            Console.WriteLine("----------------------------------------");
            int number, sum = 0;
            Console.WriteLine("Enter a number: ");
            number = Convert.ToInt32(Console.ReadLine());
            int originalNumber = number;
            while (number > 0)
            {
                sum += number % 10; // Add the last digit to sum
                number /= 10; // Remove the last digit
            }
            Console.WriteLine($"The sum of the digits of {originalNumber} is: {sum}");
        }
    }
}
