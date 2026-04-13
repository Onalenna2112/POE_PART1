using System;
using System.Threading;

namespace POE_PART1
{
    class Program
    {
        static void Main(string[] args)
        {
            // STEP 1: Play voice greeting
            AudioPlayer.PlayGreeting();

            // Small delay for smooth transition
            Thread.Sleep(500);

            // STEP 2: Display UI (ASCII header)
            UIHelper.DisplayHeader();

            // Optional divider
            UIHelper.Divider();

            // STEP 3: Start chatbot
            Chatbot bot = new Chatbot();
            bot.StartChat();

            // Keeps console open after exit
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}