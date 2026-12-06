public static class AdminManageExtras
{
    private static List<OptionBase> _options = new();
    private static ConsumablesLogic _logic = new ConsumablesLogic();

    public static void Start()
    {
        while (true)
        {
            ConsoleMenu menu = new();

            _options.Clear();

            _options.Add(new InfoOption("=== Manage Extras ==="));
            _options.Add(new SelectOption("Add Extras"));
            _options.Add(new SelectOption("Edit Extras"));
            _options.Add(new SelectOption("Delete Extras"));

            menu.SetOptions(_options);

            int chosenOption = menu.SelectOption();

            if (chosenOption == -1)
            {
                return;
            }

            switch (_options[chosenOption].Label)
            {
                case "Add Extras":
                    AddExtras();
                    break;

                case "Edit Extras":
                    EditExtras();
                    break;

                case "Delete Extras":
                    DeleteExtras();
                    break;
            }
        }
    }


    private static void AddExtras()
    {
        Console.Clear();
        Console.WriteLine("=== Add Extras ===");
        Console.WriteLine();

        string name;
        string category;
        double price;

        // Enter product name
        while (true)
        {
            Console.Write("Enter product name (Q to return): ");
            string? input = Console.ReadLine();

            if (input == null || input.Trim().ToUpper() == "Q")
            {
                return;
            }

            if (_logic.IsValidName(input))
            {
                name = input;
                break;
            }

            Console.WriteLine("Product name cannot be empty.");
        }

        // Enter product category
        while (true)
        {
            Console.WriteLine("Available categories: Food, Drinks, Combos, Extras");
            Console.Write("Enter category (Q to return): ");

            string? input = Console.ReadLine();

            if (input == null || input.Trim().ToUpper() == "Q")
            {
                return;
            }

            string? validCategory = _logic.NormalizeCategory(input);

            if (validCategory != null)
            {
                category = validCategory;
                break;
            }

            Console.WriteLine("Invalid category. Please try again.");
        }

        // Enter product price
        while (true)
        {
            Console.Write("Enter price (Q to return): ");
            string? input = Console.ReadLine();

            if (input == null || input.Trim().ToUpper() == "Q")
            {
                return;
            }

            if (double.TryParse(input, out price)
                && _logic.IsValidPrice(price))
            {
                break;
            }

            Console.WriteLine("Invalid price. Please enter a non-negative number.");
        }

        // Save product
        if (_logic.AddConsumable(name, category, price))
        {
            Console.WriteLine();
            Console.WriteLine("Product added successfully!");
        }
        else
        {
            Console.WriteLine("Could not add the product.");
        }

        Pause();
    }

    private static void Pause()
    {
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey(true);
    }

    private static ConsumableModel? SelectExtra()
    {
        while (true)
        {
            Console.Clear();

            Console.WriteLine("=== Search Extras ===");
            Console.WriteLine("Press Enter to show all products.");
            Console.Write("Enter product name (Q to return): ");

            string? search = Console.ReadLine();

            if (search == null || search.Trim().ToUpper() == "Q")
            {
                return null;
            }

            List<ConsumableModel> consumables =
                _logic.SearchConsumables(search);

            ConsoleMenu menu = new();

            _options.Clear();

            _options.Add(new InfoOption("=== Select a Product ==="));

            foreach (ConsumableModel item in consumables)
            {
                _options.Add(new SelectOption(
                    $"{item.Name} - {item.Category} - €{item.Price:F2}"
                ));
            }

            if (consumables.Count == 0)
            {
                _options.Add(new InfoOption("No products found."));
            }

            _options.Add(new SelectOption("Search again"));

            menu.SetOptions(_options);

            int selected = menu.SelectOption();

            if (selected == -1)
            {
                return null;
            }

            if (_options[selected].Label == "Search again")
            {
                continue;
            }

            return consumables[selected - 1];
        }
    }


    private static void EditExtras()
    {
        ConsumableModel? item = SelectExtra();

        if (item == null)
        {
            return;
        }

        Console.Clear();
        Console.WriteLine("=== Edit Extras ===");
        Console.WriteLine();

        string name = item.Name;
        string category = item.Category;
        double price = item.Price;

        // Edit product name
        while (true)
        {
            Console.WriteLine($"Current name: {item.Name}");
            Console.Write("Enter new name (N to keep, Q to return): ");

            string? input = Console.ReadLine();

            if (input == null || input.Trim().ToUpper() == "Q")
            {
                return;
            }

            if (input.Trim().ToUpper() == "N")
            {
                break;
            }

            if (_logic.IsValidName(input))
            {
                name = input;
                break;
            }

            Console.WriteLine("Product name cannot be empty.");
        }

        Console.WriteLine();

        // Edit product category
        while (true)
        {
            Console.WriteLine($"Current category: {item.Category}");
            Console.WriteLine(
                "Available categories: Food, Drinks, Combos, Extras"
            );

            Console.Write("Enter new category (N to keep, Q to return): ");

            string? input = Console.ReadLine();

            if (input == null || input.Trim().ToUpper() == "Q")
            {
                return;
            }

            if (input.Trim().ToUpper() == "N")
            {
                break;
            }

            string? validCategory = _logic.NormalizeCategory(input);

            if (validCategory != null)
            {
                category = validCategory;
                break;
            }

            Console.WriteLine("Invalid category. Please try again.");
        }

        Console.WriteLine();

        // Edit product price
        while (true)
        {
            Console.WriteLine($"Current price: €{item.Price:F2}");
            Console.Write("Enter new price (N to keep, Q to return): ");

            string? input = Console.ReadLine();

            if (input == null || input.Trim().ToUpper() == "Q")
            {
                return;
            }

            if (input.Trim().ToUpper() == "N")
            {
                break;
            }

            if (double.TryParse(input, out double newPrice)
                && _logic.IsValidPrice(newPrice))
            {
                price = newPrice;
                break;
            }

            Console.WriteLine(
                "Invalid price. Please enter a non-negative number."
            );
        }

        // Save changes
        if (_logic.EditConsumable(item, name, category, price))
        {
            Console.WriteLine();
            Console.WriteLine("Product updated successfully!");
        }
        else
        {
            Console.WriteLine("Could not update the product.");
        }

        Pause();
    }


    private static void DeleteExtras()
    {
        ConsumableModel? item = SelectExtra();

        if (item == null)
        {
            return;
        }

        Console.Clear();

        Console.WriteLine("=== Delete Extras ===");
        Console.WriteLine();

        Console.WriteLine($"Name: {item.Name}");
        Console.WriteLine($"Category: {item.Category}");
        Console.WriteLine($"Price: €{item.Price:F2}");

        Console.WriteLine();

        while (true)
        {
            Console.Write("Are you sure you want to delete this product? (Y/N): ");

            string? input = Console.ReadLine();

            if (input == null)
            {
                return;
            }

            if (input.Trim().ToUpper() == "Y")
            {
                _logic.DeleteConsumable(item);

                Console.WriteLine("Product deleted successfully!");

                Pause();
                return;
            }

            if (input.Trim().ToUpper() == "N")
            {
                Console.WriteLine("Deletion cancelled.");

                Pause();
                return;
            }

            Console.WriteLine("Invalid input. Please enter Y or N.");
        }
    }
}
