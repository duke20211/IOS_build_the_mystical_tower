using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class setings : MonoBehaviour
{
    public GameObject devText;
    public AudioSource sounds;
    public AudioClip button;
    private Dictionary<string, string[]> qualityTranslations = new Dictionary<string, string[]>()
    {
        { "Very Low", new string[] { "Очень низкое", "Very Low", "Très bas", "Muy bajo" } },
        { "Low", new string[] { "Низкое", "Low", "Bas", "Bajo" } },
        { "Medium", new string[] { "Среднее", "Medium", "Moyen", "Medio" } },
        { "High", new string[] { "Высокое", "High", "Élevé", "Alto" } },
        { "Very High", new string[] { "Очень высокое", "Very High", "Très élevé", "Muy alto" } },
        { "Ultra", new string[] { "Ультра", "Ultra", "Ultra", "Ultra" } }
    };
    private int languageIndex;
    [SerializeField]
    public Resolution[] resolutions = new Resolution[]
    {
        new Resolution { width = 256, height = 144 },
        new Resolution { width = 426, height = 240 },
        new Resolution { width = 640, height = 360 },
        new Resolution { width = 854, height = 480 },
        new Resolution { width = 1280, height = 720 },
        new Resolution { width = 1920, height = 1080 },
        new Resolution { width = 2560, height = 1440 },
        new Resolution { width = 3840, height = 2160 }
    };
    public Text resulText, qLevelText, langText;
    public float sense;
    public float volumeMusic;
    public float volumeSound;
    [SerializeField] Slider sliderMusic, sliderSound, resulSlider, qLevelSlider;
    [SerializeField] public Toggle toggleMusic, toggleSound, toggleDevelopMode;
    [SerializeField] Slider mouseSlider;
    [SerializeField] Toggle fulScreenMode;
    public int ful;
    [SerializeField] Toggle mobbile_controll_toggle;
    [SerializeField] int mobbile, developMode;
    audManager audManager;
    public bool isLoading;
    public void ValueMusic()
    {
        sliderMusic.value = volumeMusic;
        PlayerPrefs.SetFloat("musicVol", volumeMusic);
        audManager.changeVolMusic();
        if (volumeMusic == 0)
        {
            toggleMusic.isOn = false;
        }
        else
        {
            toggleMusic.isOn = true;
        }
    }
    public void ToggleMusic()
    {
        sounds.clip = button;
        sounds.Play();
        if (toggleMusic.isOn == false)
        {
            sliderMusic.value = 0;
        }
        if (toggleMusic.isOn == true)
        {
            sliderMusic.value = 1;
        }
        ValueMusic();
    }
    public void SliderMusic()
    {
        volumeMusic = sliderMusic.value;
        ValueMusic();
    }
    public void ValueSound()
    {
        sliderSound.value = volumeSound;
        PlayerPrefs.SetFloat("soundVol", volumeSound);
        audManager.changeVolSound();
        if (volumeSound == 0)
        {
            toggleSound.isOn = false;
        }
        else
        {
            toggleSound.isOn = true;
        }
    }
    public void ToggleSound()
    {
        sounds.clip = button;
        sounds.Play();
        if (toggleSound.isOn == false)
        {
            sliderSound.value = 0;
        }
        if (toggleSound.isOn == true)
        {
            sliderSound.value = 1;
        }
        ValueSound();
    }
    public void SliderSound()
    {
        volumeSound = sliderSound.value;
        ValueSound();
    }
    public void load()
    {
        isLoading = true;
        if (PlayerPrefs.HasKey("toggleFul"))
        {
            ful = PlayerPrefs.GetInt("toggleFul");
        }
        else
        {
            ful = 1;
        }
        if (PlayerPrefs.HasKey("developMode"))
        {
            developMode = PlayerPrefs.GetInt("developMode");
        }
        if (PlayerPrefs.HasKey("mobbile"))
        {
            mobbile = PlayerPrefs.GetInt("mobbile");
        }
        else
        {
            #if UNITY_STANDALONE
                mobbile = 0;
            #endif
            #if UNITY_ANDROID
                mobbile = 1;
            #endif
            #if UNITY_IOS
                mobbile = 1;
            #endif
        }
        int savedResolutionIndex;
        if (PlayerPrefs.HasKey("resulSlider"))
        {
            savedResolutionIndex = PlayerPrefs.GetInt("resulSlider");
        }
        else
        {
            savedResolutionIndex = 5;
        }
        if (PlayerPrefs.HasKey("musicVol"))
        {
            volumeMusic = PlayerPrefs.GetFloat("musicVol");
        }
        else
        {
            volumeMusic = 0.5f;
        }
        if (PlayerPrefs.HasKey("soundVol"))
        {
            volumeSound = PlayerPrefs.GetFloat("soundVol");
        }
        else
        {
            volumeSound = 0.5f;
        }
        if (PlayerPrefs.HasKey("sense"))
        {
            sense = PlayerPrefs.GetFloat("sense");
        }
        else
        {
            sense = 1;
        }
        int savedQualityIndex;
        if (PlayerPrefs.HasKey("QlevelSlider"))
        {
            savedQualityIndex = PlayerPrefs.GetInt("QLevelSlider");
        }
        else
        {
            savedQualityIndex = 2;
        }
        if (PlayerPrefs.HasKey("LanguageIndex"))
        {
            languageIndex = PlayerPrefs.GetInt("LanguageIndex");
        }
        else
        {
            SystemLanguage language = Application.systemLanguage;
            if(language == SystemLanguage.English)
            {
                languageIndex = 1;
            }
            else if (language == SystemLanguage.French)
            {
                languageIndex = 2;
            }
            else if (language == SystemLanguage.Spanish)
            {
                languageIndex = 3;
            }
            else
            {
                languageIndex = 0;
            }
        }
        resulSlider.value = savedResolutionIndex;
        qLevelSlider.value = savedQualityIndex;
        mouseSlider.value = sense;
        sliderMusic.value = volumeMusic;
        sliderSound.value = volumeSound;
        if (ful == 0)
        {
            fulScreenMode.isOn = false;
        }
        else
        {
            fulScreenMode.isOn = true;
        }
        if (developMode == 0)
        {
            toggleDevelopMode.isOn = false;
        }
        else
        {
            toggleDevelopMode.isOn = true;
        }
        if (mobbile == 0)
        {
            mobbile_controll_toggle.isOn = false;
        }
        else
        {
            mobbile_controll_toggle.isOn = true;
        }
        isLoading = false;
        ValueMusic();
        ValueSound();
        ChangeLanguage(languageIndex);
    }
    public void toggleFulScreen()
    {
        if (!isLoading)
        {
            sounds.clip = button;
            sounds.Play();
            if (ful == 1)
            {
                Screen.fullScreen = false;
                ful = 0;
            }
            else
            {
                Screen.fullScreen = true;
                ful = 1;
            }
            PlayerPrefs.SetInt("toggleFul", ful);
        }
    }
    public void Mouse()
    {
        sense = mouseSlider.value;
        PlayerPrefs.SetFloat("sense", sense);
    }
    public void Start()
    {
        audManager = FindObjectOfType<audManager>();
        resulSlider.maxValue = resolutions.Length - 1;
        resulSlider.wholeNumbers = true;
        qLevelSlider.maxValue = QualitySettings.names.Length - 1;
        qLevelSlider.wholeNumbers = true;
        load();
    }
    public void MobbileToggle()
    {
        if (!isLoading)
        {
            sounds.clip = button;
            sounds.Play();
            if (mobbile == 1)
            {
                mobbile = 0;
                PlayerPrefs.SetInt("mobbile", 0);
            }
            else
            {
                mobbile = 1;
                PlayerPrefs.SetInt("mobbile", 1);
            }
        }
    }
    public void developTggle()
    {
        if (!isLoading)
        {
            sounds.clip = button;
            sounds.Play();
            if (developMode == 1)
            {
                developMode = 0;
                PlayerPrefs.SetInt("developMode", 0);
            }
            else
            {
                developMode = 1;
                PlayerPrefs.SetInt("developMode", 1);
            }
        }
    }
    public void OnResolutionChange()
    {
        int index = (int)resulSlider.value;
        SetResolution(index);
    }
    private void SetResolution(int index)
    {
        Resolution res = resolutions[index];
        Screen.SetResolution(res.width, res.height, FullScreenMode.FullScreenWindow);
        switch (languageIndex)
        {
            case 0:
                resulText.text = "Разрешение: " + res.width + "x" + res.height;
                break;
            case 1:
                resulText.text = "Resolution: " + res.width + "x" + res.height;
                break;
            case 2:
                resulText.text = "Résolution: " + res.width + "x" + res.height;
                break;
            case 3:
                resulText.text = "Resolución: " + res.width + "x" + res.height;
                break;
        }
        PlayerPrefs.SetInt("resulSlider", index);
    }
    public void OnQualityChange()
    {
        int index = (int)qLevelSlider.value;
        SetQuality(index);
    }

    private void SetQuality(int index)
    {
        QualitySettings.SetQualityLevel(index);

        string qualityName = QualitySettings.names[index];
        if (qualityTranslations.ContainsKey(qualityName))
        {
            qualityName = qualityTranslations[qualityName][languageIndex];
        }
        switch (languageIndex)
        {
            case 0:
                qLevelText.text = "Качество: " + qualityName;
                break;
            case 1:
                qLevelText.text = "Quality: " + qualityName;
                break;
            case 2:
                qLevelText.text = "Qualité: " + qualityName;
                break;
            case 3:
                qLevelText.text = "Calidad: " + qualityName;
                break;
        }
        PlayerPrefs.SetInt("QLevelSlider", index);
    }
    public void ChangeLanguage(int newLanguageIndex)
    {
        languageIndex = newLanguageIndex;
        switch (languageIndex)
        {
            case 0:
                langText.text = "Язык: " + "Русский";
                break;
            case 1:
                langText.text = "Language: " + "English";
                break;
            case 2:
                langText.text = "Langue: " + "Français";
                break;
            case 3:
                langText.text = "Idioma: " + "Español";
                break;
        }
        PlayerPrefs.SetInt("LanguageIndex", languageIndex);
        npc[] npcs = FindObjectsOfType<npc>();
        for(int i = 0; i < npcs.Length; i++)
        {
            npcs[i].setNpcInfo();
        }
        if (SceneManager.GetActiveScene().buildIndex != 0)
        {
            FindObjectOfType<player>().getMoney(0);
        }
        SetQuality((int)qLevelSlider.value);
        SetResolution((int)resulSlider.value);
        localizator[] localizators = FindObjectsOfType<localizator>();
        for (int i = 0; i < localizators.Length; i++)
        {
            localizators[i].changLang(languageIndex);
        }
        if (SceneManager.GetActiveScene().buildIndex != 0)
        {
            FindObjectOfType<Inventory>().updateActiveSlot(FindObjectOfType<Inventory>().nowSlot);
        }
    }
    public void playButtonSound()
    {
        sounds.clip = button;
        sounds.Play();
    }
}
