using System;
using System.Collections.Generic;
using System.Text;

namespace CSharpAssignment
{
    public class PhonePad
    {

        // for debugging flag to print logs
        private static bool debug = false; 

        // keys mapping
        static readonly Dictionary<char, string> keypad = new Dictionary<char, string>
        {
            { '1', "&'C" },
            { '2', "ABC" },
            { '3', "DEF" },
            { '4', "GHI" },
            { '5', "JKL" },
            { '6', "MNO" },
            { '7', "PQRS" },
            { '8', "TUV" },
            { '9', "WXYZ" },
            { '0', " " },
            { '*', "" }
        };

        // a process to get key and press count

        private static char getTypedKey(char key, int typeCount){
            if (!keypad.ContainsKey(key))
                return '?'; // unknown key, return placeholder

            string letters = keypad[key];

            if (string.IsNullOrEmpty(letters))
                return '?';

  
            int index = (typeCount - 1) % letters.Length;

            return letters[index];
        }
         

        public static string process(string inputMessage)
        {
            // immediate return as invalid input if the input has zero or less characters (or) does not end with #
            if((inputMessage.Length <= 0) || inputMessage[inputMessage.Length-1] != '#')
            {
                return "Invalid input";
            }

            int currentIndex = 1;
            int pressCount = 1;
            char prevChar = inputMessage[0];
            string result = "";

            
            while(currentIndex < inputMessage.Length)
            {
                
                char currentChar = inputMessage[currentIndex];

                // reset if asterik * is found
                if(currentChar == '*')
                {
                    prevChar = ' ';
                    pressCount = 0;
                    currentIndex += 1;
                    continue;
                }

                if(((currentChar == '#') || (currentChar == ' ')) && (prevChar != '*'))
                {
                    pressCount = Math.Max(0, pressCount);
                    if(pressCount > 0){
                        if(debug){
                            Console.WriteLine($"{prevChar} is pressed {pressCount} times");
                            Console.WriteLine($"Key :: {getTypedKey(prevChar, pressCount)}");
                        }
                        result += getTypedKey(prevChar, pressCount).ToString();
                    }
                    
                    prevChar = currentChar;
                    pressCount = 0;
                }
                else{
                    
                    if(prevChar != currentChar)
                    {
                        if((prevChar != ' ') && (prevChar != '*'))
                        {
                            pressCount = Math.Max(0, pressCount);
                            if(pressCount > 0){
                                if(debug){
                                    Console.WriteLine($"{prevChar} is pressed {pressCount} times");
                                    Console.WriteLine($"Key :: {getTypedKey(prevChar, pressCount)}");
                                }

                                result += getTypedKey(prevChar, pressCount).ToString();
                            }

                        }
                        
                        prevChar = currentChar;
                        pressCount = 1;
                    }
                    else{
                        pressCount += 1;
                    }
                }

                // increment the counter
                currentIndex += 1;
            }

            return result;
        }
    }
}
