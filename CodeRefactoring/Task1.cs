using System;
using System.Reflection.Metadata;

namespace CodeRefactoring
{
    /// <summary>
    /// In this example, you have a simple login system that allows a maximum of three login attempts.
    /// If the user enters an incorrect password, they have two remaining attempts before the 
    /// account gets locked.
    /// This task covers:
    /// 1. Introduce Explaining Variable
    /// 2. Replace With Constant
    /// 3. Replace Conditional With Guard Clause
    /// </summary>
    public class Task1
    {
        private const int maxAttempts = 3;
        private const string correctPassword = "password123";
        public int CurrentAttempt { get; private set; } = 0;
        public bool IsLockedOut { get; private set; }

        public bool Login(string password)
        {
            

            if (IsLockedOut)
                return false;

            int remainingAttempts;
                if (password == correctPassword)
                {
                    Console.WriteLine("Login successful!");
                    return true;
                }

                    CurrentAttempt++;
                    remainingAttempts = maxAttempts - CurrentAttempt;

                    // check the remaining attempts
                    if (remainingAttempts > 0)
                    {
                        //print the remaining attempts
                        Console.WriteLine("Invalid password. Remaining attempts: " + (remainingAttempts));
                    }
                    else
                    {
                        IsLockedOut = true;
                        Console.WriteLine("Invalid password. Account locked.");
                    }
                    return false;
                }
        }
    }

