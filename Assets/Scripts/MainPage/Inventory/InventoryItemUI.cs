using TMPro;
using UnityEngine;
using UnityEngine.UI;



public abstract class InventoryItemUI : MonoBehaviour
{
    [Header("UIElements")]
    [SerializeField]
    private Image Item_Image;
    [SerializeField]
    private TMP_Text ItemName_TextField;
    [SerializeField]
    private GameObject ItemExtra_Display;
    [SerializeField]
    private TMP_Text ItemExtra_TextField;
    [SerializeField]
    private Button button;

    protected class ItemData
    {
        public int Amount { get; set; }
        public int SatisfactionValue { get; private set; }
        public string ItemName { get; private set; }
        public ShopItemCategory category { get; private set; }
        public bool usedBefore { get; set; }

        public ItemData(int amount, int satval, string itemName, ShopItemCategory cat, bool used)
        {
            Amount = amount;
            SatisfactionValue = satval;
            ItemName = itemName;
            category = cat;
            usedBefore = used;
        }
    }
    protected ItemData itemData;

    void Awake()
    {
        ItemExtra_TextField = ItemExtra_Display.GetComponentInChildren<TMP_Text>();
        if (!ItemExtra_TextField) Debug.LogError($"{name}: No text component for item amount found.");
    }
    public void InitializeUI(ItemEntry item, InventoryItem data)
    {
        itemData = new ItemData(data.quantity, item.GetSatisfactionValue(), data.itemName, item.GetCategory(), data.used);
        Item_Image.sprite = item.GetImage();
        ItemName_TextField.text = item.GetName();

        HandleExtra();
    }
    public void DisableItem()
    {
        button.interactable = false;
        Item_Image.color = new Color(0, 0, 0, 0.7f);
        ToggleExtraDisplay(false);
    }

    protected void ToggleExtraDisplay(bool enable) => ItemExtra_Display.SetActive(enable);
    protected void SetExtraDisplayValue(string text)
    {
        ToggleExtraDisplay(true);
        ItemExtra_TextField.SetText(text);
    }

    public abstract void HandleExtra();
    public abstract void OnPress();

}
