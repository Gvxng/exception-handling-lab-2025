


            using System;
            using System.Diagnostics;
namespace Lab_5_part_1
{

    class Program
        {
            static void Main(string[] args)
            {
                Console.WriteLine("Division Calculator");
                Console.WriteLine("===================");

                try
                {
                    // Get first number
                    Console.Write("Enter the first number: ");
                    string input1 = Console.ReadLine();
                    double num1 = double.Parse(input1);

                    // Get second number
                    Console.Write("Enter the second number: ");
                    string input2 = Console.ReadLine();
                    double num2 = double.Parse(input2);

                    // Perform division
                    double result = DivideNumbers(num1, num2);
                    Console.WriteLine($"Result: {num1} / {num2} = {result}");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Error: Please enter valid numeric values.");
                    LogToEventViewer("FormatException: Invalid numeric input provided.");
                }
                catch (DivideByZeroException)
                {
                    Console.WriteLine("Error: Cannot divide by zero.");
                    LogToEventViewer("DivideByZeroException: Attempted to divide by zero.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Error: The number is too large or too small.");
                    LogToEventViewer("OverflowException: Number exceeded the valid range.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"An unexpected error occurred: {ex.Message}");
                    LogToEventViewer($"General Exception: {ex.Message}");
                }
                finally
                {
                    Console.WriteLine("\nOperation completed. Thank you for using the calculator!");
                }

                Console.WriteLine("Press any key to exit...");
                Console.ReadKey();
            }

            static double DivideNumbers(double numerator, double denominator)
            {
                if (denominator == 0)
                {
                    throw new DivideByZeroException();
                }
                return numerator / denominator;
            }

            static void LogToEventViewer(string message)
            {
                try
                {
                    using (EventLog eventLog = new EventLog("Application"))
                    {
                        eventLog.Source = "Application";
                        eventLog.WriteEntry($"Division Calculator Error: {message}",
                                          EventLogEntryType.Error, 101, 1);
                    }
                    Console.WriteLine("Error has been logged to Event Viewer.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to write to Event Viewer: {ex.Message}");
                }
            }
        }
    }
