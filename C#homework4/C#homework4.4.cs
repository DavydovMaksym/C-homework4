using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_homework4
{
    internal class C_homework4
    {
        static void Main()
        {
            try
            {
                Console.Write("Enter a logical expression (for example: 3>2 or 7<=3): ");
                string input = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(input))
                    throw new Exception("The string cannot be empty.!");

                string[] operators = { "<=", ">=", "==", "!=", "<", ">" };
                string foundOperator = null;

                foreach (string op in operators)
                {
                    if (input.Contains(op))
                    {
                        foundOperator = op;
                        break;
                    }
                }

                if (foundOperator == null)
                {
                    throw new Exception("Unknown operator!");
                }

                string[] parts = input.Split(new string[] { foundOperator }, StringSplitOptions.None);

                if (parts.Length != 2)
                {
                    throw new Exception("Invalid expression format!");
                }

                int left = int.Parse(parts[0].Trim());
                int right = int.Parse(parts[1].Trim());

                bool result = false;

                switch (foundOperator)
                {
                    case "<": result = left < right; break;
                    case ">": result = left > right; break;
                    case "<=": result = left <= right; break;
                    case ">=": result = left >= right; break;
                    case "==": result = left == right; break;
                    case "!=": result = left != right; break;
                }

                Console.WriteLine($"Result: {result}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: not a number entered!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}
