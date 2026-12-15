using TMPro;
using UnityEngine;


public class InventoryFood : InventoryItemUI
{
    public override void HandleExtra()
    {
        SetAmount(itemData.Amount);
    }
    public override void OnPress()
    {
        if(DragonRenderer.Busy()) return;
        DragonRenderer.Eat?.Invoke();
        DataManager.Instance.SubtractFromInventory(itemData.ItemName);
        itemData.Amount -= 1;
        SetAmount(itemData.Amount);
        StatusBarManager.OnStatusValueAdd(itemData.SatisfactionValue);
    }

    void SetAmount(int value)
    {
        if(value < 1)      DisableItem();
        else if(value < 2) ToggleExtraDisplay(false);
        else               SetExtraDisplayValue(value.ToString());
    }
}