using static System.Console;

namespace DecimalToBinary
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create an instance of DecimalToBinary
            DecimalToBinary converter = new DecimalToBinary();

            // declare variable to hold user input
            int decimalNumber;

            // Loop until valid input is received
            while (true)
            {
                // Clear the console for better readability
                Clear();
                Write("Enter a decimal (base-10) number: ");
                string userInput = ReadLine();

                // Try to parse the user input
                if (int.TryParse(userInput, out decimalNumber))
                {
                    break;
                }
                WriteLine("Invalid input. Please enter a valid integer.");
                
                // Pause before retrying
                WriteLine("Press any key to try again...");
                ReadKey(true);
            }

            // Perform the conversion
            converter.ConvertDecimalToBinary(decimalNumber);
        }
    }
}