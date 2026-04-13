using System;

namespace POE_PART1
{
    internal class Chatbot
    {
        private string userName = "";

        // Main method to start chatbot
        public void StartChat()
        {
            GetUserName();
            GreetUser();
            ChatLoop();
        }

        // STEP 1: Get user's name with validation
        private void GetUserName()
        {
            while (string.IsNullOrWhiteSpace(userName))
            {
                Console.Write("\nPlease enter your name: ");
                userName = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(userName))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Name cannot be empty.");
                    Console.ResetColor();
                }
            }
        }

        // STEP 2: Greet the user
        private void GreetUser()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\nNice to meet you, {userName}!");
            Console.ResetColor();

            Console.WriteLine("You can ask me about passwords, phishing, or online safety.");
            Console.WriteLine("Type 'exit' to quit.\n");
        }

        // STEP 3: Chat loop
        private void ChatLoop()
        {
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("You: ");
                Console.ResetColor();

                string input = Console.ReadLine() ?? "";

                // Input validation
                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Please enter something.");
                    continue;
                }

                input = input.ToLower();

                // Exit condition
                if (input.Contains("exit"))
                {
                    Console.WriteLine("CyberBot: Goodbye! Stay safe online 👋");
                    break;
                }

                Respond(input);
            }
        }

        // STEP 4: Responses
        private void Respond(string input)
        {
            if (input.Contains("how are you"))
            {
                Console.WriteLine("CyberBot: I'm running perfectly! 😄");
            }
            else if (input.Contains("purpose"))
            {
                Console.WriteLine("CyberBot: My purpose is to help you stay safe online.");
            }
            else if (input.Contains("what can i ask"))
            {
                Console.WriteLine("CyberBot: You can ask me about passwords, phishing, and safe browsing.");
            }
            else if (input.Contains("password"))
            {
                Console.WriteLine("CyberBot: Use strong passwords with uppercase, lowercase, numbers, and symbols.");
            }
            else if (input.Contains("phishing"))
            {
                Console.WriteLine("CyberBot: Be careful of suspicious emails asking for personal information.");
            }
            else if (input.Contains("browsing"))
            {
                Console.WriteLine("CyberBot: Always use secure websites (https) and avoid unsafe links.");
            }
            else
            {
                Console.WriteLine("CyberBot: I didn’t quite understand that. Could you rephrase?");
            }
        }
    }
}