using TMPro;
using UnityEngine;
using UnityEngine.UI;

public abstract class InventoryItemUI : MonoBehaviour
{
    [Header("UIElements")]
    [SerializeField]
    private Image Item_Image;
    [SerializeField]
    protected TMP_Text ItemName_TextField;
    [SerializeField] 
    protected GameObject ItemAmount_Display;
    [SerializeField] 
    protected TMP_Text ItemAmount_TextField;
    [SerializeField] 
    protected int SatisfactionValue;
    [SerializeField]
    private Button button;

    protected int amount;
    protected string itemName;


    void Awake()
    {
        ItemAmount_TextField = ItemAmount_Display.GetComponentInChildren<TMP_Text>();
        if(!ItemAmount_TextField) Debug.LogError($"{name}: No text component for item amount found.");
    }

    public void InitializeUI(ItemEntry item,int count = 0)
    {
        Item_Image.sprite = item.getImage();

        itemName = item.getName();
        ItemName_TextField.text = itemName;

        amount = count;

        if(amount > 1)
            ItemAmount_TextField.text = amount.ToString();
        else
        {
            ItemAmount_Display.SetActive(false);
            if(amount< 1)
            {
                DisableItem();
            }
            else
                EnableItem();
        }

        SatisfactionValue = item.getSatisfactionValue();
    }
    public void DisableItem()
    {
        button.interactable = false;
        Item_Image.color = new Color(0,0,0,0.7f);
    }
    public void EnableItem()
    {
        button.interactable = true;
        Item_Image.color = new Color(255,255,255,1f);
    }
    
    public abstract void OnPress();

}
