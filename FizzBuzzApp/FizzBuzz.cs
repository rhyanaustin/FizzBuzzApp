using System;

namespace FizzBuzzApp
{
    public static class FizzBuzz
    {
        public static List<string> GetValues()
        {
            var valuesList = new List<string>();

            for (int i = 1; i <= 100; i++)
            {
                 var value = CalculateFizzBuzz(i);
                    valuesList.Add(value);
            }
            return valuesList;
        }

        public static string CalculateFizzBuzz(int number)
        {
            if (number % 15 == 0) return "FizzBuzz";
            if (number % 3 == 0) return "Fizz";
            if (number % 5 == 0) return "Buzz";
            return number.ToString();
        }
    }
}
