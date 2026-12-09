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
    private GameObject ItemAmount_Display;
    protected TMP_Text ItemAmount_TextField;
    [SerializeField] 
    protected int SatisfactionValue;
    [SerializeField]
    private Button button;

    void Awake()
    {
        ItemAmount_TextField = ItemAmount_Display.GetComponentInChildren<TMP_Text>();
        if(!ItemAmount_TextField) Debug.LogError($"{name}: No text component for item amount found.");
    }

    public void InitializeUI(ItemEntry item,int count = 0)
    {
        Item_Image.sprite = item.getImage();
        ItemName_TextField.text = item.getName();
        if(count > 1)
            ItemAmount_TextField.text = count.ToString();
        else
        {
            ItemAmount_Display.SetActive(false);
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
