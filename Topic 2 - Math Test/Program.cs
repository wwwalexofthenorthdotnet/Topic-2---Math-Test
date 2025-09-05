namespace Topic_2___Math_Test
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("I will now count my chickens:");
            Console.WriteLine("Hens " + (10 + 5 * 2));
            Console.WriteLine("Roosters " + (25 + 30 / 6));

            Console.WriteLine("Six" + 6);
            Console.WriteLine("6 + 6");
            Console.WriteLine("6" + 6);
            Console.WriteLine("6.0 + 6.0");

            Console.WriteLine("Now I will count the eggs:");
            Console.WriteLine(11.0 / 2);

            Console.WriteLine("Is it true that 3 + 2 < 5 - 7? ");
            Console.WriteLine(3 + 2 < 5 - 7);
            Console.WriteLine("What is 3 + 2? " + (3 + 2));
            Console.WriteLine("What is 5 - 7? " + (5 - 7));
            Console.WriteLine("Oh, that's why it's " + (3 + 2 < 5 - 7));

            Console.WriteLine("Your pay is: " + (8.0 * 21.0) .ToString("C"));
            Console.WriteLine("The Cost of an Egg is: " + (6.0 / 12.0) .ToString("C"));
            Console.WriteLine("The Price after tax is: " + (79.99 * 0.13 + 79.99) .ToString("C"));
            Console.WriteLine(("5' 6 contains ") + (((5 * 12 + 6) + (6)) * 2.54) + ("cm"));
        }
    }
}
