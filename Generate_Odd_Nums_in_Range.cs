using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_Basic_Programs
{
    public class Generate_Odd_Nums_in_Range
    {
        // This C# program generates odd numbers within a range. The Enumerable.Range generates a collection of odd numbers of a specified range. Using foreach loop print the odd numbers in the range.
        public static void Generate_Odd_Numbers()
        {
            Console.WriteLine("Generate Odd Numbers in a Given Range");
            Console.WriteLine("--------------------------------------");

            IEnumerable<int> oddNums = Enumerable.Range(1, 50).Where(x => x % 2 != 0);
            foreach(int num in oddNums)
            {
                Console.WriteLine(num);
            }
        }

       

    }
}
