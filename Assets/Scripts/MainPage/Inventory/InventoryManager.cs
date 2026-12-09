using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    private ItemDatabase ItemDatabase;
    private List<InventoryItemUI> InventoryUIItems = new();

    [Header("Store Redirect")]
    [SerializeField] private GameObject ShopButton;

    [Header("Clothes")]
    [SerializeField] private Transform ContentClothes;
    [SerializeField] private InventoryClothes ClothesItemPrefab;

    [Header("Food")]
    [SerializeField] private Transform ContentFood;
    [SerializeField] private InventoryFood FoodItemPrefab;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Automatically loads the asset from the Resources folder
        ItemDatabase = Resources.Load<ItemDatabase>("ItemDatabase");

        if (ItemDatabase == null)
        {
            Debug.LogError($"{name}: ItemDatabase failed to initialize! 'ItemDatabase' asset not found in Resources folder.");
            return;
        }

        if (DataManager.Instance != null)
        {
            var inventory = DataManager.Instance.appData.inventory;


            foreach (var entry in inventory)
            {
                ItemEntry item = ItemDatabase.getItems().First(item => item.getName() == entry.itemName);

                if (item == null)
                {
                    Debug.LogError($"{name}: unknown item '{entry.itemName}' found");
                    continue;
                }

                AddItem(item, entry.quantity);
            }
            if(ContentClothes.childCount < 1) AddShopButton(ContentClothes);
            if(ContentFood.childCount < 1) AddShopButton(ContentFood);

        }
        else
        {
            Debug.LogError($"{name}: Datamanager not Initialized");
        }
    }

    void AddShopButton(Transform content)
    {
        Instantiate(ShopButton, content);
    }

    void AddItem(ItemEntry entry, int count)
    {
        InventoryItemUI item;
        switch (entry.getCategory())
        {
            case ShopItemCategory.Food: item = Instantiate(FoodItemPrefab, ContentFood); break;
            case ShopItemCategory.Clothes: item = Instantiate(ClothesItemPrefab, ContentClothes); break;
            default:
                Debug.LogError($"{name}: Undefined Shop Category '{entry.getCategory()}'");
                return;
        }
        InventoryUIItems.Add(item);
        item.InitializeUI(entry,count);
    }
}
