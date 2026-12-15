using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CheckoutPanel : MonoBehaviour
{
    public TMP_Text itemInfoText;
    public Button buyButton;

    private ItemEntry selectedItem;
    private bool isSelected;

    [SerializeField]
    private CoinsDisplay coinsDisplay;

    void Start()
    {
        isSelected = false;
        buyButton.onClick.AddListener(() =>
        {
            OnBuyClicked();
            // Update coins display
            coinsDisplay.DisplayCoins();
        });
    }

    public void SelectItem(ItemEntry item)
    {
        selectedItem = item;
        isSelected = true;
        Debug.Log("Selected item: " + selectedItem.GetName() + ", Category: " + selectedItem.GetCategory());
        itemInfoText.text = selectedItem.GetName() + ": " + selectedItem.GetPrice() + " coins";
    }

    public void OnBuyClicked()
    {
        Debug.Log("Coins: " + DataManager.Instance.appData.user.coins + " Price: " + selectedItem.GetPrice());

        if (!isSelected)
        {
            Debug.LogError("Please select an item first!");
            itemInfoText.text = "No item selected";
            return;
        }

        if (DataManager.Instance.appData.user.coins >= selectedItem.GetPrice())
        {
            DataManager.Instance.appData.user.coins -= selectedItem.GetPrice();
            
            // Add item
            bool purchased = DataManager.Instance.AddToInventory(selectedItem.GetName(), selectedItem.GetCategory(), 1);

            DataManager.Instance.SaveData();

            if (purchased)
                Debug.Log(selectedItem.GetName() + " purchased!");
        }
        else
        {
            Debug.Log("Not enough coins!");
        }
    }

    // Use in the Inspector
    public void EditorAddCoins()
    {
        DataManager.Instance.appData.user.coins += 1000;
        DataManager.Instance.SaveData();
        Debug.Log("100 coins added!");
        // Update coins display
        coinsDisplay.DisplayCoins();
    }
}