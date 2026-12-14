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
        DataManager.Instance.setEquippedItem(itemData.ItemName);
        ToggleExtraDisplay(false);
    }
}