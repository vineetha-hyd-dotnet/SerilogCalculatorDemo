using System;
using Serilog;

namespace SerilogCalculatorDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.Console()
                .WriteTo.File("logs/calculator.log", rollingInterval: RollingInterval.Day)
                .CreateLogger();

            Log.Information("Calculator application started.");

            bool running = true;

            while (running)
            {
                try
                {
                    Console.WriteLine("\n--- Simple Calculator ---");
                    Console.WriteLine("Enter 'exit' anytime to quit.\n");

                    Console.Write("Enter first number: ");
                    string input1 = Console.ReadLine()?.Trim();
                    if (input1?.ToLower() == "exit") break;

                    if (!double.TryParse(input1, out double num1))
                    {
                        Log.Error("Invalid first number input: {Input}", input1);
                        Console.WriteLine("Invalid input for first number!");
                        continue;
                    }

                    Console.Write("Enter second number: ");
                    string input2 = Console.ReadLine()?.Trim();
                    if (input2?.ToLower() == "exit") break;

                    if (!double.TryParse(input2, out double num2))
                    {
                        Log.Error("Invalid second number input: {Input}", input2);
                        Console.WriteLine("Invalid input for second number!");
                        continue;
                    }

                    Console.Write("Enter operator (+, -, *, /): ");
                    string op = Console.ReadLine()?.Trim();

                    if (op?.ToLower() == "exit") break;

                    double result;

                    switch (op)
                    {
                        case "+":
                            result = num1 + num2;
                            Log.Information("Performed addition: {A} + {B} = {Result}", num1, num2, result);
                            break;

                        case "-":
                            result = num1 - num2;
                            Log.Information("Performed subtraction: {A} - {B} = {Result}", num1, num2, result);
                            break;

                        case "*":
                            result = num1 * num2;
                            Log.Information("Performed multiplication: {A} * {B} = {Result}", num1, num2, result);
                            break;

                        case "/":
                            if (num2 == 0)
                            {
                                Log.Error("Attempted division by zero: {A} / {B}", num1, num2);
                                throw new DivideByZeroException("Cannot divide by zero!");
                            }
                            result = num1 / num2;
                            Log.Information("Performed division: {A} / {B} = {Result}", num1, num2, result);
                            break;

                        default:
                            Log.Warning("Invalid operator entered: {Operator}", op);
                            Console.WriteLine("Invalid operator! Use +, -, *, or /.");
                            continue;
                    }

                    Console.WriteLine($"Result: {result}");
                    Log.Information("Calculation completed successfully.");
                }
                catch (DivideByZeroException ex)
                {
                    Log.Error(ex, "Divide by zero exception occurred.");
                    Console.WriteLine($"{ex.Message}");
                }
                catch (Exception ex)
                {
                    Log.Fatal(ex, "Unexpected error occurred.");
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }

            Log.Information("Calculator session ended by user.");
            Log.CloseAndFlush();
        }
    }
}
