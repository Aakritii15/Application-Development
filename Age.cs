using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Age

    {
        public void CheckAgeCategory()
        {
            Console.Write("Enter your age: ");
            int age = int.Parse(Console.ReadLine());

            if (age < 13)
                Console.WriteLine("Child");
            else if (age >= 13 && age <= 19)
                Console.WriteLine("Teenager");
            else if (age >= 20)
                Console.WriteLine("Adult");
        }

        public void CheckAge()
        {
            Console.Write("Enter your age: ");
            int age = int.Parse(Console.ReadLine());

            switch (age)
            {
                case < 13:
                    Console.WriteLine("Child");
                    break;
                case >= 13 and <= 19:
                    Console.WriteLine("Teenager");
                    break;
                default:
                    Console.WriteLine("Adult");
                    break;
            }
        }
    }
} 