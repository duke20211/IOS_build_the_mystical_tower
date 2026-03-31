using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Runtime.CompilerServices;

public class pouse : MonoBehaviour
{
    public GameObject loading;
    public Slider progressSlider;
    public Text progressText;
    AsyncOperation asyncScene;
    bool loadStarted;
    saveManeger saveManeger;
    cmera camera;
    public Image pouseVinget;
    public AudioClip button;
    public AudioSource src;
    public GameObject setingsMenu;
    public Image vinget;
    public GameObject pouseMenu;
    public IEnumerator loadScene()
    {
        asyncScene.allowSceneActivation = true;
        Color color = vinget.color;
        while (color.a < 1)
        {
            color.a += 3f * Time.deltaTime;
            vinget.color = color;
            yield return null;
        }
        loading.SetActive(false);
    }
    public void setings()
    {
        StartCoroutine(Vinget(2));
        src.clip = button;
        src.Play();
    }
    public void backToGame()
    {
        StartCoroutine(unactivePouseVinget());
        src.clip = button;
        src.Play();
    }
    public void toMenu()
    {
        saveManeger.save();
        StartCoroutine(VingetToMenu());
        src.clip = button;
        src.Play();
    }
    public void backToPouse()
    {
        StartCoroutine(Vinget(3));
        src.clip = button;
        src.Play();
    }
    public IEnumerator Vinget(int num)
    {
        Time.timeScale = 1;
        vinget.gameObject.SetActive(true);
        Color color = vinget.color;
        while(color.a < 1)
        {
            color.a += 3f * Time.deltaTime;
            vinget.color = color;
            yield return null;
        }
        switch (num)
        {
            case 2:
                pouseMenu.SetActive(false);
                setingsMenu.SetActive(true);
                if (PlayerPrefs.GetInt("isCanDevelopMode") == 1)
                {
                    FindObjectOfType<setings>().devText.SetActive(true);
                    FindObjectOfType<setings>().toggleDevelopMode.gameObject.SetActive(true);
                }
                else
                {
                    FindObjectOfType<setings>().devText.SetActive(false);
                    FindObjectOfType<setings>().toggleDevelopMode.gameObject.SetActive(false);
                }
                break;
            case 3:
                pouseMenu.SetActive(true);
                setingsMenu.SetActive(false);
                break;
        }
        localizator[] localizators = FindObjectsOfType<localizator>();
        for (int i = 0; i < localizators.Length; i++)
        {
            localizators[i].changLang(PlayerPrefs.GetInt("LanguageIndex"));
        }
        while (color.a > 0)
        {
            color.a -= 3f * Time.deltaTime;
            vinget.color = color;
            yield return null;
        }
        color.a = 0;
        vinget.color = color;
        vinget.gameObject.SetActive(false);
        Time.timeScale = 0;
    }
    public IEnumerator VingetToMenu()
    {
        Time.timeScale = 1;
        camera.enabled = true;
        vinget.gameObject.SetActive(true);
        Color color = vinget.color;
        while (color.a < 1)
        {
            color.a += 3f * Time.deltaTime;
            vinget.color = color;
            yield return null;
        }
        loading.SetActive(true);
        while (color.a > 0)
        {
            color.a -= 3f * Time.deltaTime;
            vinget.color = color;
            yield return null;
        }
        asyncScene = SceneManager.LoadSceneAsync(0);
        asyncScene.allowSceneActivation = false;
    }
    public IEnumerator activePouseVinget()
    {
        camera.enabled = false;
        pouseVinget.gameObject.SetActive(true);
        Color color = pouseVinget.color;
        pouseMenu.SetActive(true);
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
        Time.timeScale = 0;
    }
    public IEnumerator unactivePouseVinget()
    {
        Time.timeScale = 1;
        Color color = pouseVinget.color;
        pouseMenu.SetActive(false);
        while (color.a > 0)
        {
            color.a -= 3f * Time.deltaTime;
            pouseVinget.color = color;
            yield return null;
        }
        camera.enabled = true;
        pouseVinget.gameObject.SetActive(false);
    }
    public void Update()
    {
        if (asyncScene != null)
        {
            progressSlider.value = asyncScene.progress;
            progressText.text = Mathf.RoundToInt(asyncScene.progress * 100) + "%";

            if (asyncScene.progress >= 0.9f && !loadStarted)
            {
                loadStarted = true;
                StartCoroutine(loadScene());
            }
        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            esc();
        }
    }
    public void Start()
    {
        camera = FindObjectOfType<cmera>();
        saveManeger = FindObjectOfType<saveManeger>();
    }
    public void esc()
    {
        if (pouseMenu.active == true)
        {
            StartCoroutine(unactivePouseVinget());
        }
        else
        {
            if (FindObjectOfType<Inventory>().inventory.active == false)
            {
                npc[] npcs = FindObjectsOfType<npc>();
                int x = 0;
                for (int i = 0; i < npcs.Length; i++)
                {
                    if (npcs[i].dialogWindow.active == true)
                    {
                        x++;
                    }
                }
                if (x == 0)
                {
                    StartCoroutine(activePouseVinget());
                }
            }
        }
    }
}
