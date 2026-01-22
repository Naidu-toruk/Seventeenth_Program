using System;

namespace Seventeenth_Program
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Question 17:
            // Check whether a number is Armstrong or not.
            
            
            Console.Write("Enter number: ");
            int n = int.Parse(Console.ReadLine());
            int temp = n, sum = 0;

            while (n > 0)
            {
                int r = n % 10;
                sum += r * r * r *r *r;
                n /= 10;
            }

            if (sum == temp)
                Console.WriteLine("Armstrong Number");
            else
                Console.WriteLine("Not an Armstrong Number");

            Console.ReadLine();
        }
    }
}
