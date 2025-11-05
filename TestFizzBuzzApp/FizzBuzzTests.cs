using Xunit;
using FizzBuzzApp;
using System.Collections.Generic;

namespace FizzBuzzApp.Tests
{
    public class FizzBuzzTests 
    {
        // Verify that CalculateFizzBuzz returns the correct value for various inputs.
        // This uses a parameterized test to cover multiple scenarios: normal numbers, multiples of 3, multiples of 5, and multiples of both.
        [Theory]
        [InlineData(1, "1")]
        [InlineData(2, "2")]
        [InlineData(3, "Fizz")]
        [InlineData(9, "Fizz")]
        [InlineData(5, "Buzz")]
        [InlineData(10, "Buzz")]
        [InlineData(15, "FizzBuzz")]
        [InlineData(30, "FizzBuzz")]
        public void CalculateFizzBuzz_ReturnsExpectedValues(int number, string expected)
        {
            // Act
            var result = FizzBuzz.CalculateFizzBuzz(number);

            // Assert
            Assert.Equal(expected, result);
        }

        // Ensure that GetFizzBuzzSequence returns exactly 100 items.
        // This checks that the sequence covers numbers 1 through 100.
        [Fact]
        public void GetFizzBuzzSequence_Returns100Items()
        {
            // Act
            var results = FizzBuzz.GetFizzBuzzSequence();

            // Assert
            Assert.Equal(100, results.Count);
        }

        // Validate that key positions in the FizzBuzz sequence are correct.
        // Confirms that the sequence contains expected Fizz, Buzz, and FizzBuzz values at representative indices.
        [Fact]
        public void GetFizzBuzzSequence_ContainsCorrectFizzBuzzSequence()
        {
            // Act
            var results = FizzBuzz.GetFizzBuzzSequence();

            // Assert
            Assert.Equal("1", results[0]);      // index 0 should be "1"
            Assert.Equal("Fizz", results[2]);   // index 2 should be "Fizz"
            Assert.Equal("Buzz", results[4]);   // index 4 should be "Buzz"
            Assert.Equal("FizzBuzz", results[14]); // index 14 should be "FizzBuzz"
        }

    }
}