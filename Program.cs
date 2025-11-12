
using System;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Operators op = new Operators();
            op.Add(20, 4);
            op.Subtract(20, 4);
            op.Multiply(20, 4);
            op.Divide(20, 4);
            op.OddEvenFinder(8);
            
            //Task2//
            NullOperations no = new NullOperations();
            no.PerformNullChecks();

            //Task3//
            Age age = new Age();
            age.CheckAgeCategory();
            age.CheckAge();

            //Task4//
            Day df = new Day();
            df.FindDay();
            df.FindDaySwitch();
            
            //Task 5//
            Loops lp = new Loops();
            lp.SumFrom1ToN();
            lp.PrintNumbersWhileLoop();
            lp.SumArrayUsingForEach();

            //Task6//
            ExceptionDemo exDemo = new ExceptionDemo();
            exDemo.NumberConversion();
            exDemo.PasswordCheck();
        }
    }
}