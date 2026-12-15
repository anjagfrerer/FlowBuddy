using UnityEngine;


public class InventoryClothes : InventoryItemUI
{
    public override void HandleExtra()
    {
        if(itemData.usedBefore == false){
            SetExtraDisplayValue("new");
        }
        else
        {
            ToggleExtraDisplay(false);
        }
    }

    public override void OnPress()
    {
        if(!itemData.usedBefore) StatusBarManager.OnStatusValueAdd(itemData.SatisfactionValue);
        DataManager.Instance.setEquippedItem(itemData.ItemName);
        ToggleExtraDisplay(false);

        DragonRenderer.ChangeHat.Invoke(itemData.ItemName);
    }
}