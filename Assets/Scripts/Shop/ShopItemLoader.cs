using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;

public class ShopItemLoader : MonoBehaviour
{
    public Transform content;
    public GameObject shopItemButton;
    public List<ItemEntry> itemEntry;
    private List<GameObject> spawnedItems = new List<GameObject>();

    void Start()
    {
        var itemData = Resources.Load<ItemDatabase>("ItemDatabase").getItems();
        Debug.Log("ShopItemLoader Start, item count: " + itemEntry.Count);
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
        GameObject newItem = Instantiate(shopItemButton, content);
        spawnedItems.Add(newItem);
        Debug.Log("Instantiated: " + newItem.name + " parent: " + newItem.transform.parent.name);
        
        TMP_Text nameText = newItem.transform.Find("InfoPanel/Name").GetComponent<TMP_Text>();
        TMP_Text priceText = newItem.transform.Find("InfoPanel/Price/PriceText").GetComponent<TMP_Text>();
        Image img = newItem.transform.Find("Image").GetComponent<Image>();

        nameText.text = item.getName();
        priceText.text = item.getPrice() + " coins";
        img.sprite = item.getImage();

        Button button = newItem.GetComponent<Button>();
        button.onClick.AddListener(() => {
            FindAnyObjectByType<CheckoutPanel>().SelectItem(item);
        });
    }

    public void FilterByCategory(ShopItemCategory category)
    {
        foreach (GameObject item in spawnedItems)
            Destroy(item);
        spawnedItems.Clear();

        foreach (var item in itemEntry)
        {
            if (item.getCategory() == category)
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
