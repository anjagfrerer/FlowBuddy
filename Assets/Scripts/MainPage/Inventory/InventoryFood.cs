using TMPro;
using UnityEngine;


public class InventoryFood : InventoryItemUI
{
    public override void OnPress()
    {
        DataManager.Instance.SubtractFromInventory(itemName);
        amount -= 1;

        
        if(amount < 1)      DisableItem();
        else if(amount < 2) ItemAmount_Display.SetActive(false);
        else                ItemAmount_TextField.SetText(amount.ToString());

        StatusBarManager.OnStatusValueAdd(SatisfactionValue);
    }
}