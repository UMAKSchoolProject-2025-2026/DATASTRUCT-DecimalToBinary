using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static System.Console;

namespace DecimalToBinary
{
    class DecimalToBinary
    {
        // Stack to hold the remainders   
        Stack<int> stack = new Stack<int>();

        public void ConvertDecimalToBinary(int decimalNumber)
        {
            // Clear the stack for fresh conversion
            stack.Clear();
            
            WriteLine($"Decimal {decimalNumber}");

            // Filter for 0 input
            if (decimalNumber == 0)
            {
                // If the input number is 0, push 0 onto the stack to represent binary 0
                stack.Push(0);
            }

            // Continue dividing until the decimal number is 0
            while (decimalNumber > 0)
            {
                // Get the remainder when divided by 2
                int remainder = decimalNumber % 2;

                // Division for display purpose
                WriteLine($"{decimalNumber} / 2 = {decimalNumber / 2} remainder {remainder}");

                // Push the remainder onto the stack
                stack.Push(remainder);

                // Update the decimal number by dividing it by 2
                decimalNumber /= 2;
            }

            // Print the binary number directly
            Write("Binary: ");
            while (stack.Count > 0)
            {
                // Pop and print each remainder from the stack
                Write(stack.Pop());
            }
            //Space for better readability
            WriteLine();
        }

        public string ConvertDecimalToBinaryAsString(int decimalNumber)
        {
            // Clear the stack for fresh conversion
            stack.Clear();
            // Filter for 0 input
            if (decimalNumber == 0)
            {
                stack.Push(0);
            }
            // Continue dividing until the decimal number is 0
            while (decimalNumber > 0)
            {
                int remainder = decimalNumber % 2;
                stack.Push(remainder);
                decimalNumber /= 2;
            }
            // Build the binary string
            string binaryString = string.Empty;
            // Pop each reminder until the stack is empty
            while (stack.Count > 0)
            {
                // store each popped value to the binary string
                binaryString += stack.Pop().ToString();
            }
            // return the binary string
            return binaryString;
        }
    }
}
