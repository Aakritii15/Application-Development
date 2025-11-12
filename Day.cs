using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Day
    {
        public void FindDay()
        {
            //USING IF ELSE
            Console.Write("Enter a number (1–7): ");
            int day = int.Parse(Console.ReadLine());

            if (day == 1)
                Console.WriteLine("Sunday");
            else if (day == 2)
                Console.WriteLine("Monday");
            else if (day == 3)
                Console.WriteLine("Tuesday");
            else if (day == 4)
                Console.WriteLine("Wednesday");
            else if (day == 5)
                Console.WriteLine("Thursday");
            else if (day == 6)
                Console.WriteLine("Friday");
            else if (day == 7)
                Console.WriteLine("Saturday");
            else
                Console.WriteLine("Invalid day number");


        }
        public void FindDaySwitch()
        {
            //USING SWITCH//
            Console.Write("Enter a number (1–7): ");
            int day = int.Parse(Console.ReadLine());

            switch (day)
            {
                case 1:
                    Console.WriteLine("Sunday");
                    break;
                case 2:
                    Console.WriteLine("Monday");
                    break;
                case 3:
                    Console.WriteLine("Tuesday");
                    break;
                case 4:
                    Console.WriteLine("Wednesday");
                    break;
                case 5:
                    Console.WriteLine("Thursday");
                    break;
                case 6:
                    Console.WriteLine("Friday");
                    break;
                case 7:
                    Console.WriteLine("Saturday");
                    break;
                default:
                    Console.WriteLine("Invalid day number");
                    break;
            }

        }
    }
}
