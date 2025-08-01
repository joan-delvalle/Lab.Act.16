using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Act._16
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the first number (float):");
            string input1 = Console.ReadLine();

            Console.WriteLine("Enter the second number (float):");
            string input2 = Console.ReadLine();

            Console.WriteLine("Enter an operator (+, -, *, /):");
            string op = Console.ReadLine();

            if (float.TryParse(input1, out float num1) && float.TryParse(input2, out float num2))
            {
                float result;
                bool validOperation = true;

                switch (op)
                {
                    case "+":
                        result = num1 + num2;
                        Console.WriteLine($"Result: {result}");
                        break;

                    case "-":
                        result = num1 - num2;
                        Console.WriteLine($"Result: {result}");
                        break;

                    case "*":
                        result = num1 * num2;
                        Console.WriteLine($"Result: {result}");
                        break;

                    case "/":
                        if (num2 == 0)
                        {
                            Console.WriteLine("Error: Division by zero is not allowed.");
                        }
                        else
                        {
                            result = num1 / num2;
                            Console.WriteLine($"Result: {result}");
                        }
                        break;

                    default:
                        Console.WriteLine("Invalid operator. Please enter +, -, *, or /.");
                        validOperation = false;
                        break;
                }
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter valid floating-point numbers.");
            }

        }
    }
}