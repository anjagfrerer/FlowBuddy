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
    [SerializeField] protected int SatisfactionValue;
    public abstract void OnPress();
}
