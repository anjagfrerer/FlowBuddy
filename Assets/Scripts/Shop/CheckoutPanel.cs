using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CheckoutPanel : MonoBehaviour
{
    public TMP_Text itemInfoText;
    public Button buyButton;

    private ItemEntry selectedItem;
    private bool isSelected;

    void Start()
    {
        isSelected = false;
        buyButton.onClick.AddListener(() =>
        {
            OnBuyClicked();
        });
    }

    public void SelectItem(ItemEntry item)
    {
        selectedItem = item;
        isSelected = true;
        Debug.Log(item.getName());
        itemInfoText.text = item.getName() + ": " + item.getPrice() + " coins";
    }

    public void OnBuyClicked()
    {
        Debug.Log("Coins: " + DataManager.Instance.appData.user.coins + " Price: " + selectedItem.getPrice());

        if (!isSelected)
        {
            Debug.Log("Please select an item first!");
            return;
        }

        if (DataManager.Instance.appData.user.coins >= selectedItem.getPrice())
        {
            DataManager.Instance.appData.user.coins -= selectedItem.getPrice();
            DataManager.Instance.SaveData();
            Debug.Log(selectedItem.getName() + " purchased!");
        }
        else
        {
            Debug.Log("Not enough coins!");
        }
    }

    public void CheatCoins()
    {
        DataManager.Instance.appData.user.coins += 1000;
        DataManager.Instance.SaveData();
        Debug.Log("1000 coins added!");
    }
}