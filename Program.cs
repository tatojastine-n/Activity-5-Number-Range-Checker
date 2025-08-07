using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Number_Range_Checker
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = new int[10];
            int evenCount = 0;
            int oddCount = 0;
            int divisibleByFiveCount = 0;

            Console.WriteLine("Enter 10 integers:");
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.Write($"Integer {i + 1}: ");
                
                while (true)
                {
                    if (int.TryParse(Console.ReadLine(), out int number))
                    {
                        numbers[i] = number; 
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Please enter a valid integer.");
                    }
                }
            }
            foreach (int number in numbers)
            {
                if (number % 2 == 0) // Check if the number is even
                {
                    evenCount++;
                }
                else // The number is odd
                {
                    oddCount++;
                }

                if (number % 5 == 0) // Check if the number is divisible by 5
                {
                    divisibleByFiveCount++;
                }
            }
            Console.WriteLine($"\nCount of even numbers: {evenCount}");
            Console.WriteLine($"Count of odd numbers: {oddCount}");
            Console.WriteLine($"Count of numbers divisible by 5: {divisibleByFiveCount}");
        }
    }
}
