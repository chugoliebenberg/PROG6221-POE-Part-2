//ST10443431    Carl Hugo Liebenberg
using System;

namespace CyberSense
{
    internal class AsciiArt
    //Class to display the ASCII art logo of the chatbot
    {
        public static void DisplayLogo()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine
            (@"
                  _____       _               _____                     
                 / ____|     | |             / ____|                    
                | |     _   _| |__   ___ _ _| (___   ___ _ __  ___ ___ 
                | |    | | | | '_ \ / _ \ '__\___ \ / _ \ '_ \/ __/ _ \
                | |____| |_| | |_) |  __/ |  ____) |  __/ | | \__ \  __/
                 \_____|\__, |_.__/ \___|_| |_____/ \___|_| |_|___/\___|
                         __/ |                                        
                        |___/                                         
            ");
            Console.WriteLine("=========================================");
            Console.ResetColor();
        }
    }
}