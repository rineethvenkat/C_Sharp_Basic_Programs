using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_Basic_Programs
{
    public class Reverse_A_Number
    {
        public static void Reverse_Number()
        {
            Console.WriteLine("Reversing a number");
            Console.WriteLine("----------------------------------------");
            int number, reversed = 0;
            Console.WriteLine("Enter a number: ");
            number = Convert.ToInt32(Console.ReadLine());
            int originalNumber = number;
            while (number > 0)
            {
                reversed = reversed * 10 + number % 10; // Append the last digit to reversed
                number /= 10; // Remove the last digit
            }
            Console.WriteLine($"The reverse of {originalNumber} is: {reversed}");

            //checking if the number is palindrome or not
            if (originalNumber == reversed)
            {
                Console.WriteLine($"{originalNumber} is a palindrome number.");
            }
            else
            {
                Console.WriteLine($"{originalNumber} is not a palindrome number.");
            }
        }


    }
}
