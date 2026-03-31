using UnityEngine;
using UnityEngine.SceneManagement;
public class portal : MonoBehaviour
{
    public int scene;
    public Vector3 pos;
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("player"))
        {
            if (scene == -1)
            {
                other.transform.position = pos;
            }
            else
            {
                other.GetComponent<player>().save();
                FindObjectOfType<saveManeger>().save();
                string keyPosX = "X " + scene + " sc";
                string keyPosY = "Y " + scene + " sc";
                string keyPosZ = "Z " + scene + " sc";
                PlayerPrefs.SetFloat(keyPosX, pos.x);
                PlayerPrefs.SetFloat(keyPosY, pos.y);
                PlayerPrefs.SetFloat(keyPosZ, pos.z);
            }
        }
    }
}
