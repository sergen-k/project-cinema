public static class AdminInspectUser
{
    private static List<OptionBase> _options = new();
    private static UserLogic _userLogic = new();
    private static UserModel _inspectingUser = new();
    public static void Start(UserModel user)
    {
        _inspectingUser = user;
        while (true)
        {
            ConsoleMenu menu = new();
            _options.Clear();
            _options.Add(new InfoOption("=== Inspecting User ==="));
            if (user.Id == UserLogic.CurrentAccount.Id)
            {
                _options.Add(new InfoOption("  WARNING: You are inspecting your own account."));
                _options.Add(new InfoOption("  Be careful of the data that you change."));
            }
            _options.Add(new InfoOption(""));
            _options.Add(new InfoOption($"  User ID = {user.Id}"));
            _options.Add(new InfoOption($"  Role = {user.Role}"));
            _options.Add(new InfoOption($"  Full Name = {user.FirstName} {user.LastName}"));
            _options.Add(new InfoOption($"  Email = {user.Email}"));
            _options.Add(new InfoOption($"  Phone Number = {user.PhoneNumber}"));
            _options.Add(new InfoOption($"  Date of Birth = {user.HumanReadableDateOfBirth:dd-MM-yyyy}"));
            _options.Add(new InfoOption($"  Age = {_userLogic.UserAge(user)}"));
            _options.Add(new InfoOption(""));
            _options.Add(new SelectOption($"Change Account Role"));
            _options.Add(new SelectOption($"Change Account Details"));
            _options.Add(new SelectOption("View Reservations"));
            _options.Add(new SelectOption($"Delete Account"));
            menu.SetOptions(_options);
            int option = menu.SelectOption();
            if (option == -1) {return;}
            switch (_options[option].Label)
            {
                case "Change Account Role": // Change Account Role
                    ChangeRole();
                    break;
                case "Change Account Details": // Change Account Details
                    ChangeAccountDetails();
                    break;
                case "Delete Account": // Delete Account
                    bool accountDeleted = DeleteAccount();
                    if (accountDeleted)
                    {
                        _userLogic.DeleteAccount(_inspectingUser);
                        Console.ReadKey();
                        return;
                    }
                    break;
                case "View Reservations":
                    ViewReservation viewReservation = new();
                    viewReservation.StartForAdmin(_inspectingUser);
                    continue;
            }
            _userLogic.UpdateUser(_inspectingUser);
            if (user.Id == UserLogic.CurrentAccount.Id)
            {
                _userLogic.UpdateUser(_inspectingUser);
            }
        }
    }

    private static void ChangeRole()
    {
        ConsoleMenu menu = new();
        _options.Clear();
        List<Roles> roleList = Enum.GetValues(typeof(Roles))
            .Cast<Roles>()
            .ToList();
        foreach (var role in roleList)
        {
            _options.Add(new SelectOption(role.ToString()));
        }
        menu.SetOptions(_options);
        int option = menu.SelectOption();
        if (option == -1) { return; }
        Roles selectedRole = roleList[option];
        _inspectingUser.Role = selectedRole.ToString();
        _userLogic.UpdateUser(_inspectingUser);
    }

    private static void ChangeAccountDetails()
    {
        ConsoleMenu menu = new();
        _options.Clear();
        _options.Add(new SelectOption("Change First Name"));
        _options.Add(new SelectOption("Change Last Name"));
        _options.Add(new SelectOption("Change Email"));
        _options.Add(new SelectOption("Change Phone Number"));
        _options.Add(new SelectOption("Change Date of Birth"));
        menu.SetOptions(_options);
        int option = menu.SelectOption();
        if (option == -1) {return;}
        while (true)
        {
            Console.Clear();
            Console.WriteLine(_userLogic.AccountCriteria[_options[option].Label[7..]]);
            string? input = Console.ReadLine();
            if (input.ToLower() == "q") {return;}
            switch (option)
            {
                case 0:
                    if (_userLogic.IsValidFirstName(input))
                    {
                        _inspectingUser.FirstName = input;
                        _userLogic.UpdateUser(_inspectingUser);
                        return;
                    }
                    break;
                case 1:
                    if (_userLogic.IsValidLastName(input))
                    {
                        _inspectingUser.LastName = input; //Update Last Name
                        return;
                    }
                    break;
                case 2:
                    if (_userLogic.IsValidEmail(input) && !_userLogic.EmailAlreadyExists(input))
                    {
                        _inspectingUser.Email = input; //Update Email
                        return;
                    }
                    break;
                case 3:
                    if (_userLogic.IsValidPhoneNumber(input))
                    {
                        _inspectingUser.PhoneNumber = input; //Update Phone Number
                        return;
                    }
                    break;
                case 4:
                    if (_userLogic.IsValidDateOfBirth(input))
                    {
                        _inspectingUser.HumanReadableDateOfBirth = _userLogic.ParseDateOfBirth(input); //Update Date of Birth
                        return;
                    }
                    break;
            }
        }
    }

    private static bool DeleteAccount()
    {
        ConsoleMenu menu = new();
        _options.Clear();
        _options.Add(new InfoOption("Are you sure you want to delete this account? It cannot be restored."));
        _options.Add(new SelectOption("Confirm"));
        menu.SetOptions(_options);
        int option = menu.SelectOption();
        if (option == -1) {return false;}
        Console.Clear();
        string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*()";
        string randomString = new string(Random.Shared.GetItems(chars.AsSpan(), 6));
        Console.WriteLine("Fill in 'Q' to return.");
        Console.WriteLine("To confirm the deletion of this account, enter the following string:");
        Console.WriteLine();
        Console.WriteLine(randomString);
        Console.Write("> ");
        string input = Console.ReadLine();
        if (input.ToLower() == "q")
        {
            return false;
        }
        else if (input != randomString)
        {
            Console.Clear();
            Console.WriteLine("That was incorrect!");
            Console.WriteLine("Press any key to return");
            Console.ReadKey();
            return false;
        }
        else
        {
            Console.Clear();
            Console.WriteLine("Deletion confirmed!");
            Console.WriteLine("Account has been deleted!");
            Console.WriteLine("Press any key to return");
            return true;
        }
    }
}