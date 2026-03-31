using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class timingPlatform : MonoBehaviour
{
    public float stayTime = 1;
    public float notStayTime = 2;
    public bool playerTriger;
    Transform startTransform;
    Slider timeSlider;
    Transform camera;
    public Color[] notStayColors;
    public Color[] propadColors;
    public void OnCollisionEnter(Collision collision)
    {
        if(collision.collider.CompareTag("player") && playerTriger)
        {
            StartCoroutine(PlayerTriger());
        }
    }
    private void Start()
    {
        camera = FindObjectOfType<cmera>().transform;
        timeSlider = transform.GetChild(0).GetChild(0).GetComponent<Slider>();
        timeSlider.interactable = false;
        timeSlider.maxValue = stayTime;
        timeSlider.value = stayTime;
        startTransform = transform;
        if (!playerTriger)
        {
            timeSlider.transform.GetChild(0).GetComponent<Image>().color = notStayColors[0];
            timeSlider.transform.GetChild(1).GetComponentInChildren<Image>().color = notStayColors[1];
        }
        else
        {
            timeSlider.transform.GetChild(0).GetComponent<Image>().color = propadColors[0];
            timeSlider.transform.GetChild(1).GetComponentInChildren<Image>().color = propadColors[1];
        }
        if (!playerTriger)
        {
            StartCoroutine(notPlayerTriger());
        }
    }
    public IEnumerator notPlayerTriger()
    {
        while (!playerTriger)
        {
            if (GetComponent<BoxCollider>().isTrigger)
            {
                GetComponent<BoxCollider>().isTrigger = false;
                GetComponent<Renderer>().enabled = true;
                transform.GetChild(1).gameObject.SetActive(true);
                transform.GetChild(2).gameObject.SetActive(true);
                float nowTime = 0;
                timeSlider.maxValue = stayTime;
                timeSlider.value = stayTime;
                while (nowTime < stayTime)
                {
                    nowTime += 0.1f;
                    timeSlider.value -= 0.1f;
                    yield return new WaitForSeconds(0.1f);
                }
            }
            else
            {
                GetComponent<BoxCollider>().isTrigger = true;
                GetComponent<Renderer>().enabled = false;
                transform.GetChild(1).gameObject.SetActive(false);
                transform.GetChild(2).gameObject.SetActive(false);
                float nowTime = 0;
                timeSlider.maxValue = notStayTime;
                timeSlider.value = notStayTime;
                while (nowTime < notStayTime)
                {
                    nowTime += 0.1f;
                    timeSlider.value -= 0.1f;
                    yield return new WaitForSeconds(0.1f);
                }
                
            }
        }
    }
    public IEnumerator PlayerTriger()
    {
        bool isCicle = true;
        while (isCicle)
        {
            GetComponent<BoxCollider>().isTrigger = false;
            GetComponent<Renderer>().enabled = true;
            transform.GetChild(1).gameObject.SetActive(true);
            transform.GetChild(2).gameObject.SetActive(true);
            float nowTime = 0;
            timeSlider.maxValue = stayTime;
            timeSlider.value = stayTime;
            while (nowTime < stayTime)
            {
                nowTime += 0.1f;
                timeSlider.value -= 0.1f;
                yield return new WaitForSeconds(0.1f);
            }
            isCicle = false;
        }
        isCicle = true;
        while (isCicle)
        {
            GetComponent<BoxCollider>().isTrigger = true;
            GetComponent<Renderer>().enabled = false;
            transform.GetChild(1).gameObject.SetActive(false);
            transform.GetChild(2).gameObject.SetActive(false);
            float nowTime = 0;
            timeSlider.maxValue = notStayTime;
            timeSlider.value = notStayTime;
            while (nowTime < notStayTime)
            {
                nowTime += 0.1f;
                timeSlider.value -= 0.1f;
                yield return new WaitForSeconds(0.1f);
            }
            isCicle = false;
        }
        timeSlider.value = timeSlider.maxValue;
        GetComponent<BoxCollider>().isTrigger = false;
        GetComponent<Renderer>().enabled = true;
        transform.GetChild(1).gameObject.SetActive(true);
        transform.GetChild(2).gameObject.SetActive(true);
    }
    private void Update()
    {
        Vector3 direction = camera.position - timeSlider.transform.position;
        direction.y = 0f;
        if (direction != Vector3.zero)
        {
            Quaternion rotation = Quaternion.LookRotation(direction);
            timeSlider.transform.rotation = rotation;
        }
    }
}
