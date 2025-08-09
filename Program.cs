using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARRAY_17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = new int[8];

            Console.WriteLine("Enter 8 whole numbers");

            for (int i = 0; i < 8; i++)
            {
                while (true)
                {
                    Console.Write($"Number {i + 1}: ");
                    if (int.TryParse(Console.ReadLine(), out numbers[i]))
                    {
                        break;
                    }
                    Console.WriteLine("Invalid input.");
                }
            }
            Console.WriteLine("\nResults");
            Console.WriteLine("| Number | Prime Status | Binary Equivalent | Even/Odd |");
        
            foreach (int number in numbers)
            {
                bool isPrime = IsPrime(number);
                string binaryEquivalent = Convert.ToString(number, 2);
                string evenOddStatus = (number % 2 == 0) ? "Even" : "Odd";

                Console.WriteLine($"| {number,6} | {isPrime,12} | {binaryEquivalent,17} | {evenOddStatus,8} |");
            }
        }
        static bool IsPrime(int number)
        {
            if (number <= 1) return false;
            for (int i = 2; i <= Math.Sqrt(number); i++)
            {
                if (number % i == 0) return false;
            }
            return true;
        }
    }
}
        

