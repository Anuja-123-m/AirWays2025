using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace FlyWithMe.Utility
{
    public class CustomValidation
    {
        #region 1. Validate Username
        //User name should not be empty
        //user name should contain only letters, numbers, underscore, and dot
        //user name should be between 3 to 10 characters
        public static bool IsValidUserName(string userName)
        {
            return !string.IsNullOrWhiteSpace(userName) && userName.Length <= 10 && Regex.IsMatch(userName, @"^[a-zA-Z0-9]+$");
        }
        #endregion
        #region 2. Validate Password
        //password should not be empty
        //including at least one uppercase letter, one lowercase letter, one digit, and one special character
        public static bool IsValidPassword(string password)
        {
            return !string.IsNullOrWhiteSpace(password) && Regex.IsMatch(password, @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$");
        }
        #endregion
        #region * Symbol For password

        public static string ReadPassword()
        {
            string password = "";
            ConsoleKeyInfo key;

            do
            {
                key = Console.ReadKey(true);
                // Each keystroke form the user, replaces with asterisk *
                // and add it to the password string
                // until the ser presses the enter key
                if (key.Key != ConsoleKey.Backspace && key.Key != ConsoleKey.Enter)
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
                else if (key.Key == ConsoleKey.Backspace && password.Length > 0)
                {
                    password = password[0..^1];
                    Console.Write("\b \b");
                }
            } while (key.Key != ConsoleKey.Enter);
            Console.WriteLine();
            return password;
        }
        #endregion
    }
}
