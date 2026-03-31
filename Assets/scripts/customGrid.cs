using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class customGrid : MonoBehaviour
{
    int columns = 2;
    public int rows;
    public float cellWidth = 100f;
    public float cellHeight = 100f;
    public float spacingX;
    public float spacingY;
    void Start()
    {
        LayoutChildren();
    }

    void LayoutChildren()
    {
        float totalHeight = cellHeight * rows + spacingY * (rows - 1);
        float totalWidth = cellWidth * columns + spacingX * (columns - 1);
        Transform[] activeChildren = GetActiveChildren(transform);
        for (int i = 0; i < activeChildren.Length; i++)
        {
            int row = i / columns;
            int col = i % columns;
            float x = -totalWidth / 2 + col * (cellWidth + spacingX) + cellWidth / 2;
            float y = -totalHeight / 2 + row * (cellHeight + spacingY) + cellHeight / 2;
            RectTransform rt = activeChildren[i].GetComponent<RectTransform>();
            //print(i + " " + activeChildren.Length + " " + );
            if(i == activeChildren.Length - 1 && activeChildren.Length % 2 > 0)
            {
                rt.localPosition = new Vector2(0, y);
            }
            else
            {
                rt.localPosition = new Vector2(x, y);
            }
        }
    }
    Transform[] GetActiveChildren(Transform parent)
    {
        List<Transform> activeList = new List<Transform>();
        foreach (Transform child in parent)
        {
            if (child.gameObject.activeSelf)
            {
                activeList.Add(child);
            }
        }
        return activeList.ToArray();
    }
}
