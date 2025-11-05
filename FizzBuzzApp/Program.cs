using System;
using System.Collections.Generic;

namespace FizzBuzzApp
{
    public class Program
    {
        static void Main(string[] args)
        {
            var values = FizzBuzz.GetFizzBuzzSequence();

            foreach (var value in values)
            {
                Console.WriteLine(value);
            }

            Console.ReadLine();
        }
    }
}
