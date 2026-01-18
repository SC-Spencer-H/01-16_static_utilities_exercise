using System;
using System.Collections.Generic;
using System.Text;

namespace App.Utilities
{
    static public class Text
    {
        static public string PromptAndReadInput(string prompt)
        {
            Console.WriteLine(prompt);
            return Console.ReadLine();
        }

        static public string ToUpper(string givenString)
        {
            string result = "";

            for (int i = 0; i < givenString.Length; i++)
            {
                if ((int)givenString[i] > 96 && (int)givenString[i] < 123)
                {
                    result += (char)((int)givenString[i] - 32);
                }
                else result += givenString[i];
            }

            return result;
        }

        static public int CharacterCount(string givenString)
        {
            return givenString.Length;
        }
    }
}
