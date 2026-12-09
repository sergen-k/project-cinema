public static class FoodsAndDrinks
{
    private static List<OptionBase> _options = new();

    public static List<ConsumableOrderModel> Start()
    {
        ConsumablesLogic logic = new ConsumablesLogic();

        List<ConsumableModel> consumables = logic.GetAvailable();

        string[] categories = { "Food", "Drinks", "Combos", "Extras" };

        while (true)
        {
            ConsoleMenu menu = new();
            _options.Clear();

            _options.Add(new InfoOption("=== Order Consumables ==="));

            foreach (string category in categories)
            {
                _options.Add(new SelectOption($"Order {category}"));
            }

            _options.Add(new SelectOption("Continue"));

            menu.SetOptions(_options);
            int option = menu.SelectOption();

            // Return to seat selection
            if (option == -1)
            {
                return new List<ConsumableOrderModel>()
                {
                    new(-1, 0, 0, 0, 0)
                };
            }

            if (_options[option].Label == "Continue")
            {
                int result = ReviewOrder(logic, consumables);

                if (result == 1)
                {
                    return logic.GetSelectedItems();
                }

                if (result == 2)
                {
                    return null;
                }

                continue;
            }

            string selectedCategory = categories[option - 1];

            OrderCategory(logic, consumables, selectedCategory);
        }
    }

    // Wait for a key press so messages stay visible before the menu redraws
    private static void Pause()
    {
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey(true);
    }

    private static void ShowSummary(ConsumablesLogic logic, List<ConsumableModel> consumables)
    {
        _options.Clear();
        _options.Add(new InfoOption("=== Order Summary ==="));

        List<ConsumableOrderModel> selectedItems = logic.GetSelectedItems();

        int number = 1;

        if (selectedItems.Count == 0)
        {
            _options.Add(new InfoOption("No items selected."));
            return;
        }

        foreach (ConsumableOrderModel order in selectedItems)
        {
            foreach (ConsumableModel item in consumables)
            {
                if (order.ConsumableId == item.Id)
                {
                    double subtotal = order.Quantity * order.UnitPrice;

                    _options.Add(new InfoOption($"{number}. {order.Quantity} x {item.Name} - €{subtotal:F2}"));

                    number++;
                    break;
                }
            }
        }

        _options.Add(new InfoOption(""));
        _options.Add(new InfoOption($"Total: €{logic.CalculateTotal():F2}"));
    }

    // Let the user pick one of the currently selected items. Returns null when they go back.

    private static ConsumableModel? SelectItem(ConsumablesLogic logic, List<ConsumableModel> consumables)
    {
        ConsoleMenu menu = new();
        _options.Clear();

        List<ConsumableModel> selectedConsumables = new List<ConsumableModel>();

        _options.Add(new InfoOption("=== Select an Item ==="));

        foreach (ConsumableOrderModel order in logic.GetSelectedItems())
        {
            foreach (ConsumableModel item in consumables)
            {
                if (order.ConsumableId == item.Id)
                {
                    double subtotal = order.Quantity * order.UnitPrice;

                    selectedConsumables.Add(item);

                    _options.Add(new SelectOption($"{order.Quantity} x {item.Name} - €{subtotal:F2}"));

                    break;
                }
            }
        }

        menu.SetOptions(_options);
        int selected = menu.SelectOption();

        if (selected == -1)
        {
            return null;
        }

        return selectedConsumables[selected - 1];
    }


    private static int ReviewOrder(ConsumablesLogic logic, List<ConsumableModel> consumables)
    {
        while (true)
        {
            _options.Clear();
            ConsoleMenu menu = new();

            ShowSummary(logic, consumables);

            _options.Add(new InfoOption(""));
            _options.Add(new SelectOption("Confirm and Continue"));
            _options.Add(new SelectOption("Change Quantity"));
            _options.Add(new SelectOption("Remove Item"));
            _options.Add(new SelectOption("Add More Items"));

            menu.SetOptions(_options);
            int choice = menu.SelectOption();

            // Cancel food selection
            if (choice == -1)
            {
                return 2;
            }

            string selectedOption = _options[choice].Label;

            // Confirm order
            if (selectedOption == "Confirm and Continue")
            {
                return 1;
            }

            // Return to food selection
            if (selectedOption == "Add More Items")
            {
                return 0;
            }

            // Change quantity or remove item
            if (logic.GetSelectedItems().Count == 0)
            {
                Console.Clear();
                Console.WriteLine("No items selected.");
                Pause();
                continue;
            }

            ConsumableModel? selectedItem = SelectItem(logic, consumables);

            if (selectedItem == null)
            {
                continue;
            }

            long consumableId = selectedItem.Id;

            if (selectedOption == "Change Quantity")
            {
                Console.Clear();
                Console.WriteLine($"Selected: {selectedItem.Name}");
                Console.Write("Enter new quantity: ");

                if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity <= 0)
                {
                    Console.Clear();
                    Console.WriteLine("Invalid quantity.");
                    Pause();
                    continue;
                }

                Console.Clear();
                logic.ChangeQuantity(consumableId, quantity);
                Console.WriteLine("Quantity updated!");
                Pause();
            }
            else if (selectedOption == "Remove Item")
            {
                Console.Clear();
                logic.RemoveItem(consumableId);
                Console.WriteLine("Item removed!");
                Pause();
            }
        }
    }

    private static void OrderCategory(ConsumablesLogic logic, List<ConsumableModel> consumables, string category)
    {
        List<ConsumableModel> categoryItems = logic.GetByCategory(consumables, category);

        while (true)
        {
            ConsoleMenu menu = new();
            _options.Clear();

            _options.Add(new InfoOption($"=== Order {category} ==="));

            if (categoryItems.Count == 0)
            {
                _options.Add(new InfoOption("No products available."));
            }

            foreach (ConsumableModel item in categoryItems)
            {
                _options.Add(
                    new SelectOption($"{item.Name} - €{item.Price:F2}")
                );
            }

            menu.SetOptions(_options);
            int option = menu.SelectOption();

            if (option == -1)
            {
                return;
            }

            ConsumableModel selectedItem = categoryItems[option - 1];

            int quantity;

            while (true)
            {
                Console.Clear();

                Console.WriteLine(
                    $"Selected: {selectedItem.Name} - €{selectedItem.Price:F2}"
                );

                Console.Write("Enter quantity: ");

                if (int.TryParse(Console.ReadLine(), out quantity)
                    && quantity > 0)
                {
                    break;
                }

                Console.WriteLine(
                    "Invalid quantity. Please enter a positive number."
                );

                Pause();
            }

            logic.AddItem(selectedItem, quantity);

            Console.Clear();

            Console.WriteLine($"{quantity} x {selectedItem.Name} added successfully!");

            Pause();
        }
    }
}