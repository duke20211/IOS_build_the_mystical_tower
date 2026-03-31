using UnityEngine;
public class InventoryItem : ScriptableObject
{
    public string itemName;
    public string itemNameEn;
    public string itemNameFr;
    public string itemNameSp;
    public Sprite icon;
    public bool isStackable;
    public int maxStackSize = 1;
    public int ID;
    public bool wepon;
    public bool eat;
    public float eatHillCount;
    public float waterHilCount;
    public float healthHilCount;
}