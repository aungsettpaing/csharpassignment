using System;

namespace CSharpAssignment
{
    class Program
    {
        // a boolean flag to test or run the program
        private static bool test = false;


        // an entry point
        static void Main(string[] args)
        {
            if(test)
            {
                // test the program here
                Console.WriteLine("Running PhonePad Tests...\n");
                TestPhonePad.RunAll();
            }
            else
            {
                // enter the input 
                string inputMessage = "8 88777444666*664#";

                // process the message
                string result = PhonePad.process(inputMessage);

                // show the result
                Console.WriteLine($"Output: {result}");
            }
        }
    }
}
