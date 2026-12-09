using TMPro;
using UnityEngine;
using UnityEngine.UI;

public abstract class InventoryItemUI : MonoBehaviour
{
    [Header("UIElements")]
    [SerializeField]
    protected Image Item_Image;
    [SerializeField]
    private TMP_Text ItemName_TextField;

    [SerializeField] 
    protected TMP_Text ItemAmount_TextField;
    [SerializeField] 
    protected int SatisfactionValue;
    [SerializeField]
    private Button button;

    public void InitializeUI(ItemEntry item,uint count = 0)
    {
        Item_Image.sprite = item.getImage();
        ItemName_TextField.text = item.getName();
        if(count > 1)
            ItemAmount_TextField.text = count.ToString();
        else
        {
            ItemAmount_TextField.gameObject.SetActive(false);
            if(count < 1)
            {
                button.interactable = false;
            }
            else
                button.interactable = true;
        }

        SatisfactionValue = item.getSatisfactionValue();
    }

    public void DisableItem()
    {
        button.interactable = false;
    }
    
    public abstract void OnPress();

}
