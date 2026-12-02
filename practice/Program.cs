using System;
namespace practice
{
    class Program
    {
        static void Main(String[] args)
        {
            double num1 = 0;
            double num2 = 0;
            double result = 0;

            Console.WriteLine("------------");
            Console.WriteLine("Calculator Program");
            Console.WriteLine("------------");

            Console.WriteLine("enter number 1: ");
            num1 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("enter number 2: ");
            num1 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Enter an option: ");
            Console.WriteLine("\t+ : Add");
            Console.WriteLine("\t- : Sub");
            Console.WriteLine("\t* : Multiply");
            Console.WriteLine("\t/ : Divide");

            switch (Console.ReadLine())
            {
                case "+":
                    result = num1 + num2;
                    Console.WriteLine($"Your result is : {num1} + {num2} =" + result);
                    break;
                case "-":
                    result = num1 - num2;
                    Console.WriteLine($"Your result is : {num1} - {num2} =" + result);
                    break;

                case "*":
                    result = num1 * num2;
                    Console.WriteLine($"Your result is : {num1} * {num2} =" + result);
                    break;

                case "/":
                    result = num1 / num2;
                    Console.WriteLine($"Your result is : {num1} / {num2} =" + result);
                    break;
                default:
                    Console.WriteLine("That was an invalid option");
                    break;

            }

        }
    }
}

                