using UnityEngine;

public class audManager : MonoBehaviour
{
    public AudioSource[] music, sound;
    public void changeVolSound()
    {
        for(int i = 0; i < sound.Length; i++)
        {
            sound[i].volume = PlayerPrefs.GetFloat("soundVol");
        }
    }
    public void changeVolMusic()
    {
        for (int i = 0; i < music.Length; i++)
        {
            music[i].volume = PlayerPrefs.GetFloat("musicVol");
        }
    }
    public void Start()
    {
        changeVolMusic();
        changeVolSound();
    }
}
