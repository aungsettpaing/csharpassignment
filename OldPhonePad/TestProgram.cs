using System;

namespace CSharpAssignment
{
    public static class TestPhonePad
    {
        public static void RunAll()
        {
            Test("8 88777444666*664#", "TURING");
            Test("2 22 222#", "ABC");
            Test("44*444#", "I");
            Test("999#666#", "YO");
            Test("44 666902 77733 0 88* 999666 88#", "HOW ARE YOU");
            Test("8666 601 0 533777 777999*999#", "TOM & JERRY");
            Test("0 0#", "  "); // two spaces
            Test("", "Invalid input"); // empty input
            Test("*#", ""); // only backspace
            Test("***442888330204777 3328 0 32999#", "HAVE A GREAT DAY");
        }

        private static void Test(string input, string expected)
        {
            string output = PhonePad.process(input);
            bool pass = output == expected;
            Console.WriteLine($"Input: {input}");
            Console.WriteLine($"Expected: {expected}");
            Console.WriteLine($"Output: {output}");
            Console.WriteLine(pass ? "✅ PASS\n" : "❌ FAIL\n");
        }
    }
}
