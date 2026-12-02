using UnityEngine;

[CreateAssetMenu(fileName = "ItemDatabase", menuName = "Item Management/Item Database")]
public class ItemDatabase : ScriptableObject
{
    [System.Serializable]
    public struct ItemEntry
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
    }

    [SerializeField]
    private ItemEntry[] items;

    public ItemEntry[] getItems()
    {
        return items;
    }
}
