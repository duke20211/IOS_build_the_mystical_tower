using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[System.Serializable]
public class SaveData
{
    [SerializeField] public List<ItemData> items = new List<ItemData>();
    [SerializeField] public List<Vector3> pickedUpSceneItemPos = new List<Vector3>();
}

[System.Serializable]
public class ItemData
{
    public string uniqueID;
    public float posX, posY, posZ;
    public int ID;
    public int count;
    public bool isSceneItem;
}

public class saveManeger : MonoBehaviour
{
    public List<Vector3> pickedUpSceneItems = new List<Vector3>();
    public item[] items;
    public itemsBase itemBase;
    public Inventory inv;
    public float yOffset = 0.5f;
    float positionTolerance = 0.1f;
    public bool ArePositionsClose(Vector3 pos1, Vector3 pos2)
    {
        pos2.y += yOffset;
        return Vector3.Distance(pos1, pos2) < positionTolerance;
    }
    public void save()
    {
        FindObjectOfType<player>().save();
        FindObjectOfType<rifle>().save();
        npc[] npcs = FindObjectsOfType<npc>();
        for(int i = 0; i < npcs.Length; i++)
        {
            npcs[i].save();
        }
        checPoint[] checPoints = FindObjectsOfType<checPoint>();
        for(int i = 0; i < checPoints.Length; i++)
        {
            checPoints[i].save();
        }
        SaveData saveData = new SaveData();
        items = FindObjectsOfType<item>();
        foreach (item item in items)
        {
            if (item != null)
            {
                ItemData itemData = new ItemData
                {
                    uniqueID = item.uniqueID,
                    posX = item.transform.position.x,
                    posY = item.transform.position.y,
                    posZ = item.transform.position.z,
                    ID = item.inventoryItem.ID,
                    count = item.count,
                    isSceneItem = item.isSceneItem,
                };
                saveData.items.Add(itemData);
            }
        }
        string saveKey = "InventorySave_Scene_" + SceneManager.GetActiveScene().buildIndex;
        string json = JsonUtility.ToJson(saveData);
        PlayerPrefs.SetString(saveKey, json);
        PlayerPrefs.Save();
    }
    public void load()
    {
        string saveKey = "InventorySave_Scene_" + SceneManager.GetActiveScene().buildIndex;
        if (PlayerPrefs.HasKey(saveKey))
        {
            string json = PlayerPrefs.GetString(saveKey);
            SaveData saveData = JsonUtility.FromJson<SaveData>(json);
            Dictionary<string, item> sceneItems = new Dictionary<string, item>();
            item[] items = FindObjectsOfType<item>();
            foreach (ItemData itemData in saveData.items)
            {
                if (itemData.isSceneItem)
                {
                    Vector3 posScItem = new Vector3(itemData.posX, itemData.posY, itemData.posZ);
                    bool positionExists = false;
                    foreach (Vector3 savedPos in saveData.pickedUpSceneItemPos)
                    {
                        if (ArePositionsClose(savedPos, posScItem))
                        {
                            positionExists = true;
                            break;
                        }
                    }
                    if (!positionExists)
                    {
                        for (int i = 0; i < items.Length; i++)
                        {
                            if (ArePositionsClose(items[i].transform.position, posScItem))
                            {
                                Destroy(items[i]);
                                GameObject prefabSc = inv.itemsPrefabs[itemData.ID];
                                item newItemSc = Instantiate(prefabSc, posScItem, Quaternion.identity).GetComponent<item>();
                                newItemSc.count = itemData.count;
                                newItemSc.inventoryItem = itemBase.getItemWithID(itemData.ID);
                                newItemSc.uniqueID = itemData.uniqueID;
                                newItemSc.isSceneItem = itemData.isSceneItem;
                                break;
                            }
                        }
                    }
                }
                else
                {
                    Vector3 pos = new Vector3(itemData.posX, itemData.posY, itemData.posZ);
                    GameObject prefab = inv.itemsPrefabs[itemData.ID];
                    item newItem = Instantiate(prefab, pos, Quaternion.identity).GetComponent<item>();
                    newItem.count = itemData.count;
                    newItem.inventoryItem = itemBase.getItemWithID(itemData.ID);
                    newItem.uniqueID = itemData.uniqueID;
                    newItem.isSceneItem = itemData.isSceneItem;
                }
            }
        }
    }
    public void Start()
    {
        itemBase = FindObjectOfType<itemsBase>();
        inv = FindObjectOfType<Inventory>();
        item[] sceneItems = FindObjectsOfType<item>();
        foreach (item sceneItem in sceneItems)
        {
            sceneItem.isSceneItem = true;
        }

        if (PlayerPrefs.HasKey("priorety"))
        {
            inv.nowPrioretyItem = PlayerPrefs.GetInt("priorety");
        }
        inv.nowPrioretyItem++;
        load();
    }
}