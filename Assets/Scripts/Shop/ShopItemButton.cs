using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopItemButton : MonoBehaviour
{
    public Button button;

    [Header("UI Elements")]
    [SerializeField]
    private TMP_Text nameText;
    [SerializeField]
    private TMP_Text priceText;
    [SerializeField]
    private Image img;

    public void Init(ItemEntry itemEntry)
    {
        nameText.text = itemEntry.GetName();
        priceText.text = itemEntry.GetPrice() + " coins";
        img.sprite = itemEntry.GetImage();
    }
}
