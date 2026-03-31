using UnityEngine;

public class lamp : MonoBehaviour
{
    private AudioSource audioSource;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        float distance = Vector3.Distance(transform.position, FindObjectOfType<player>().transform.position);
        if (distance <= 12 && !audioSource.isPlaying)
        {
            audioSource.Play();
        }
        else if (audioSource.isPlaying && distance > 12)
        {
            audioSource.Stop();
        }
    }
}
