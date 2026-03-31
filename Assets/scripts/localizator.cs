using UnityEngine;
using UnityEngine.UI;

public class localizator : MonoBehaviour
{
    public string ruText, enText, frText, spText;
    Text text;
    public void Start()
    {
        text = GetComponent<Text>();
        ruText = text.text;
        changLang(PlayerPrefs.GetInt("LanguageIndex"));
    }
    public void changLang(int langIndex)
    {
        if(text != null)
        {
            switch (langIndex)
            {
                case 0:
                    text.text = ruText;
                    break;
                case 1:
                    text.text = enText;
                    break;
                case 2:
                    text.text = frText;
                    break;
                case 3:
                    text.text = spText;
                    break;
            }
        }
    }
}
