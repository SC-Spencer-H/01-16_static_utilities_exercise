
using App.Utilities;

namespace App
{
    public class Program
    {
        static void Main()
        {
            string input = Text.PromptAndReadInput("Enter text: ");

            Console.WriteLine();
            Console.WriteLine("Uppercase: " + Text.ToUpper(input));
            Console.WriteLine("Character count: " + Text.CharacterCount(input));
        }
    }
}