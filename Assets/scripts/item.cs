using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using System;

public class item : MonoBehaviour
{
    [SerializeField] public InventoryItem inventoryItem;
    [SerializeField] public int count;
    public int priorety;
    [SerializeField] public Text itemInfoText;
    bool isMerging = false;
    public string uniqueID;
    public bool isSceneItem = false;
    saveManeger saveManager;

    private void Awake()
    {
        saveManager = FindObjectOfType<saveManeger>();
    }

    public void Update()
    {
        if (count <= 0)
        {
            if (isSceneItem)
            {
                saveManager.pickedUpSceneItems.Add(transform.position);
            }
            Destroy(gameObject);
        }

        if (!isMerging)
        {
            StartCoroutine(MergeNearbyItemsWithDelay());
        }
        switch (PlayerPrefs.GetInt("LanguageIndex"))
        {
            case 0:
                itemInfoText.text = inventoryItem.itemName + "\n" + count.ToString() + " x";
                break;
            case 1:
                itemInfoText.text = inventoryItem.itemNameEn + "\n" + count.ToString() + " x";
                break;
            case 2:
                itemInfoText.text = inventoryItem.itemNameFr + "\n" + count.ToString() + " x";
                break;
            case 3:
                itemInfoText.text = inventoryItem.itemNameSp + "\n" + count.ToString() + " x";
                break;
        }
    }

    private IEnumerator MergeNearbyItemsWithDelay()
    {
        isMerging = true;
        yield return new WaitForSeconds(0.4f);
        Collider[] colliders = Physics.OverlapSphere(transform.position, 2);
        foreach (Collider col in colliders)
        {
            if (col.CompareTag("item"))
            {
                item otherItem = col.GetComponentInParent<item>();
                if (otherItem.inventoryItem.ID == inventoryItem.ID && otherItem.priorety > priorety)
                {
                    count += otherItem.count;
                    if (otherItem.isSceneItem)
                    {
                        saveManager.pickedUpSceneItems.Add(transform.position);
                    }
                    Destroy(otherItem.gameObject);
                    isMerging = false;
                    yield return new WaitForSeconds(0.3f);
                }
            }
        }
        isMerging = false;
    }

    public void Start()
    {
        if (string.IsNullOrEmpty(uniqueID))
        {
            uniqueID = Guid.NewGuid().ToString();
        }
        isSceneItem = false;
    }
}
