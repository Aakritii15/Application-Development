using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Loops
    {
        public void SumFrom1ToN()
        {
            Console.Write("Enter a number N: ");
            int N = int.Parse(Console.ReadLine());
            int sum = 0;

            for (int i = 1; i <= N; i++)
            {
                sum += i;
            }
            Console.WriteLine("Sum from 1 to " + N + " is: " + sum);
        }
        public void PrintNumbersWhileLoop()
        {
            int i = 1;
            while (i <= 20)
            {
                if (i % 4 == 0)
                {
                    i++;
                    continue;
                }

                if (i == 15)
                    break;

                Console.WriteLine(i);
                i++;
            }
        }
        public void SumArrayUsingForEach()
        {
            int[] numbers = { 2, 5, 8, 10, 3 };
            int sum = 0;

            foreach (int num in numbers)
            {
                sum += num;
            }
            Console.WriteLine("Sum of array elements: " + sum);
        }

    }
}
