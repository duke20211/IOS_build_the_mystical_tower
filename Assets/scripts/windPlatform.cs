using UnityEngine;

public class windPlatform : MonoBehaviour
{
    public float windSpeed = 15;
    public Vector3 windDirection = new Vector3(1, 0, 0);
    AudioSource audioSource;
    public void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("player"))
        {
            other.GetComponent<Rigidbody>().AddForce(windDirection.normalized * windSpeed, ForceMode.Force);
        }
    }
    public void Update()
    {
        float distance = Vector3.Distance(transform.position, FindObjectOfType<player>().transform.position);
        if(distance <= 12 && !audioSource.isPlaying)
        {
            audioSource.Play();
        }
        else if (audioSource.isPlaying && distance > 12)
        {
            audioSource.Stop();
        }
    }
    public void Start()
    {
        audioSource = GetComponent<AudioSource>();      
    }
}
