using System;
using System.Collections.Generic;

namespace FizzBuzzApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Get the full FizzBuzz sequence from 1 to 100
            var values = FizzBuzz.GenerateFizzBuzzSequence();

            // Print each value to the console
            foreach (var value in values)
            {
                Console.WriteLine(value);
            }

            // Pause the console only while debugging
            // (Won’t run in Release mode or automated tests)
            #if DEBUG
            Console.ReadLine();
            #endif
        }
    }
}
