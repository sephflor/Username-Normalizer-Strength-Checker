using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

public class Account
{
    public string Username { get; set; }
    public string Password { get; set; }

    public Account(string desiredUsername, string password, List<string> existingUsernames)
    {
        Username = NormalizeUsername(desiredUsername);

        // Check for duplicates and suggest alternatives
        if (existingUsernames.Contains(Username))
        {
            int suffix = 1;
            string alternativeUsername;
            do
            {
                alternativeUsername = $"{Username}{suffix}";
                suffix++;
            } while (existingUsernames.Contains(alternativeUsername));
            Username = alternativeUsername;
        }

        Password = password;
    }

    private string NormalizeUsername(string username)
    {
        // Lowercase, hyphenate spaces, trim
        return Regex.Replace(username.ToLower().Trim(), @"\s+", "-");
    }

    public bool IsStrongPassword(List<string> commonWords)
    {
        return Password.Length >= 8 &&
               Regex.IsMatch(Password, "[a-z]") &&
               Regex.IsMatch(Password, "[A-Z]") &&
               Regex.IsMatch(Password, "[0-9]") &&
               Regex.IsMatch(Password, @"[!@#$%^&*()]") &&
               !commonWords.Any(word => Password.ToLower().Contains(word.ToLower()));
    }
}

public class AccountManager
{
    public static void Main(string[] args)
    {
        List<string> existingUsernames = new List<string>();
        List<string> commonWords = new List<string> { "password", "123456", "qwerty" }; // Example list

        while (true)
        {
            Console.Write("Enter desired username (or 'done'): ");
            string desiredUsername = Console.ReadLine();

            if (desiredUsername.ToLower() == "done")
                break;

            Console.Write("Enter password: ");
            string password = Console.ReadLine();

            Account account = new Account(desiredUsername, password, existingUsernames);
            existingUsernames.Add(account.Username);

            Console.WriteLine($"\nUsername: {account.Username}");

            if (account.IsStrongPassword(commonWords))
            {
                Console.WriteLine("Password is strong.");
            }
            else
            {
                Console.WriteLine("Password is weak. Please use a stronger password.");
            }
            Console.WriteLine("--------------------");
        }
    }
}
