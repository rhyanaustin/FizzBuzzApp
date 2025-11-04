using System.Security.Cryptography.X509Certificates;
using FizzBuzzApp;

namespace FizzBuzzApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var values = FizzBuzz.GetValues();

            foreach (var value in values)
            {
                Console.WriteLine(value);
            }
        }
    }
}
