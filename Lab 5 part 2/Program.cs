using System;

namespace lab5_part2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Password Complexity Checker");
            Console.WriteLine();

            try
            {
                Console.Write("Enter your password: ");
                string password = Console.ReadLine();

                CheckPasswordLength(password);
                Console.WriteLine("Password meets length requirements!");
            }
            catch (PasswordComplexityException ex)
            {
                Console.WriteLine($"Password Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        static void CheckPasswordLength(string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                throw new PasswordComplexityException("Password cannot be empty.");
            }

            if (password.Length < 8)
            {
                throw new PasswordComplexityException(
                    $"Password must be at least 8 characters long. Current length: {password.Length}");
            }
        }
    }

    public class PasswordComplexityException : Exception
    {
        public PasswordComplexityException() : base() { }

        public PasswordComplexityException(string message) : base(message) { }

        public PasswordComplexityException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}