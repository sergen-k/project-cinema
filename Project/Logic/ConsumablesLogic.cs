public class ConsumablesLogic
{
    private ConsumableAccess _access = new ConsumableAccess();

    private List<ConsumableOrderModel> _selectedItems = new();

    public List<ConsumableModel> GetAll()
    {
        return _access.GetAll();
    }

    public bool AddItem(ConsumableModel item, int quantity)
    {
        if (quantity <= 0)
        {
            return false;
        }

        foreach (ConsumableOrderModel order in _selectedItems)
        {
            if (order.ConsumableId == item.Id)
            {
                order.Quantity += quantity;
                return true;
            }
        }

        ConsumableOrderModel newOrder = new ConsumableOrderModel(
            0,
            0,
            item.Id,
            quantity,
            item.Price
        );

        _selectedItems.Add(newOrder);

        return true;
    }

    public List<ConsumableOrderModel> GetSelectedItems()
    {
        return _selectedItems;
    }

    public double CalculateTotal()
    {
        double total = 0;

        foreach (ConsumableOrderModel order in _selectedItems)
        {
            total += order.Quantity * order.UnitPrice;
        }

        return total;
    }

    public bool ChangeQuantity(long consumableId, int newQuantity)
    {
        if (newQuantity <= 0)
        {
            return false;
        }

        foreach (ConsumableOrderModel order in _selectedItems)
        {
            if (order.ConsumableId == consumableId)
            {
                order.Quantity = newQuantity;
                return true;
            }
        }

        return false;
    }

    public bool RemoveItem(long consumableId)
    {
        for (int i = 0; i < _selectedItems.Count; i++)
        {
            if (_selectedItems[i].ConsumableId == consumableId)
            {
                _selectedItems.RemoveAt(i);
                return true;
            }
        }

        return false;
    }

    public ConsumableModel GetItemByOrder(ConsumableOrderModel order)
    {
        return _access.Select((int) order.ConsumableId);
    }

    public List<ConsumableModel> GetByCategory(List<ConsumableModel> consumables, string category)
    {
        List<ConsumableModel> result = new List<ConsumableModel>();

        foreach (ConsumableModel item in consumables)
        {
            if (IsInCategory(item.Category, category))
            {
                result.Add(item);
            }
        }

        return result;
    }

    private bool IsInCategory(string itemCategory, string category)
    {
        string value = itemCategory.Trim().ToLower();

        if (category == "Food")
        {
            return value == "food" || value == "foods";
        }

        if (category == "Drinks")
        {
            return value == "drink" || value == "drinks";
        }

        if (category == "Combos")
        {
            return value == "combo" || value == "combos";
        }

        if (category == "Extras")
        {
            return value == "extra" || value == "extras";
        }

        return false;
    }

    public List<ConsumableModel> GetAvailable()
    {
        return _access.GetAvailable();
    }

    public bool IsValidName(string name)
    {
        return !string.IsNullOrWhiteSpace(name);
    }

    public string? NormalizeCategory(string category)
    {
        string value = category.Trim().ToLower();

        if (value == "food" || value == "foods")
        {
            return "Food";
        }

        if (value == "drink" || value == "drinks")
        {
            return "Drink";
        }

        if (value == "combo" || value == "combos")
        {
            return "Combo";
        }

        if (value == "extra" || value == "extras")
        {
            return "Extras";
        }

        return null;
    }

    public bool IsValidPrice(double price)
    {
        return price >= 0 && price <= double.MaxValue;
    }

    public bool AddConsumable(string name, string category, double price)
    {
        if (!IsValidName(name))
        {
            return false;
        }

        string? validCategory = NormalizeCategory(category);

        if (validCategory == null)
        {
            return false;
        }

        if (!IsValidPrice(price))
        {
            return false;
        }

        ConsumableModel item = new ConsumableModel(
            0,
            name.Trim(),
            validCategory,
            price
        );

        _access.Write(item);

        return true;
    }


    public List<ConsumableModel> SearchConsumables(string search)
    {
        List<ConsumableModel> consumables = GetAvailable();

        List<ConsumableModel> result = new List<ConsumableModel>();

        search = search.Trim().ToLower();

        foreach (ConsumableModel item in consumables)
        {
            if (item.Name.ToLower().Contains(search))
            {
                result.Add(item);
            }
        }

        return result;
    }


    public bool EditConsumable(ConsumableModel item, string name,
        string category, double price)
    {
        if (!IsValidName(name))
        {
            return false;
        }

        string? validCategory = NormalizeCategory(category);

        if (validCategory == null)
        {
            return false;
        }

        if (!IsValidPrice(price))
        {
            return false;
        }

        if (name != item.Name)
        {
            item.Name = name.Trim();
        }

        if (category != item.Category)
        {
            item.Category = validCategory;
        }

        item.Price = price;

        _access.Update(item);

        return true;
    }

    public void DeleteConsumable(ConsumableModel item)
    {
        _access.Delete(item);
    }
}