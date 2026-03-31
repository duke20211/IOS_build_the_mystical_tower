using UnityEngine;
using UnityEngine.UI;
using System.Collections;
public class Inventory : MonoBehaviour
{
    public GameObject[] slots;
    public Image[] frames;
    public GameObject[] itemsPrefabs;
    public Text itemName;
    public GameObject inventory;
    public int veight;
    public int nowSlot = 0;
    bool isDroping = false;
    public int nowPrioretyItem = -1;
    [SerializeField] public GameObject[] itemsHand;
    public bool isDraging = false;
    public slot startDragSlot;
    public slot endDragSlot;
    public GameObject cross;
    public GameObject hotbar;
    public itemsBase itemBase;
    public void dragItemHide()
    {
        int countReadySlots = 0;
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].GetComponent<slot>().dragItem != null)
            {
                countReadySlots++;
            }
        }
        if (countReadySlots >= slots.Length)
        {
            slots[0].GetComponent<slot>().dragItem.SetActive(false);
            inventory.SetActive(false);
        }
    }
    private void Update()
    {
        if (FindObjectOfType<pouse>().pouseMenu.active == true)
        {
            return;
        }
        GetItem();
        if (Input.GetKey(KeyCode.Q) && Input.GetKey(KeyCode.LeftControl))
        {
            if (inventory.active == false)
            {
                dropp(true, nowSlot);
            }
            else
            {
                for (int i = 0; i < slots.Length; i++)
                {
                    if (slots[i].GetComponent<slot>().slotIsSelected == true)
                    {
                        dropp(true, slots[i].GetComponent<slot>().slotIndex);
                        return;
                    }
                }
            }
        }
        else if (Input.GetKey(KeyCode.Q) && !isDroping)
        {
            if (inventory.active == false)
            {
                StartCoroutine(DropItemsContinuously(nowSlot));
            }
            else
            {
                for (int i = 0; i < slots.Length; i++)
                {
                    if (slots[i].GetComponent<slot>().slotIsSelected == true)
                    {
                        StartCoroutine(DropItemsContinuously(slots[i].GetComponent<slot>().slotIndex));
                        return;
                    }
                }
            }
        }
        else if (Input.GetKeyDown(KeyCode.Q))
        {
            if (inventory.active == false)
            {
                dropp(false, nowSlot);
            }
            else
            {
                for (int i = 0; i < slots.Length; i++)
                {
                    if (slots[i].GetComponent<slot>().slotIsSelected == true)
                    {
                        dropp(false, slots[i].GetComponent<slot>().slotIndex);
                        return;
                    }
                }
            }
        }
        else if (Input.GetKeyUp(KeyCode.Q))
        {
            if (inventory.active == false)
            {
                StopCoroutine(DropItemsContinuously(nowSlot));
            }
            else
            {
                for (int i = 0; i < slots.Length; i++)
                {
                    if (slots[i].GetComponent<slot>().slotIsSelected == true)
                    {
                        StopCoroutine(DropItemsContinuously(slots[i].GetComponent<slot>().slotIndex));
                        return;
                    }
                }
            }
            isDroping = false;
        }
        if (inventory.active == false)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                updateActiveSlot(0);
            }
            if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                updateActiveSlot(1);
            }
            if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                updateActiveSlot(2);
            }
            if (Input.GetKeyDown(KeyCode.Alpha4))
            {
                updateActiveSlot(3);
            }
            if (Input.GetKeyDown(KeyCode.Alpha5))
            {
                updateActiveSlot(4);
            }
            if (Input.GetKeyDown(KeyCode.Alpha6))
            {
                updateActiveSlot(5);
            }
            if (Input.GetKeyDown(KeyCode.Alpha7))
            {
                updateActiveSlot(6);
            }
        }
        else
        {
            for (int i = 0; i < frames.Length; i++)
            {
                frames[i].color = new Color32(16, 89, 116, 255);
            }
        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (inventory.active == true)
            {
                GetComponent<player>().enabled = true;
                GetComponentInChildren<cmera>().enabled = true;
                inventory.SetActive(false);
                itemName.gameObject.SetActive(true);
                if (transform.GetChild(11).GetComponent<cmera>().this_self == 1)
                {
                    cross.SetActive(true);
                }
                updateActiveSlot(nowSlot);
            }
        }
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (inventory.active == false)
            {
                GetComponent<player>().enabled = false;
                GetComponentInChildren<cmera>().enabled = false;
                inventory.SetActive(true);
                itemName.gameObject.SetActive(false);
                cross.SetActive(false);
                GetComponent<player>().anim.SetBool("walk", false);
                GetComponent<player>().anim.SetBool("run", false);
            }
        }
        if (Input.GetKeyDown(KeyCode.Mouse0) && inventory.active == true)
        {
            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i].GetComponent<slot>().slotIsSelected == true && slots[i].GetComponent<slot>().free == false)
                {
                    startDragSlot = slots[i].GetComponent<slot>();
                    startDragSlot.startDraggAndDropp();
                    isDraging = true;
                    updateActiveSlot(startDragSlot.GetComponent<slot>().slotIndex);
                    return;
                }
            }
        }
        else if (Input.GetKeyUp(KeyCode.Mouse0) && isDraging && inventory.active == true)
        {
            for (int i = 0; i < slots.Length; i++)
            {
                slot slot = slots[i].GetComponent<slot>();
                if (slot.slotIsSelected == true)
                {
                    if (slot.free)
                    {
                        endDragSlot = slots[i].GetComponent<slot>();
                        endDragSlot.finishDragAndDropp();
                        updateActiveSlot(endDragSlot.GetComponent<slot>().slotIndex);
                        startDragSlot = null;
                        endDragSlot = null;
                        return;
                    }
                }
                else if (i == slots.Length - 1 && endDragSlot == null)
                {
                    startDragSlot.finishDragAndDropp();
                    isDraging = false;
                    startDragSlot = null;
                }
            }
        }
    }
    private IEnumerator DropItemsContinuously(int slotID)
    {
        isDroping = true;
        while (Input.GetKey(KeyCode.Q))
        {
            dropp(false, slotID);
            yield return new WaitForSeconds(0.2f);
        }
        isDroping = false;
    }
    public void updateActiveSlot(int slotNum)
    {
        if (slotNum <= 6)
        {
            nowSlot = slotNum;
        }
        if ((slots[nowSlot].GetComponent<slot>().ID >= 0))
        {
            InventoryItem invItem = itemBase.getItemWithID(slots[nowSlot].GetComponent<slot>().ID);
            if (invItem.wepon)
            {
                GetComponent<rifle>().updateWepon(slots[nowSlot].GetComponent<slot>().ID);
            }
            else
            {
                GetComponent<rifle>().updateWepon(-1);
            }
        }
        else
        {
            GetComponent<rifle>().updateWepon(-1);
        }
        for (int i = 0; i < frames.Length; i++)
        {
            frames[i].color = new Color32(16, 89, 116, 255);
        }
        if (inventory.active == false)
        {
            frames[nowSlot].color = new Color32(4, 56, 75, 255);
        }
        if (slots[nowSlot].GetComponent<slot>().free == false)
        {
            switch (PlayerPrefs.GetInt("LanguageIndex"))
            {
                case 0:
                    itemName.text = slots[nowSlot].GetComponent<slot>().nameItemRu.ToString();
                    break;
                case 1:
                    itemName.text = slots[nowSlot].GetComponent<slot>().nameItemEn.ToString();
                    break;
                case 2:
                    itemName.text = slots[nowSlot].GetComponent<slot>().nameItemFr.ToString();
                    break;
                case 3:
                    itemName.text = slots[nowSlot].GetComponent<slot>().nameItemSp.ToString();
                    break;
            }
        }
        else
        {
            itemName.text = "".ToString();
        }
        for (int i = 0; i < itemsHand.Length; i++)
        {
            itemsHand[i].SetActive(false);
        }
        if (slots[nowSlot].GetComponent<slot>().free == false)
        {
            itemsHand[slots[nowSlot].GetComponent<slot>().ID].SetActive(true);
        }
        if (slots[nowSlot].GetComponent<slot>().free == true)
        {
            for (int i = 0; i < itemsHand.Length; i++)
            {
                itemsHand[i].SetActive(false);
            }
        }
    }
    public void Awake()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            slots[i].GetComponent<slot>().slotIndex = i;
        }
        itemBase = FindObjectOfType<itemsBase>();
        updateActiveSlot(0);
    }
    public void Start()
    {
        hotbar = GameObject.FindGameObjectWithTag("hotbar");
        cross = GameObject.FindGameObjectWithTag("cross");
    }
    public void dropp(bool ctrl, int slotID = -1, bool droppOutSlot = true, int itemID = -1, int itemCount = 0)
    {
        slot slot = slots[nowSlot].GetComponent<slot>();
        if (droppOutSlot)
        {
            slot = slots[slotID].GetComponent<slot>();
        }
        if (itemID == -1)
        {
            itemID = slot.ID;
        }
        if (slot.free == false)
        {
            if (ctrl == false && droppOutSlot)
            {
                Vector3 itemPos = (new Vector3(transform.position.x, transform.position.y + 1, transform.position.z)) + transform.forward * 1;
                item item = Instantiate(itemsPrefabs[itemID], itemPos, Quaternion.identity).GetComponentInChildren<item>();
                Rigidbody rb = item.gameObject.GetComponentInParent<Rigidbody>();
                rb.AddForce(transform.forward * 5, ForceMode.Impulse);
                slot.count -= 1;
                item.priorety = nowPrioretyItem;
                nowPrioretyItem--;
            }
            else
            {
                itemCount = slot.count;
                Vector3 itemPos = (new Vector3(transform.position.x, transform.position.y + 1, transform.position.z)) + transform.forward * 1;
                item item = Instantiate(itemsPrefabs[slot.ID], itemPos, Quaternion.identity).GetComponentInChildren<item>();
                Rigidbody rb = item.gameObject.GetComponentInParent<Rigidbody>();
                rb.AddForce(transform.forward * 5, ForceMode.Impulse);
                item.count = itemCount;
                if (droppOutSlot)
                {
                    slot.count = 0;
                }
                item.priorety = nowPrioretyItem;
                nowPrioretyItem--;
            }
        }
    }
    public void addItems(int count = 0, int ID = -1, item itemG = null)
    {
        if ((count > 0 && ID != -1) | itemG != null)
        {
            if (itemG != null && (count <= 0 | ID <= -1))
            {
                count = itemG.count;
                ID = itemG.inventoryItem.ID;
            }
            InventoryItem item = FindObjectOfType<itemsBase>().getItemWithID(ID);
            if (item != null)
            {
                if (item.maxStackSize > 1)
                {
                    for (int i = 0; i < slots.Length; i++)
                    {
                        slot slot = slots[i].GetComponent<slot>();
                        if (slot.free == false && slot.ID == ID)
                        {
                            if (slot.count + count <= item.maxStackSize)
                            {
                                slot.count += count;
                                if (itemG != null)
                                {
                                    itemG.count = 0;
                                }
                                return;
                            }
                            else if (slot.count + count > item.maxStackSize)
                            {
                                slot.count += item.maxStackSize - slot.count;
                                count -= item.maxStackSize - slot.count;
                                if (itemG != null)
                                {
                                    itemG.count -= item.maxStackSize - slot.count;
                                }
                            }
                        }
                    }
                }
                for (int i = 0; i < slots.Length; i++)
                {
                    slot slot = slots[i].GetComponent<slot>();
                    if (slot.free == true)
                    {
                        if (count <= item.maxStackSize)
                        {
                            slot.icon.sprite = item.icon;
                            slot.count += count;
                            slot.free = false;
                            slot.ID = ID;
                            slot.nameItemRu = item.itemName;
                            slot.nameItemEn = item.itemNameEn;
                            slot.nameItemFr = item.itemNameFr;
                            slot.nameItemSp = item.itemNameSp;
                            if (itemG != null)
                            {
                                itemG.count = 0;
                            }
                            updateActiveSlot(nowSlot);
                            return;
                        }
                        else if (count > item.maxStackSize)
                        {
                            slot.icon.sprite = item.icon;
                            slot.count += item.maxStackSize;
                            slot.free = false;
                            slot.ID = ID;
                            slot.nameItemRu = item.itemName;
                            slot.nameItemEn = item.itemNameEn;
                            slot.nameItemFr = item.itemNameFr;
                            slot.nameItemSp = item.itemNameSp;
                            count -= item.maxStackSize;
                            if (itemG != null)
                            {
                                itemG.count -= item.maxStackSize;
                            }
                            updateActiveSlot(nowSlot);
                        }
                    }
                }
                if (itemG == null)
                {
                    dropp(true, droppOutSlot: false, itemID: ID, itemCount: count);
                }
                else
                {
                    addItems(itemG: itemG);
                }
            }
        }
        else
        {
            return;
        }
    }
    public void GetItem()
    {
        cmera camera = GetComponentInChildren<cmera>();
        Vector3 origin = camera.one_self.transform.position;
        RaycastHit hit;
        Debug.DrawRay(origin, camera.transform.forward * 3, Color.red);
        if (Physics.Raycast(origin, camera.transform.forward, out hit, 3))
        {
            item[] items = FindObjectsOfType<item>();
            for (int i = 0; i < items.Length; i++)
            {
                items[i].itemInfoText.gameObject.SetActive(false);
            }
            if (hit.collider.CompareTag("item"))
            {
                item item = hit.collider.GetComponentInParent<item>();
                item.itemInfoText.gameObject.SetActive(true);
                cmera cam = GetComponentInChildren<cmera>();
                Vector3 rot = new Vector3(item.itemInfoText.transform.rotation.x, cam.transform.rotation.y + 180, item.itemInfoText.transform.rotation.z);
                item.itemInfoText.transform.LookAt(cam.transform);
                item.itemInfoText.transform.Rotate(0, 180, 0);
                if (Input.GetKeyDown(KeyCode.Mouse1))
                {
                    addItems(itemG: item);
                }
            }
        }
        else
        {
            item[] items = FindObjectsOfType<item>();
            for (int i = 0; i < items.Length; i++)
            {
                items[i].itemInfoText.gameObject.SetActive(false);
            }
        }
    }
}