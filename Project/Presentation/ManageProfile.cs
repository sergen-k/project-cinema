using System;

public static class ManageProfile
{
    private static UserLogic _userLogic = new();
    private static List<OptionBase> _options = new();

    public static void Start()
    {
        UserModel currentUser = UserLogic.CurrentAccount;

        while (true)
        {
            ConsoleMenu menu = new();
            _options.Clear();
            _options.Add(new InfoOption("Select to change your profile information!"));
            _options.Add(new SelectOption($"First Name: {currentUser.FirstName}"));
            _options.Add(new SelectOption($"Last Name: {currentUser.LastName}"));
            _options.Add(new SelectOption($"Email: {currentUser.Email}"));
            _options.Add(new SelectOption($"Phone Number: {currentUser.PhoneNumber}"));
            _options.Add(new SelectOption($"Change Password"));
            _options.Add(new SelectOption($"Delete Account"));
            menu.SetOptions(_options);
            int choice = menu.SelectOption();

            if (choice == -1)
            {
                break;
            }
            switch (choice)
            {
                case 1:
                    string newFirstName = AskFirstName();
                    if (newFirstName != null)
                        currentUser.FirstName = newFirstName;
                    break;
                case 2:
                    string newLastName = AskLastName();
                    if (newLastName != null)
                        currentUser.LastName = newLastName;
                    break;
                case 3:
                    string newEmail = AskEmail(currentUser.Id);
                    if (newEmail != null)
                        currentUser.Email = newEmail;
                    break;
                case 4:
                    string newPhoneNumber = AskPhoneNumber();
                    if (newPhoneNumber != null)
                        currentUser.PhoneNumber = newPhoneNumber;
                    break;
                case 5:
                    string newPassword = AskPassword();
                    if (newPassword != null)
                        currentUser.Password = UserLogic.sha256_hash(newPassword);
                    break;
                case 6:
                    bool deletingAccount = DeleteAccount();
                    if (deletingAccount)
                    {
                        _userLogic.DeleteAccount(UserLogic.CurrentAccount);
                        UserLogic.LogOut();
                        Console.Clear();
                        Console.WriteLine("Your account has successfully been deleted!");
                        Console.WriteLine("Press any key to return to the main menu.");
                        Console.ReadKey();
                        return;
                    }
                    break;
            }
            _userLogic.UpdateUser(currentUser);
        }
        Console.WriteLine("Profile updated successfully!");
    }

    private static string AskFirstName()
    {
        string errorMessage = "";
        string input;
        while (true)
        {
            Console.Clear();
            Console.WriteLine(_userLogic.AccountCriteria["First Name"]);
            Console.Write(errorMessage);
            input = Console.ReadLine();
            if (_userLogic.IsValidFirstName(input))
            {
                return input;
            }
            else if (input.ToLower() == "q")
            {
                return null;
            }
            else
            {
                errorMessage = "ERROR: Input was invalid!\n";
            }
        }
    }

    private static string AskLastName()
    {
        string errorMessage = "";
        string input;
        while (true)
        {
            Console.Clear();
            Console.WriteLine(_userLogic.AccountCriteria["Last Name"]);
            Console.Write(errorMessage);
            input = Console.ReadLine();
            if (_userLogic.IsValidLastName(input))
            {
                return input;
            }
            else if (input.ToLower() == "q")
            {
                return null;
            }
            else
            {
                errorMessage = "ERROR: Input was invalid!\n";
            }
        }
    }

    private static string AskEmail(long currentUserId)
    {
        string errorMessage = "";
        string input;
        while (true)
        {
            Console.Clear();
            Console.WriteLine(_userLogic.AccountCriteria["Email"]);
            Console.Write(errorMessage);
            input = Console.ReadLine().ToLower();
            if (!string.IsNullOrWhiteSpace(input)
               && _userLogic.IsValidEmail(input)
               && !_userLogic.EmailAlreadyExistsForDifferentUser(input, currentUserId))
            {
                return input;
            }
            else if (input.ToLower() == "q")
            {
                return null;
            }
            else
            {
                errorMessage = "ERROR: Input was invalid!\n";
            }
        }
    }

    private static string AskPhoneNumber()
    {
        string errorMessage = "";
        string input;
        while (true)
        {
            Console.Clear();
            Console.WriteLine(_userLogic.AccountCriteria["Phone Number"]);
            Console.Write(errorMessage);
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input) && _userLogic.IsValidPhoneNumber(input))
            {
                return input;
            }
            else if (input.ToLower() == "q")
            {
                return null;
            }
            else
            {
                errorMessage = "ERROR: Input was invalid!\n";
            }
        }
    }

    private static string AskPassword()
    {
        string password;
        password = EnterPass("Please enter your current password first, press Escape to return to menu:");
        while (true)
        {
            if (password == null)
            {
                return null;
            }
            else if (_userLogic.CheckLogin(UserLogic.CurrentAccount.Email, password) != null)
            {
                break;
            }
            else
            {
                password = EnterPass("That password is incorrect, please try again. Press Escape to return to menu:");
            }
        }
        password = EnterPass(_userLogic.AccountCriteria["Password"]);
        while (true)
        {
            if (password == null)
            {
                return null;
            }
            else if (_userLogic.IsValidPassword(password))
            {
                break;
            }
            else
            {
                password = EnterPass($"That password is invalid!\n{_userLogic.AccountCriteria["Password"]}");
            }

        }
        string passwordConfirm = EnterPass("Enter your password again to confirm it. Press Escape to return to menu:");
        while (true)
        {

            if (passwordConfirm == null)
            {
                return null;
            }
            else if (passwordConfirm == password)
            {
                return password;
            }
            else
            {
                passwordConfirm = EnterPass($"Your two passwords don't match. Please try again. Press Escape to return to menu:");
            }
        }
    }
    private static string EnterPass(string criteria)
    {
        Console.Clear();
        Console.WriteLine(criteria);
        string password = "";
        while (true)
        {
            ConsoleKeyInfo key = Console.ReadKey(true);

            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();

                if (string.IsNullOrEmpty(password))
                {
                    Console.Clear();
                    Console.WriteLine("Password cannot be empty. Please try again:");
                    Console.WriteLine(criteria);
                }
                else
                {
                    return password;
                }
            }
            else if (key.Key == ConsoleKey.Backspace)
            {
                if (password.Length > 0)
                {
                    password = password.Substring(0, password.Length - 1);
                    Console.Write("\b \b");
                }
            }
            else if (key.Key == ConsoleKey.Escape)
            {
                return null;
            }
            else if (!char.IsControl(key.KeyChar))
            {
                password += key.KeyChar;
                Console.Write("*");
            }
        }
    }

    private static bool DeleteAccount()
    {
        string password;
        password = EnterPass("Deleting your account will remove all your information. Enter your password to confirm to really DELETE your account!\n Press Escape to return to menu:");
        while (true)
        {
            if (password == null)
            {
                return false;
            }
            else if (_userLogic.CheckLogin(UserLogic.CurrentAccount.Email, password) != null)
            {
                break;
            }
            else
            {
                password = EnterPass("That password is incorrect, please try again. Press Escape to return to menu:");
            }
        }
        password = EnterPass("To confirm account deletion, enter your password once more.\n Press Escape to return to menu:");
        while (true)
        {
            if (password == null)
            {
                return false;
            }
            else if (_userLogic.CheckLogin(UserLogic.CurrentAccount.Email, password) != null)
            {
                break;
            }
            else
            {
                password = EnterPass("That password is incorrect, please try again. Press Escape to return to menu:");
            }
        }
        return true;
    }
}