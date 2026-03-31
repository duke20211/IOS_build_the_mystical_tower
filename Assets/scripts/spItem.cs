using UnityEngine;
using UnityEngine.SceneManagement;

public class spItem : MonoBehaviour
{
    public GameObject prefabItem;
    public int count = 1;
    public void Start()
    {
        string saveKey = "InventorySave_Scene_" + SceneManager.GetActiveScene().buildIndex;
        if (!PlayerPrefs.HasKey(saveKey))
        {
            item item = Instantiate(prefabItem, transform.position, transform.rotation).GetComponent<item>();
            item.count = count;
        }
    }
}
