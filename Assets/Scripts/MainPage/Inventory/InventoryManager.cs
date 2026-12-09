using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    private ItemDatabase ItemDatabase;
    private List<InventoryItemUI> InventoryUIItems = new();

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

        if (DataManager.Instance == null)
        {
            foreach (var entry in DataManager.Instance.appData.inventory)
            {
                ItemEntry item = ItemDatabase.getItems().First(item => item.getName() == entry.itemName);

                if (item == null)
                {
                    Debug.LogError($"{name}: unknown item '{entry.itemName}' found");
                    continue;
                }

                switch (item.getCategory())
                {
                    case ShopItemCategory.Food:
                        AddFoodItem(item);
                        break;
                    case ShopItemCategory.Clothes:
                        AddClothesItem(item);
                        break;
                    default:
                        Debug.LogError($"{name}: Undefined Shop Category '{item.getCategory()}'");
                        break;
                }

            }
        }
        else
        {
            Debug.LogError($"{name}: Datamanager not Initialized");
        }
    }

    void AddFoodItem(ItemEntry entry)
    {
        var item = Instantiate(FoodItemPrefab, ContentFood);
    }

    void AddClothesItem(ItemEntry entry)
    {

    }




}
