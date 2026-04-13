using System;
using System.Threading;

namespace POE_PART1
{
    class UIHelper
    {
        // Display header with ASCII art
        public static void DisplayHeader()
        {
            Console.ForegroundColor = ConsoleColor.Gray;

            Console.WriteLine("===============================================");
            Console.WriteLine("        WELCOME TO CYBERBOT");
            Console.WriteLine("  Your Cybersecurity Awareness Assistant");
            Console.WriteLine("===============================================");

            Console.ForegroundColor = ConsoleColor.White;

            Console.WriteLine(@"
                                                        
                                                        
  ,----..                  ,---,.     ,---,.,-.----.    
 /   /   \        ,---,  ,'  .'  \  ,'  .' |\    /  \   
|   :     :      /_ ./|,---.' .' |,---.'   |;   :    \  
.   |  ;. /,---, |  ' :|   |  |: ||   |   .'|   | .\ :  
.   ; /--`/___/ \.  : |:   :  :  /:   :  |-,.   : |: |  
;   | ;    .  \  \ ,' ':   |    ; :   |  ;/||   |  \ :  
|   : |     \  ;  `  ,'|   :     \|   :   .'|   : .  /  
.   | '___   \  \    ' |   |   . ||   |  |-,;   | |  \  
'   ; : .'|   '  \   | '   :  '; |'   :  ;/||   | ;\  \ 
'   | '/  :    \  ;  ; |   |  | ; |   |    \:   ' | \.' 
|   :    /      :  \  \|   :   /  |   :   .':   : :-'   
 \   \ .'        \  ' ;|   | ,'   |   | ,'  |   |.'     
  `---`           `--` `----'     `----'    `---'       
                                                        
            ");

            Console.ResetColor();
            Console.WriteLine(); // spacing
        }

        // Typing effect (for better UI)
        public static void TypeText(string text)
        {
            foreach (char c in text)
            {
                Console.Write(c);
                Thread.Sleep(20); // delay for typing effect
            }
            Console.WriteLine();
        }

        // Divider line
        public static void Divider()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("-----------------------------------------------");
            Console.ResetColor();
        }
    }
}
