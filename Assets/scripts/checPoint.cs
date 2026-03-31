using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class checPoint : MonoBehaviour
{
    public int isActive = 1;
    public int index;
    public int sc;
    public void Update()
    {
        if(isActive == 1)
        {
            gameObject.layer = 0;
        }
        else if(isActive == 2)
        {
            gameObject.layer = 3;
        }
    }
    void Start()
    {
        load();
    }
    public void save()
    {
        string key = "checPointIsActive" + index + "sc" + sc;
        PlayerPrefs.SetInt(key, isActive);
    }
    public void load()
    {
        string key = "checPointIsActive" + index + "sc" + sc;
        if (PlayerPrefs.HasKey(key))
        {
            isActive = PlayerPrefs.GetInt(key);
        }
        else
        {
            isActive = 1;
        }
    }
}
