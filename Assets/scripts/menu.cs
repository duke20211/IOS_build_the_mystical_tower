using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
[System.Serializable]
public class level
{
    public int sc;
    public string levelNumStrRu;
    public string levelNumStrEn;
    public string levelNumStrFr;
    public string levelNumStrSp;
    public string levelNameRu;
    public string levelNameEn;
    public string levelNameFr;
    public string levelNameSp;
    public int levelState;
    public string levelInfoRu;
    public string levelInfoEn;
    public string levelInfoFr;
    public string levelInfoSp;
    public GameObject[] road;
    public int num;
    public bool inDevName;
    public bool inDevLoc;
}
[System.Serializable]
public class control
{
    public string headRu, headEn, headFr, headSp;
    public string[] controlsRu, controlsEn, controlsFr, controlsSp;
    public bool dev;
}
[System.Serializable]
public class vercionHistory
{
    public string nameRu, nameEn, nameFr, nameSp;
    public string dateRu, dateEn, dateFr, dateSp;
    public string[] changesRu, changesEn, changesFr, changesSp;
}
public class menu : MonoBehaviour
{
    public string[] versionHistoryRu, versionHistoryEn, versionHistoryFr, versionHistorySp;
    public string[] controlsDevRu, controlsDevEn, controlsDevFr, controlsDevSp;
    public string[] controlsRu, controlsEn, controlsFr, controlsSp;
    public vercionHistory[] versHistory;
    public Text vercionVistoryText;
    public RectTransform contenVercionHistory;
    public RectTransform contentControls;
    public control[] controlScripts;
    public GameObject controlsWindow;
    public Text controlText;
    public RectTransform contentRectTransform;
    public Text adviceHeadText;
    public string[] advicesHeadTextRu, advicesHeadTextEn, advicesHeadTextFr, advicesHeadTextSp;
    Coroutine loadingCorut;
    bool cancelLoading;
    public Text loadingText;
    public string[] advicesRu, advicesEn, advicesFr, advicesSp;
    public Text adviceText;
    private bool loadStarted = false;
    AsyncOperation asyncScene;
    public GameObject loading;
    public Text progressText;
    public Slider progressSlider;
    public GameObject clearPlayerPrefsButton;
    public AudioClip[] menuMusics;
    public AudioClip molnia, button;
    public AudioSource menuSound;
    public Image vingetIng;
    public AudioSource aud;
    public GameObject[] levelsObg;
    public level[] levels;
    public GameObject mainMenu;
    public GameObject levelsMenu;
    public GameObject setingsMenu;
    public GameObject shopMenu;
    public GameObject versionHistory;
    public Text levelInfoText;
    public Text levelNumText;
    public Text playText;
    public string defoltLevelNum;
    public string defoltLevelInfoRu;
    public string defoltLevelInfoEn;
    public string defoltLevelInfoFr;
    public string defoltLevelInfoSp;
    public string defoltPlayTextRu;
    public string defoltPlayTextEn;
    public string defoltPlayTextFr;
    public string defoltPlayTextSp;
    public int nowLevelNum;
    public void levelsButton()
    {
        aud.clip = button;
        aud.Play();
        StartCoroutine(vinget(2));
    }
    public void setingsButton()
    {
        aud.clip = button;
        aud.Play();
        StartCoroutine(vinget(3));
    }
    public void controls()
    {
        StartCoroutine(vinget(6));
    }
    public void shopButton()
    {
        aud.clip = button;
        aud.Play();
        StartCoroutine(vinget(4));
    }
    public void mainMenuButton()
    {
        aud.clip = button;
        aud.Play();
        StartCoroutine(vinget(1));
    }
    public void selectLevel(int levelNum)
    {
        aud.clip = button;
        aud.Play();
        nowLevelNum = levels[levelNum - 1].num;
        level nowLevel = levels[levelNum - 1];
        int langIndex = PlayerPrefs.GetInt("LanguageIndex");
        switch (langIndex)
        {
            case 0:
                if(nowLevel.num - 1 > -1)
                {
                    if (levels[nowLevel.num - 1].levelState > 0 && !nowLevel.inDevName)
                    {
                        levelInfoText.text = nowLevel.levelInfoRu;
                        UpdateContentSize(contentRectTransform, levelInfoText);
                        levelNumText.text = nowLevel.levelNumStrRu + "\n" + nowLevel.levelNameRu;
                    }
                    else
                    {
                        levelInfoText.text = "Разблокируйте преведыдущую локацию чтобы увидеть его название и описание!";
                        UpdateContentSize(contentRectTransform, levelInfoText);
                        levelNumText.text = nowLevel.levelNumStrRu + "\n";
                    }
                }
                else
                {
                    if (nowLevel.levelState > 0 && !nowLevel.inDevName)
                    {
                        levelInfoText.text = nowLevel.levelInfoRu;
                        UpdateContentSize(contentRectTransform, levelInfoText);
                        levelNumText.text = nowLevel.levelNumStrRu + "\n" + nowLevel.levelNameRu;
                    }
                    else
                    {
                        levelInfoText.text = "Разблокируйте преведыдущую локацию чтобы увидеть его название и описание!";
                        UpdateContentSize(contentRectTransform, levelInfoText);
                        levelNumText.text = nowLevel.levelNumStrRu + "\n";
                    }
                }
                switch (nowLevel.levelState)
                {
                    case 0:
                        playText.text = "Заблокировано";
                        break;
                    case 1:
                        playText.text = "Играть";
                        break;
                    case 2:
                        playText.text = "Перезапустить";
                        break;
                }
                if (nowLevel.inDevLoc)
                {
                    playText.text = "Локация в разработке";
                }
                break;
            case 1:
                if (nowLevel.num - 1 > -1)
                {
                    if (levels[nowLevel.num - 1].levelState > 0 && !nowLevel.inDevName)
                    {
                        levelInfoText.text = nowLevel.levelInfoEn;
                        UpdateContentSize(contentRectTransform, levelInfoText);
                        levelNumText.text = nowLevel.levelNumStrEn + "\n" + nowLevel.levelNameEn;
                    }
                    else
                    {
                        levelInfoText.text = "Unlock the previous location to see its name and description!";
                        UpdateContentSize(contentRectTransform, levelInfoText);
                        levelNumText.text = nowLevel.levelNumStrEn + "\n";
                    }
                }
                else
                {
                    if (nowLevel.levelState > 0 && !nowLevel.inDevName)
                    {
                        levelInfoText.text = nowLevel.levelInfoEn;
                        UpdateContentSize(contentRectTransform, levelInfoText);
                        levelNumText.text = nowLevel.levelNumStrEn + "\n" + nowLevel.levelNameEn;
                    }
                    else
                    {
                        levelInfoText.text = "Unlock the previous location to see its name and description!";
                        UpdateContentSize(contentRectTransform, levelInfoText);
                        levelNumText.text = nowLevel.levelNumStrEn + "\n";
                    }
                }   
                switch (nowLevel.levelState)
                {
                    case 0:
                        playText.text = "Locked";
                        break;
                    case 1:
                        playText.text = "Play";
                        break;
                    case 2:
                        playText.text = "Restart";
                        break;
                }
                if (nowLevel.inDevLoc)
                {
                    playText.text = "Location in development";
                }
                break;
            case 2:
                if (nowLevel.num - 1 > -1)
                {
                    if (levels[nowLevel.num - 1].levelState > 0 && !nowLevel.inDevName)
                    {
                        levelInfoText.text = nowLevel.levelInfoFr;
                        UpdateContentSize(contentRectTransform, levelInfoText);
                        levelNumText.text = nowLevel.levelNumStrFr + "\n" + nowLevel.levelNameFr;
                    }
                    else
                    {
                        levelInfoText.text = "Débloquez l’emplacement précédent pour voir son nom et sa description!";
                        UpdateContentSize(contentRectTransform, levelInfoText);
                        levelNumText.text = nowLevel.levelNumStrFr + "\n";
                    }
                }
                else
                {
                    if (nowLevel.levelState > 0 && !nowLevel.inDevName)
                    {
                        levelInfoText.text = nowLevel.levelInfoFr;
                        UpdateContentSize(contentRectTransform, levelInfoText);
                        levelNumText.text = nowLevel.levelNumStrFr + "\n" + nowLevel.levelNameFr;
                    }
                    else
                    {
                        levelInfoText.text = "Débloquez l’emplacement précédent pour voir son nom et sa description!";
                        UpdateContentSize(contentRectTransform, levelInfoText);
                        levelNumText.text = nowLevel.levelNumStrFr + "\n";
                    }
                }
                switch (nowLevel.levelState)
                {
                    case 0:
                        playText.text = "Verrouillé";
                        break;
                    case 1:
                        playText.text = "Jouer";
                        break;
                    case 2:
                        playText.text = "Redémarrer";
                        break;
                }
                if (nowLevel.inDevLoc)
                {
                    playText.text = "Lieu en cours de développement";
                }
                break;
            case 3:
                if (nowLevel.num - 1 > -1)
                {
                    if (levels[nowLevel.num - 1].levelState > 0 && !nowLevel.inDevName)
                    {
                        levelInfoText.text = nowLevel.levelInfoSp;
                        UpdateContentSize(contentRectTransform, levelInfoText);
                        levelNumText.text = nowLevel.levelNumStrSp + "\n" + nowLevel.levelNameSp;
                    }
                    else
                    {
                        levelInfoText.text = "¡Desbloquea la ubicación anterior para ver su nombre y descripción!";
                        UpdateContentSize(contentRectTransform, levelInfoText);
                        levelNumText.text = nowLevel.levelNumStrSp + "\n";
                    }
                }
                else
                {
                    if (nowLevel.levelState > 0 && !nowLevel.inDevName)
                    {
                        levelInfoText.text = nowLevel.levelInfoSp;
                        UpdateContentSize(contentRectTransform, levelInfoText);
                        levelNumText.text = nowLevel.levelNumStrSp + "\n" + nowLevel.levelNameSp;
                    }
                    else
                    {
                        levelInfoText.text = "¡Desbloquea la ubicación anterior para ver su nombre y descripción!";
                        UpdateContentSize(contentRectTransform, levelInfoText);
                        levelNumText.text = nowLevel.levelNumStrSp + "\n";
                    }
                }
                switch (nowLevel.levelState)
                {
                    case 0:
                        playText.text = "Bloqueado";
                        break;
                    case 1:
                        playText.text = "Jugar";
                        break;
                    case 2:
                        playText.text = "Reiniciar";
                        break;
                }
                if (nowLevel.inDevLoc)
                {
                    playText.text = "Ubicación en desarrollo";
                }
                break;
        }
    }
    public void exit()
    {
        aud.clip = button;
        aud.Play();
        if(Input.GetKey(KeyCode.D) && Input.GetKey(KeyCode.E) && Input.GetKey(KeyCode.V))
        {
            if(PlayerPrefs.GetInt("isCanDevelopMode") == 1)
            {
                PlayerPrefs.SetInt("isCanDevelopMode", 0);
                return;
            }
            else
            {
                PlayerPrefs.SetInt("isCanDevelopMode", 1);
                return;
            }   
        }
        StartCoroutine(exitVinget());
    }
    public void openURL(string URL)
    {
        aud.clip = button;
        aud.Play();
        Application.OpenURL(URL);
    }
    public IEnumerator makeRoads()
    {
        for(int i = PlayerPrefs.GetInt("road"); i < levels.Length; i++)
        {
            level nowLevel = levels[i + 1];
            if(nowLevel.levelState > 0)
            {
                PlayerPrefs.SetInt("road", i + 1);
                for (int u = 0; u < nowLevel.road.Length; u++)
                {
                    nowLevel.road[u].SetActive(true);
                    yield return new WaitForSeconds(0.15f);
                }
                levelsObg[i + 1].GetComponent<Image>().color = new Color32(0, 30, 41, 255);
            }
        }
    }
    public void Start()
    {
        defoltLevelNum = "The Mystical" + "\n" + "Tower";
        for (int i = 0; i < levels.Length; i++)
        {
            if(PlayerPrefs.HasKey("level" + levels[i].num))
            {
                levels[i].levelState = PlayerPrefs.GetInt("level" + levels[i].num);
            }
        }
        menuSound.clip = menuMusics[Random.Range(0, menuMusics.Length)];
        menuSound.Play();
        StartCoroutine(molniaTimer());
        setDefoltLevelInfo();
        if(PlayerPrefs.GetInt("developMode") == 1)
        {
            clearPlayerPrefsButton.SetActive(true);
        }
        else
        {
            clearPlayerPrefsButton.SetActive(false);
        }
    }
    public IEnumerator vinget(int imageIndex, bool isStopLoading = false)
    {
        vingetIng.gameObject.SetActive(true);
        Color color = vingetIng.color;
        while(color.a < 1)
        {
            color.a += 3f * Time.deltaTime;
            vingetIng.color = color;
            yield return null;
        }
        switch (imageIndex)
        {
            case 1:
                mainMenu.SetActive(true);
                levelsMenu.SetActive(false);
                setingsMenu.SetActive(false);
                shopMenu.SetActive(false);
                versionHistory.SetActive(false);
                loading.SetActive(false);
                controlsWindow.SetActive(false);
                if(PlayerPrefs.GetInt("developMode") == 1)
                {
                    clearPlayerPrefsButton.SetActive(true);
                }
                else
                {
                    clearPlayerPrefsButton.SetActive(false);
                }
                break;
            case 2:
                mainMenu.SetActive(false);
                levelsMenu.SetActive(true);
                setingsMenu.SetActive(false);
                shopMenu.SetActive(false);
                versionHistory.SetActive(false);
                loading.SetActive(false);
                controlsWindow.SetActive(false);
                setDefoltLevelInfo();
                for (int i = 0; i < PlayerPrefs.GetInt("road"); i++)
                {
                    level now = levels[i + 1];
                    now.levelState = 1;
                    levels[i].levelState = 2;
                    PlayerPrefs.SetInt("level" + levels[i].num, 2);
                    PlayerPrefs.SetInt("level" + now.num, 1);
                    for (int u = 0; u < now.road.Length; u++)
                    {
                        now.road[u].SetActive(true);
                        levelsObg[u].GetComponent<Image>().color = new Color32(0, 30, 41, 255);
                    }
                }
                break;
            case 3:
                mainMenu.SetActive(false);
                levelsMenu.SetActive(false);
                setingsMenu.SetActive(true);
                shopMenu.SetActive(false);
                versionHistory.SetActive(false);
                loading.SetActive(false);
                controlsWindow.SetActive(false);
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
            case 4:
                mainMenu.SetActive(false);
                levelsMenu.SetActive(false);
                setingsMenu.SetActive(false);
                shopMenu.SetActive(true);
                versionHistory.SetActive(false);
                loading.SetActive(false);
                controlsWindow.SetActive(false);
                break;
            case 5:
                mainMenu.SetActive(false);
                levelsMenu.SetActive(false);
                setingsMenu.SetActive(false);
                shopMenu.SetActive(false);
                versionHistory.SetActive(true);
                loading.SetActive(false);
                controlsWindow.SetActive(false);
                vercionVistoryText.text = "";
                UpdateContentSize(contenVercionHistory, vercionVistoryText, false);
                switch (PlayerPrefs.GetInt("LanguageIndex"))
                {
                    case 0:
                        for(int i = 0; i < versionHistoryRu.Length; i++)
                        {
                            if(i == versionHistoryRu.Length - 1)
                            {
                                vercionVistoryText.text += versionHistoryRu[i];
                            }
                            else
                            {
                                vercionVistoryText.text += versionHistoryRu[i] + "\n";
                            } 
                        }
                        break;
                    case 1:
                        for (int i = 0; i < versionHistoryEn.Length; i++)
                        {
                            if (i == versionHistoryEn.Length - 1)
                            {
                                vercionVistoryText.text += versionHistoryEn[i];
                            }
                            else
                            {
                                vercionVistoryText.text += versionHistoryEn[i] + "\n";
                            }
                        }
                        break;
                    case 2:
                        for (int i = 0; i < versionHistoryFr.Length; i++)
                        {
                            if (i == versionHistoryFr.Length - 1)
                            {
                                vercionVistoryText.text += versionHistoryFr[i];
                            }
                            else
                            {
                                vercionVistoryText.text += versionHistoryFr[i] + "\n";
                            }
                        }
                        break;
                    case 3:
                        for (int i = 0; i < versionHistorySp.Length; i++)
                        {
                            if (i == versionHistorySp.Length - 1)
                            {
                                vercionVistoryText.text += versionHistorySp[i];
                            }
                            else
                            {
                                vercionVistoryText.text += versionHistorySp[i] + "\n";
                            }
                        }
                        break;
                }
                UpdateContentSize(contenVercionHistory, vercionVistoryText, false);
                break;
            case 6:
                mainMenu.SetActive(false);
                levelsMenu.SetActive(false);
                setingsMenu.SetActive(false);
                shopMenu.SetActive(false);
                versionHistory.SetActive(false);
                loading.SetActive(false);
                controlsWindow.SetActive(true);
                controlText.text = "";
                UpdateContentSize(contentControls, controlText);
                if (PlayerPrefs.GetInt("developMode") == 1)
                {
                    switch (PlayerPrefs.GetInt("LanguageIndex"))
                    {
                        case 0:
                            for (int i = 0; i < controlsDevRu.Length; i++)
                            {
                                if (i == controlsDevRu.Length - 1)
                                {
                                    controlText.text += controlsDevRu[i];
                                }
                                else
                                {
                                    controlText.text += controlsDevRu[i] + "\n";
                                }
                            }
                            break;
                        case 1:
                            for (int i = 0; i < controlsDevEn.Length; i++)
                            {
                                if (i == controlsDevEn.Length - 1)
                                {
                                    controlText.text += controlsDevEn[i];
                                }
                                else
                                {
                                    controlText.text += controlsDevEn[i] + "\n";
                                }
                            }
                            break;
                        case 2:
                            for (int i = 0; i < controlsDevFr.Length; i++)
                            {
                                if (i == controlsDevFr.Length - 1)
                                {
                                    controlText.text += controlsDevFr[i];
                                }
                                else
                                {
                                    controlText.text += controlsDevFr[i] + "\n";
                                }
                            }
                            break;
                        case 3:
                            for (int i = 0; i < controlsDevSp.Length; i++)
                            {
                                if (i == controlsDevSp.Length - 1)
                                {
                                    controlText.text += controlsDevSp[i];
                                }
                                else
                                {
                                    controlText.text += controlsDevSp[i] + "\n";
                                }
                            }
                            break;
                    }
                }
                else
                {
                    switch (PlayerPrefs.GetInt("LanguageIndex"))
                    {
                        case 0:
                            for (int i = 0; i < controlsRu.Length; i++)
                            {
                                if (i == controlsRu.Length - 1)
                                {
                                    controlText.text += controlsRu[i];
                                }
                                else
                                {
                                    controlText.text += controlsRu[i] + "\n";
                                }
                            }
                            break;
                        case 1:
                            for (int i = 0; i < controlsEn.Length; i++)
                            {
                                if (i == controlsEn.Length - 1)
                                {
                                    controlText.text += controlsEn[i];
                                }
                                else
                                {
                                    controlText.text += controlsEn[i] + "\n";
                                }
                            }
                            break;
                        case 2:
                            for (int i = 0; i < controlsFr.Length; i++)
                            {
                                if (i == controlsFr.Length - 1)
                                {
                                    controlText.text += controlsFr[i];
                                }
                                else
                                {
                                    controlText.text += controlsFr[i] + "\n";
                                }
                            }
                            break;
                        case 3:
                            for (int i = 0; i < controlsSp.Length; i++)
                            {
                                if (i == controlsSp.Length - 1)
                                {
                                    controlText.text += controlsSp[i];
                                }
                                else
                                {
                                    controlText.text += controlsSp[i] + "\n";
                                }
                            }
                            break;
                    }
                }
                UpdateContentSize(contentControls, controlText);
                break;
        }
        while (color.a > 0)
        {
            color.a -= 3f * Time.deltaTime;
            vingetIng.color = color;
            yield return null;
        }
        localizator[] localizators = FindObjectsOfType<localizator>();
        for (int i = 0; i < localizators.Length; i++)
        {
            localizators[i].changLang(PlayerPrefs.GetInt("LanguageIndex"));
        }
        color.a = 0;
        vingetIng.color = color;
        vingetIng.gameObject.SetActive(false);
        if(imageIndex == 2)
        {
            StartCoroutine(makeRoads());
        }
    }
    public void playButton()
    {
        if(levelInfoText.text == defoltLevelInfoRu || levelInfoText.text == defoltLevelInfoEn || levelInfoText.text == defoltLevelInfoFr || levelInfoText.text == defoltLevelInfoSp)
        {
            selectLevel(PlayerPrefs.GetInt("road") + 1);
            aud.clip = button;
            aud.Play();
        }
        else
        {
            if (levels[nowLevelNum].levelState > 0 && levels[nowLevelNum].inDevLoc == false)
            {
                StartCoroutine(toLocationVinget(levels[nowLevelNum].sc));
                aud.clip = button;
                aud.Play();
            }
        }
    }
    public void versionHistoryButton()
    {
        aud.clip = button;
        aud.Play();
        StartCoroutine(vinget(5));
    }
    public IEnumerator molniaTimer()
    {
        while (true)
        {
            aud.clip = molnia;
            aud.Play();
            yield return new WaitForSeconds(Random.Range(20, 31));
        }
    }
    public void Update()
    {
        if (!menuSound.isPlaying)
        {
            menuSound.clip = menuMusics[Random.Range(0, menuMusics.Length)];
            menuSound.Play();
        }
    }
    public IEnumerator exitVinget()
    {
        vingetIng.gameObject.SetActive(true);
        Color color = vingetIng.color;
        while (color.a < 1)
        {
            color.a += 3f * Time.deltaTime;
            vingetIng.color = color;
            yield return null;
        }
        Application.Quit();
    }
    public IEnumerator toLocationVinget(int sc)
    {
        vingetIng.gameObject.SetActive(true);
        Color color = vingetIng.color;
        while (color.a < 1)
        {
            color.a += 3f * Time.deltaTime;
            vingetIng.color = color;
            yield return null;
        }
        loading.SetActive(true);
        int langIndex = PlayerPrefs.GetInt("LanguageIndex");
        int adviceIndexRu = Random.Range(0, advicesRu.Length);
        while(adviceIndexRu == PlayerPrefs.GetInt("adviceIndexRu"))
        {
            adviceIndexRu = Random.Range(0, advicesRu.Length);
        }
        PlayerPrefs.SetInt("lastAdviceIndexRu", adviceIndexRu);
        int adviceHeadIndex = Random.Range(0, advicesHeadTextRu.Length);
        while (adviceHeadIndex == PlayerPrefs.GetInt("adviceHeadIndex"))
        {
            adviceHeadIndex = Random.Range(0, advicesHeadTextRu.Length);
        }
        PlayerPrefs.SetInt("adviceHeadIndex", adviceHeadIndex);
        switch (langIndex)
        {
            case 0:
                adviceText.text = advicesRu[adviceIndexRu];
                string[] partsRu = levels[sc - 1].levelNumStrRu.Split(" ");
                loadingText.text = "Загрузка локации " + partsRu[1] + "\n" + levels[sc - 1].levelNameRu;
                adviceHeadText.text = advicesHeadTextRu[adviceHeadIndex];
                break;
            case 1:
                adviceText.text = advicesEn[adviceIndexRu];
                string[] partsEn = levels[sc - 1].levelNumStrEn.Split(" ");
                loadingText.text = "Loading location " + partsEn[1] + "\n" + levels[sc - 1].levelNameEn;
                adviceHeadText.text = advicesHeadTextEn[adviceHeadIndex];
                break;
            case 2:
                adviceText.text = advicesFr[adviceIndexRu];
                string[] partsFr = levels[sc - 1].levelNumStrFr.Split(" ");
                loadingText.text = "Chargement de la zone " + partsFr[1] + "\n" + levels[sc - 1].levelNameFr;
                adviceHeadText.text = advicesHeadTextFr[adviceHeadIndex];
                break;
            case 3:
                adviceText.text = advicesSp[adviceIndexRu];
                string[] partsSp = levels[sc - 1].levelNumStrSp.Split(" ");
                loadingText.text = "Cargando la ubicación " + partsSp[1] + "\n" + levels[sc - 1].levelNameSp;
                adviceHeadText.text = advicesHeadTextSp[adviceHeadIndex];
                break;
        }
        while (color.a > 0)
        {
            color.a -= 3f * Time.deltaTime;
            vingetIng.color = color;
            yield return null;
        }
        vingetIng.gameObject.SetActive(false);
        cancelLoading = false;
        loadingCorut = StartCoroutine(loadAsync(sc));
    }
    public IEnumerator loadScene()
    {
        asyncScene.allowSceneActivation = true;
        Color color = vingetIng.color;
        while (color.a < 1)
        {
            color.a += 3f * Time.deltaTime;
            vingetIng.color = color;
            yield return null;
        }
    }
    public void setDefoltLevelInfo()
    {
        int langIndex = PlayerPrefs.GetInt("LanguageIndex");
        levelNumText.text = defoltLevelNum;
        switch (langIndex)
        {
            case 0:
                levelInfoText.text = defoltLevelInfoRu;
                playText.text = defoltPlayTextRu;
                break;
            case 1:
                levelInfoText.text = defoltLevelInfoEn;
                playText.text = defoltPlayTextEn;
                break;
            case 2:
                levelInfoText.text = defoltLevelInfoFr;
                playText.text = defoltPlayTextFr;
                break;
            case 3:
                levelInfoText.text = defoltLevelInfoSp;
                playText.text = defoltPlayTextSp;
                break;
        }
        UpdateContentSize(contentRectTransform, levelInfoText);
    }
    public void clearPlayerPrefs()
    {
        aud.clip = button;
        aud.Play();
        PlayerPrefs.DeleteAll();
        clearPlayerPrefsButton.SetActive(false);
    }
    public void stopLoading()
    {
        cancelLoading = true;
        if (loadingCorut != null)
        {
            StopCoroutine(loadingCorut);
        }
        SceneManager.LoadScene(0);
    }
    public IEnumerator loadAsync(int index)
    {
        asyncScene = SceneManager.LoadSceneAsync(index);
        asyncScene.allowSceneActivation = false;
        while (!asyncScene.isDone)
        {
            progressSlider.value = asyncScene.progress;
            progressText.text = Mathf.RoundToInt(asyncScene.progress * 100) + "%";
            if (cancelLoading)
            {
                yield break;
            }
            if (asyncScene.progress >= 0.9f)
            {
                yield return StartCoroutine(loadScene());
            }
            yield return null;
        }
    }
    void UpdateContentSize(RectTransform rec, Text text, bool up = true)
    {
        Canvas.ForceUpdateCanvases();
        float preferredHeight = text.preferredHeight;
        rec.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, preferredHeight);
        if (up)
        {
            StartCoroutine(scrolUp(rec));
        }
        else
        {
            StartCoroutine(scrolDown(rec));
        }
    }
    IEnumerator scrolUp(RectTransform rec)
    {
        yield return new WaitForEndOfFrame();
        ScrollRect scrollRect = rec.transform.parent.GetComponentInParent<ScrollRect>();
        if (scrollRect != null)
        {
            Scrollbar scrollbar = scrollRect.verticalScrollbar;
            if (scrollbar != null)
            {
                scrollbar.value = 1f;
            }
        }
    }
    IEnumerator scrolDown(RectTransform rec)
    {
        yield return new WaitForEndOfFrame();
        ScrollRect scrollRect = rec.transform.parent.GetComponentInParent<ScrollRect>();
        if (scrollRect != null)
        {
            Scrollbar scrollbar = scrollRect.verticalScrollbar;
            if (scrollbar != null)
            {
                scrollbar.value = 0f;
            }
        }
    }
    void Awake()
    {
        versionHistoryRu = new string[versHistory.Length];
        versionHistoryEn = new string[versHistory.Length];
        versionHistoryFr = new string[versHistory.Length];
        versionHistorySp = new string[versHistory.Length];
        for (int i = 0; i < versHistory.Length; i++)
        {
            versionHistoryRu[i] += versHistory[i].nameRu + "\n" + versHistory[i].dateRu + "\n" + "Изменения:" + "\n";
            versionHistoryEn[i] += versHistory[i].nameEn + "\n" + versHistory[i].dateEn + "\n" + "Изменения:" + "\n";
            versionHistoryFr[i] += versHistory[i].nameFr + "\n" + versHistory[i].dateFr + "\n" + "Изменения:" + "\n";
            versionHistorySp[i] += versHistory[i].nameSp + "\n" + versHistory[i].dateSp + "\n" + "Изменения:" + "\n";
            for (int u = 0; u < versHistory[i].changesRu.Length; u++)
            {
                if (i == versHistory.Length - 1 && u == versHistory[i].changesRu.Length - 1)
                {
                    versionHistoryRu[i] += u + 1 + ". " + versHistory[i].changesRu[u];
                    versionHistoryEn[i] += u + 1 + ". " + versHistory[i].changesEn[u];
                    versionHistoryFr[i] += u + 1 + ". " + versHistory[i].changesFr[u];
                    versionHistorySp[i] += u + 1 + ". " + versHistory[i].changesSp[u];
                }
                else
                {
                    versionHistoryRu[i] += u + 1 + ". " + versHistory[i].changesRu[u] + "\n";
                    versionHistoryEn[i] += u + 1 + ". " + versHistory[i].changesEn[u] + "\n";
                    versionHistoryFr[i] += u + 1 + ". " + versHistory[i].changesFr[u] + "\n";
                    versionHistorySp[i] += u + 1 + ". " + versHistory[i].changesSp[u] + "\n";
                }
            }
        }
        controlsDevRu = new string[controlScripts.Length];
        controlsDevEn = new string[controlScripts.Length];
        controlsDevFr = new string[controlScripts.Length];
        controlsDevSp = new string[controlScripts.Length];
        controlsRu = new string[controlScripts.Length];
        controlsEn = new string[controlScripts.Length];
        controlsFr = new string[controlScripts.Length];
        controlsSp = new string[controlScripts.Length];
        for (int i = 0; i < controlScripts.Length; i++)
        {
            if (controlScripts[i].dev == true)
            {
                controlsDevRu[i] += controlScripts[i].headRu + "\n";
                controlsDevEn[i] += controlScripts[i].headEn + "\n";
                controlsDevFr[i] += controlScripts[i].headFr + "\n";
                controlsDevSp[i] += controlScripts[i].headSp + "\n";
                for (int u = 0; u < controlScripts[i].controlsRu.Length; u++)
                {
                    if (i == controlScripts.Length - 1 && u == controlScripts[i].controlsRu.Length - 1)
                    {
                        controlsDevRu[i] += controlScripts[i].controlsRu[u];
                        controlsDevEn[i] += controlScripts[i].controlsEn[u];
                        controlsDevFr[i] += controlScripts[i].controlsFr[u];
                        controlsDevSp[i] += controlScripts[i].controlsSp[u];
                    }
                    else
                    {
                        controlsDevRu[i] += controlScripts[i].controlsRu[u] + "\n";
                        controlsDevEn[i] += controlScripts[i].controlsEn[u] + "\n";
                        controlsDevFr[i] += controlScripts[i].controlsFr[u] + "\n";
                        controlsDevSp[i] += controlScripts[i].controlsSp[u] + "\n";
                    }
                }
            }
            else
            {
                controlsDevRu[i] += controlScripts[i].headRu + "\n";
                controlsDevEn[i] += controlScripts[i].headEn + "\n";
                controlsDevFr[i] += controlScripts[i].headFr + "\n";
                controlsDevSp[i] += controlScripts[i].headSp + "\n";
                controlsRu[i] += controlScripts[i].headRu + "\n";
                controlsEn[i] += controlScripts[i].headEn + "\n";
                controlsFr[i] += controlScripts[i].headFr + "\n";
                controlsSp[i] += controlScripts[i].headSp + "\n";
                for (int u = 0; u < controlScripts[i].controlsRu.Length; u++)
                {
                    if (i == controlScripts.Length - 1 && u == controlScripts[i].controlsRu.Length - 1)
                    {
                        controlsDevRu[i] += controlScripts[i].controlsRu[u];
                        controlsDevEn[i] += controlScripts[i].controlsEn[u];
                        controlsDevFr[i] += controlScripts[i].controlsFr[u];
                        controlsDevSp[i] += controlScripts[i].controlsSp[u];
                        controlsRu[i] += controlScripts[i].controlsRu[u];
                        controlsEn[i] += controlScripts[i].controlsEn[u];
                        controlsFr[i] += controlScripts[i].controlsFr[u];
                        controlsSp[i] += controlScripts[i].controlsSp[u];
                    }
                    else
                    {
                        controlsDevRu[i] += controlScripts[i].controlsRu[u] + "\n";
                        controlsDevEn[i] += controlScripts[i].controlsEn[u] + "\n";
                        controlsDevFr[i] += controlScripts[i].controlsFr[u] + "\n";
                        controlsDevSp[i] += controlScripts[i].controlsSp[u] + "\n";
                        controlsRu[i] += controlScripts[i].controlsRu[u] + "\n";
                        controlsEn[i] += controlScripts[i].controlsEn[u] + "\n";
                        controlsFr[i] += controlScripts[i].controlsFr[u] + "\n";
                        controlsSp[i] += controlScripts[i].controlsSp[u] + "\n";
                    }
                }
            }
        }
    }
}
