using UnityEngine;
using UnityEngine.UI;
public class slot : MonoBehaviour
{
    int nowLang;
    [SerializeField] public Image icon;
    [SerializeField] public int ID = -1;
    [SerializeField] public Text countText;
    [SerializeField] public int count;
    public string nameItemRu;
    public string nameItemEn;
    public string nameItemFr;
    public string nameItemSp;
    public bool free;
    public bool slotIsSelected;
    public Inventory inventory;
    public GameObject dragItem;
    public int slotIndex;
    public float threshold = 100f;
    public itemsBase itemsBase;
    public void Start()
    {
        inventory = FindObjectOfType<Inventory>();
        dragItem = GameObject.FindGameObjectWithTag("dragItem");
        inventory.dragItemHide();
        icon = transform.GetChild(0).GetChild(0).GetComponent<Image>();
        itemsBase = FindObjectOfType<itemsBase>();
    }
    public void Update()
    {
        if (inventory.inventory.active == true)
        {
            if (PlayerPrefs.GetInt("mobbile") == 1)
            {
                if (Input.touchCount > 0)
                {
                    Touch touch = Input.GetTouch(0);
                    Vector2 fingerPos = touch.position;
                    bool isInArea = fingerPos.x >= transform.position.x - 70 && fingerPos.x <= transform.position.x + 70 &&
                    fingerPos.y >= transform.position.y - 70 && fingerPos.y <= transform.position.y + 70;
                    if (isInArea && !slotIsSelected)
                    {
                        slotIsSelected = true;
                    }
                    else if (!isInArea && slotIsSelected)
                    {
                        slotIsSelected = false;
                    }
                }
            }
            else
            {
                bool isInArea = Input.mousePosition.y <= transform.position.y + 35 && Input.mousePosition.y >= transform.position.y - 35
                && Input.mousePosition.x <= transform.position.x + 35 && Input.mousePosition.x >= transform.position.x - 35;
                if (isInArea && !slotIsSelected)
                {
                    slotIsSelected = true;
                }
                else if (!isInArea && slotIsSelected)
                {
                    slotIsSelected = false;
                }
            }
        }
        if (inventory.isDraging == true)
        {
            dragItem.transform.position = Input.mousePosition;
        }
        if (count <= 1 | free == true)
        {
            countText.text = "".ToString();
        }
        else
        {
            countText.text = count.ToString();
        }
        if (count == 0)
        {
            free = true;
            ID = -1;
            nameItemRu = null;
            nameItemEn = null;
            nameItemFr = null;
            nameItemSp = null;
            icon.sprite = null;
            if(slotIndex == FindObjectOfType<Inventory>().nowSlot)
            {
                FindObjectOfType<Inventory>().itemName.text = "";
            }
        }
        else
        {
            free = false;
        }
        if (ID == -1 && slotIndex == inventory.nowSlot)
        {
            for (int i = 0; i < inventory.itemsHand.Length; i++)
            {
                inventory.itemsHand[i].SetActive(false);
            }
            FindObjectOfType<rifle>().updateWepon(-1);
        }
        if (free == false)
        {
            transform.GetChild(0).transform.GetChild(0).GetComponent<Image>().color = new Color32(255, 255, 255, 255);
        }
        else
        {
            transform.GetChild(0).transform.GetChild(0).GetComponent<Image>().color = new Color32(255, 255, 255, 50);
        }
        if (inventory.nowSlot != slotIndex)
        {
            transform.GetChild(0).GetComponent<Image>().color = new Color32(16, 89, 116, 255);
        }
        else
        {
            transform.GetChild(0).GetComponent<Image>().color = new Color32(4, 56, 75, 255);
        }
    }
    public void startDraggAndDropp()
    {
        dragItem.GetComponent<Image>().sprite = icon.sprite;
        PlayerPrefs.SetInt("count", count);
        PlayerPrefs.SetInt("ID", ID);
        dragItem.SetActive(true);
        count = 0;
        inventory.updateActiveSlot(inventory.startDragSlot.GetComponent<slot>().slotIndex);
    }
    public void finishDragAndDropp()
    {
        InventoryItem invItem = itemsBase.getItemWithID(PlayerPrefs.GetInt("ID"));
        nameItemRu = invItem.itemName;
        nameItemEn = invItem.itemNameEn;
        nameItemFr = invItem.itemNameFr;
        nameItemSp = invItem.itemNameSp;
        count = PlayerPrefs.GetInt("count");
        icon.sprite = invItem.icon;
        PlayerPrefs.DeleteKey("count");
        ID = PlayerPrefs.GetInt("ID");
        PlayerPrefs.DeleteKey("ID");
        dragItem.SetActive(false);
    }
}


