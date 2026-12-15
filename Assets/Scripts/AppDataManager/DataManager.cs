using System;
using System.IO;
using System.Linq;
using UnityEngine;

// Test comment
public class DataManager : MonoBehaviour
{
    public static DataManager Instance { get; private set; }

    private string filePath;
    public AppData appData;
    public string selectedSubjectName; //speichert welches subject geklickt wurde
    public string selectedSubjectId;
    public string selectedTaskName;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        InitDataManager();
        LoadData();
    }

    public void InitDataManager()
    {
        filePath = Path.Combine(Application.persistentDataPath, "flowbuddy_data.json");
        Debug.Log($"Appdata will be stored in: {filePath}");
    }

    public void SaveData()
    {
        string json = JsonUtility.ToJson(appData, true);
        File.WriteAllText(filePath, json);
    }

    public void Editor_DeleteData()
    {
        if(File.Exists(filePath) && (JsonUtility.FromJson<AppData>(File.ReadAllText(filePath))!= null))
            File.Delete(filePath);
        else
            Debug.LogError($"{name}: File not exist or not appdata");
    }

    public void LoadData()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            appData = JsonUtility.FromJson<AppData>(json);
        }
        else
        {
            appData = new AppData();
        }

        if (EnergyBudget.MigrateIfNeeded(appData))
            SaveData();

        if (DataManager.Instance == null)
            Debug.LogError("No datamanager instance found");

        if (DataManager.Instance.appData == null)
            Debug.LogError("No datamanager instance appdata found");
    }

    public void AddSubject(string name)
    {
        if (appData.subjects.Exists(s => s.name == name))
            return;

        appData.subjects.Add(new Subject { id = System.Guid.NewGuid().ToString(), name = name });
        SaveData();
    }

    public void DeleteSubject(string name)
    {
        Subject toRemove = appData.subjects.Find(s => s.name == name);
        if (toRemove != null)
        {
            appData.subjects.Remove(toRemove);
            SaveData();
        }
    }

    public void EditSubject(string oldName, string newName)
    {
        Subject subjectToEdit = appData.subjects.Find(s => s.name == oldName);

        if (subjectToEdit != null)
        {
            if (appData.subjects.Exists(s => s.name == newName && s.name != oldName))
            {
                Debug.LogWarning($"Edit failed: Subject with name '{newName}' already exists.");
                return;
            }

            subjectToEdit.name = newName;

            SaveData();
            Debug.Log($"Subject '{oldName}' was renamed to '{newName}'");
        }
        else
        {
            Debug.LogError($"Edit failed: Subject '{oldName}' not found.");
        }
    }

    public bool AddToInventory(string itemName, ShopItemCategory category, int amount = 1)
    {
        if (string.IsNullOrEmpty(itemName) || amount <= 0)
            return false;

        
        InventoryItem existing = appData.inventory.Find(i => string.Equals(i.itemName, itemName, System.StringComparison.OrdinalIgnoreCase));

        // Is it a first item? Add it, regardless of type
        if (existing == null)
        {
            appData.inventory.Add(new InventoryItem { itemName = itemName, quantity = amount, category = category });
        }
        else // There exists one, so check type
        {
            existing.category = category;
            if (category == ShopItemCategory.Food)
            {
                existing.quantity += amount;
            } 
            else
            {
                Debug.LogError("No duplicate clothes");
                return false;
            }
        }

        SaveData();
        return true;
    }
    public bool SubtractFromInventory(string itemName, int amount = 1)
    {
        if (string.IsNullOrEmpty(itemName) || amount <= 0)
            return false;

        InventoryItem item = appData.inventory.Find(i => string.Equals(i.itemName, itemName, System.StringComparison.OrdinalIgnoreCase));

        if (item == null){Debug.LogError($"Item '{itemName}' not found");return false;}
        item.quantity -= amount; 

        SaveData();
        return true;

    }
    public InventoryItem GetInventoryItem(string itemName)
    {
        return appData.inventory.First(i => i.itemName == itemName);
    }
    public void setEquippedItem(string ItemName)
    {
        if (appData.currentEquippedItem == ItemName) return;
        GetInventoryItem(ItemName).used = true;
        appData.currentEquippedItem = ItemName;
        SaveData();
    }

    //Editor Functions
    public void EditorClearInventory()
    {
        appData.inventory.Clear();
        SaveData();
        return;
    }

}
