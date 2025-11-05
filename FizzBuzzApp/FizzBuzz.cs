using System;
using System.Collections.Generic;

namespace FizzBuzzApp
{
    public static class FizzBuzz
    {
        // Returns the FizzBuzz sequence from 1 to 100
        public static List<string> GetFizzBuzzSequence()
        {
            var sequence = new List<string>();

            for (int i = 1; i <= 100; i++)
            {
                sequence.Add(CalculateFizzBuzz(i));
            }
            return sequence;
        }

        // Returns "Fizz", "Buzz", "FizzBuzz", or the number as string
        public static string CalculateFizzBuzz(int number)
        {
            if (number % 3 == 0 && number % 5 == 0) return "FizzBuzz";
            if (number % 3 == 0) return "Fizz";
            if (number % 5 == 0) return "Buzz";
            return number.ToString();
        }
    }
}
