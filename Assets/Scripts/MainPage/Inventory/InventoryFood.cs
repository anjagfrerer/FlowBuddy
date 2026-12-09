using TMPro;
using UnityEngine;


public class InventoryFood : InventoryItemUI
{

    public override void OnPress()
    {
        StatusBarManager.OnStatusValueAdd(SatisfactionValue);
    }
}