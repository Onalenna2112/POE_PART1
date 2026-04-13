using System;

namespace POE_PART1
{
    internal class InputHandler
    {
        // Method to get valid user input
        public static string GetValidInput()
        {
            string input = Console.ReadLine() ?? "";

            // Check if input is empty
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Please enter something.");
                Console.ResetColor();

                return GetValidInput(); // ask again
            }

            return input.ToLower(); // return clean input
        }
    }
}
