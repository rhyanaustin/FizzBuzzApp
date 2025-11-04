using Xunit;
using FizzBuzzApp;
using System;

namespace TestFizzBuzzApp
{
    public class FizzBuzzTests 
    {
        [Theory]
        [InlineData(1, "1")]
        [InlineData(3, "Fizz")]
        [InlineData(5, "Buzz")]
        [InlineData(15, "FizzBuzz")]
        public void CalculateFizzBuzz_ReturnsExpectedValues(int number, string expected)
        {
            // Act
            var result = FizzBuzz.CalculateFizzBuzz(number);

            // Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void GetValues_Returns100Items()
        {
            // Act
            var results = FizzBuzz.GetValues();

            // Assert
            Assert.Equal(100, results.Count);
        }

        [Fact]
        public void GetValues_ContainsCorrectFizzBuzzSequence()
        {
            // Act
            var results = FizzBuzz.GetValues();

            // Assert
            Assert.Equal("1", results[0]);
            Assert.Equal("Fizz", results[2]);   // 3rd element (index 2) should be "Fizz"
            Assert.Equal("Buzz", results[4]);   // 5th element (index 4) should be "Buzz"
            Assert.Equal("FizzBuzz", results[14]); // 15th element (index 14) should be "FizzBuzz"
        }

    }
}