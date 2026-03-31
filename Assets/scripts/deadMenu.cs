using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class deadMenu : MonoBehaviour
{
    public GameObject deadMenuWindow;
    public GameObject winWindow;
    public Image pouseVinget;
    public AudioSource src;
    public AudioClip button;
    public void restart()
    {
        src.clip = button;
        src.Play();
        StartCoroutine(unactivePouseVinget());
    }
    public IEnumerator activePouseVinget(bool win)
    {
        FindObjectOfType<cmera>().enabled = false;
        pouseVinget.gameObject.SetActive(true);
        Color color = pouseVinget.color;
        if (!win)
        {
            deadMenuWindow.SetActive(true);
        }
        else
        {
            winWindow.SetActive(true);
            int scMinus = SceneManager.GetActiveScene().buildIndex - 1;
            int sc = SceneManager.GetActiveScene().buildIndex;
            PlayerPrefs.SetInt("level" + scMinus, 2);
            PlayerPrefs.SetInt("level" + sc, 1);
        }
        localizator[] localizators = FindObjectsOfType<localizator>();
        for (int i = 0; i < localizators.Length; i++)
        {
            localizators[i].changLang(PlayerPrefs.GetInt("LanguageIndex"));
        }
        while (color.a < 0.9f)
        {
            color.a += 3f * Time.deltaTime;
            pouseVinget.color = color;
            yield return null;
        }
    }
    public IEnumerator unactivePouseVinget()
    {
        bool nextLoc = winWindow.active;
        Color color = pouseVinget.color;
        deadMenuWindow.SetActive(false);
        winWindow.SetActive(false);
        while (color.a > 0)
        {
            color.a -= 3f * Time.deltaTime;
            pouseVinget.color = color;
            yield return null;
        }
        FindObjectOfType<cmera>().enabled = true;
        pouseVinget.gameObject.SetActive(false);
        if (nextLoc)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }
    public void startDead()
    {
        StartCoroutine(activePouseVinget(false));
        player player = FindObjectOfType<player>();
        player.transform.position = player.lastChecPoint;
        player.transform.position = player.lastChecPoint;
        player.transform.position = player.lastChecPoint; 
        player.health = 100;
        player.water = 100;
        player.eat = 100;
        player.healthSlider.value = player.health;
        player.waterSlider.value = player.water;
        player.eatSlider.value = player.eat;
    }
}
