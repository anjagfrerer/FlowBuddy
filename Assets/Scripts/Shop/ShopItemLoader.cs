using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;

public class ShopItemLoader : MonoBehaviour
{
    public Transform content;
    public GameObject shopItemButton;
    public ItemEntry[] itemEntry;
    private List<GameObject> spawnedItems = new List<GameObject>();

    void Start()
    {
        itemEntry = Resources.Load<ItemDatabase>("ItemDatabase").getItems();
        Debug.Log("ShopItemLoader Start, item count: " + itemEntry.Length);
        LoadItems();
    }

    public void LoadItems()
    {
        foreach (var item in itemEntry)
        {
            AddListItem(item);
        }
    }

    private void AddListItem(ItemEntry item)
    {
        ShopItemButton newItem = Instantiate(shopItemButton, content).GetComponent<ShopItemButton>();
        spawnedItems.Add(newItem.gameObject);
        Debug.Log("Instantiated: " + newItem.name + " parent: " + newItem.transform.parent.name);

        newItem.Init(item);
        newItem.button.onClick.AddListener(() => {
            FindAnyObjectByType<CheckoutPanel>().SelectItem(item);
        });
    }

    public void FilterByCategory(int category)
    {
        foreach (GameObject item in spawnedItems)
            Destroy(item);
        spawnedItems.Clear();

        foreach (var item in itemEntry)
        {
            if ((int) item.getCategory() == category)
                AddListItem(item);
        }
    }

    public void ShowAll()
    {
        foreach (GameObject item in spawnedItems)
            Destroy(item);
        spawnedItems.Clear();

        foreach (var item in itemEntry)
            AddListItem(item);
    }
}
