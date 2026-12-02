using UnityEngine.UI;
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
        private Image image;
        [SerializeField]
        private int price;
        [SerializeField]
        private ShopItemCategory category;
        [SerializeField]
        private int satisfactionValue;

        public string getName() => name;
        public Image getImage() => image;
        public int getPrice() => price;
        public ShopItemCategory getCategory() => category;
        public int getSatisfactionValue() => satisfactionValue; 
    }

    [SerializeField]
    private ItemEntry[] items;

    public ItemEntry[] getItems()
    {
        return items;
    }
}
