using UnityEngine;
public class itemsBase : MonoBehaviour
{
    public InventoryItem[] items;
    public InventoryItem getItemWithID(int itemID)
    {
        for (int i = 0; i < items.Length; i++)
        {
            InventoryItem item = items[i];
            if (item.ID == itemID)
            {
                return item;
            }
        }
        return null;
    }
}
