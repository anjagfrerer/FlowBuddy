using TMPro;
using UnityEngine;


public class InventoryFood : InventoryItem
{
    [SerializeField] private TMP_Text ItemAmount_TextField;
    [Header("Dragon")]
    [SerializeField] private int SatisfactionValue;

    public void Start()
    {
        ItemAmount_TextField.text = "0";
    }
    public override void OnPress()
    {
        StatusBarManager.OnStatusValueAdd(SatisfactionValue);
    }
}