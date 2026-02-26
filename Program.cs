namespace Strings_Voirin_Eric
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Prompt the user to input a character
            Console.WriteLine("Please input a character!");
            // Read the character from the console
            char myChar = Console.ReadKey().KeyChar;
            // Check if the character is a letter
            bool isLetter = Char.IsLetter(myChar);
            // Display the result
            Console.WriteLine($"\n {myChar} is a letter: {isLetter}");
            // Prompt the user to input a sentence
            Console.WriteLine("Why do you like ice cream?");
            string sentence = Console.ReadLine();
            // Prompt the user to input a word
            Console.WriteLine("Enter a word");
            // Read the word from the console
            string word = Console.ReadLine();
            // Check if the word is in the sentence
            bool isIn = sentence.Contains(word);
            // Display the result
            Console.WriteLine($"{word} is in the sentence: {isIn}");
        }
    }
}
