namespace Oefening_condities_en_iteraties
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string reversedText = "";
            string text = "";
            char option;

            do
            {
                Console.Write("Why, hello there!\nWhich text would you like to have a reversed form of?\n");
                text = Console.ReadLine() ?? "";
            }
            while (string.IsNullOrEmpty(text));

            Console.Write("Which method would you like to use to reverse your text?\n" +
            "  1. a for-loop\n" +
            "  2. a while-loop\n" +
            "  3. a do-while-loop\n" +
            "  4. a recursion\n");
            option = Console.ReadLine().First();

            Console.WriteLine("Reversed text:\n");
            switch (option)
            {
                case '1':
                    // reversed text with for-loop
                    for (int i = text.Length - 1; i >= 0; i--)
                    {
                        reversedText += text[i];
                    }
                    Console.WriteLine(reversedText);
                    break;
                case '2':
                    // reversed text with while-loop
                    while (text.Length > 0)
                    {
                        reversedText += text[text.Length - 1];
                        text = text.Remove(text.Length - 1);
                    }
                    Console.WriteLine(reversedText);
                    break;
                case '3':
                    // reversed text with do-while-loop
                    do
                    {
                        reversedText += text[text.Length - 1];
                        text = text.Remove(text.Length - 1);
                    } while (text.Length > 0);
                    Console.WriteLine(reversedText);
                    break;
                case '4':
                    // reversed text with recursion
                    string ReverseRecursively(string t)
                    {
                        if (t.Length == 1)
                            return t;
                        return ReverseRecursively(t.Remove(0, 1)) + t[0];
                    }
                    reversedText = ReverseRecursively(text);
                    Console.WriteLine(reversedText);
                    break;
                default:
                    // default for if no valid option is selected
                    Console.WriteLine("Invalid option selected.");
                    break;
            }
        }
    }
}
