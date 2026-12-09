using System.Collections.Generic;


public class InventoryItemController
{
    public List<InventoryItem> GetAllItems()
    {
        return DataManager.Instance.appData.inventory;
    }

    public void RemoveItem(string name)
    {
    }
}