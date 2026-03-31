using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class screamTrigger : MonoBehaviour
{
    public GameObject screamObg;
    public AudioClip[] screamSound;
    public AudioSource src;
    public void activeScreamerObg()
    {
        AudioClip clip = screamSound[Random.Range(0, 3)];
        src.clip = clip;
        src.Play();
        screamObg.SetActive(true);
        StartCoroutine(unActiveScreamObg());
    }
    public IEnumerator unActiveScreamObg()
    {
        yield return new WaitForSeconds(Random.Range(10, 21));
        screamObg.SetActive(false);
        src.Stop();
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("player"))
        {
            activeScreamerObg();
        }
    }
}
