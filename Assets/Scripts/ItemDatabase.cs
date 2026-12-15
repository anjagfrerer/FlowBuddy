using UnityEngine;

[CreateAssetMenu(fileName = "ItemDatabase", menuName = "Item Management/Item Database")]
public class ItemDatabase : ScriptableObject
{
    [SerializeField]
    private ItemEntry[] items;

    public ItemEntry[] getItems()
    {
        return items;
    }
}

[System.Serializable]
public class ItemEntry
{
    [SerializeField]
    private string name;
    [SerializeField]
    private Sprite image;
    [SerializeField]
    private int price;
    [SerializeField]
    private ShopItemCategory category;
    [SerializeField]
    private int satisfactionValue;
    [SerializeField]
    private Sprite clothesItemSprite;

    public string GetName() => name;
    public Sprite GetImage() => image;
    public int GetPrice() => price;
    public ShopItemCategory GetCategory() => category;
    public int GetSatisfactionValue() => satisfactionValue;
    public Sprite GetClothesItemSprite() => clothesItemSprite;
}