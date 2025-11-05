using System;
using System.Collections.Generic;

namespace FizzBuzzApp
{
    public static class FizzBuzz
    {
        /// <summary>
        /// Generates the FizzBuzz sequence from 1 to 100.
        /// </summary>
        public static List<string> GenerateFizzBuzzSequence()
        {
            var sequence = new List<string>();

            // Loop through numbers 1 to 100 and determine their FizzBuzz value
            for (int i = 1; i <= 100; i++)
            {
                sequence.Add(CalculateFizzBuzz(i));
            }
            return sequence;
        }

        /// <summary>
        /// Returns "Fizz", "Buzz", "FizzBuzz", or the number as a string.
        /// </summary>
        public static string CalculateFizzBuzz(int number)
        {
            // Check divisibility by both 3 and 5 first
            if (number % 3 == 0 && number % 5 == 0) return "FizzBuzz";

            // Check divisibility by 3
            if (number % 3 == 0) return "Fizz";

            // Check divisibility by 5
            if (number % 5 == 0) return "Buzz";

            // Not divisible by 3 or 5, return the number itself
            return number.ToString();
        }
    }
}
