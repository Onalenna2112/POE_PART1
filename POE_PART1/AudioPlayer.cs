using System;
using System.Media;
using System.Runtime.InteropServices;

namespace POE_PART1
{ }
    internal class AudioPlayer
    {
        public static void PlayGreeting()
        {
            try
            {
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    SoundPlayer player = new SoundPlayer("Assets/greeting.wav");
                    player.Load();
                    player.PlaySync();
                }
                else
                {
                    Console.WriteLine("Audio not supported on this platform.");
                }
            }
            catch (Exception)
            {
                Console.WriteLine("⚠️ Audio could not be played.");
            }
        }
    }
