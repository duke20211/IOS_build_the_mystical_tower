using UnityEngine;
public class cmera : MonoBehaviour
{
    public bool isChanging;
    public float mouseSense = 1;
    float rotationX;
    public int lookUp;
    public int lookDown;
    public int this_self;
    [SerializeField] public GameObject one_self;
    [SerializeField] GameObject three_self;
    Vector3 shakeOffset = Vector3.zero;
    [Header("Camera Shake")]
    public float shakeDuration = 0f;
    public float shakeMagnitude = 0.1f;
    public float dampingSpeed = 1f;
    private Vector3 originalLocalPos;

    void Start()
    {
        if (PlayerPrefs.HasKey("self"))
        {
            this_self = PlayerPrefs.GetInt("self");
        }
        else
        {
            this_self = 1;
        }
        changeSelf(this_self);
        isChanging = false;
    }
    void Update()
    {
        mouseSense = PlayerPrefs.GetFloat("sense");

        if (PlayerPrefs.GetInt("mobbile") == 1)
        {
            foreach (var touch in Input.touches)
            {
                if (touch.position.x > Screen.width / 3.4f)
                {
                    float mouseX = touch.deltaPosition.x;
                    float mouseY = touch.deltaPosition.y;

                    transform.parent.Rotate(Vector3.up * mouseX * mouseSense);
                    rotationX -= mouseY * mouseSense;
                    rotationX = Mathf.Clamp(rotationX, lookUp, lookDown);
                }
            }
        }
        else
        {
            float mouseX = Input.GetAxis("Mouse X");
            float mouseY = Input.GetAxis("Mouse Y");

            transform.parent.Rotate(Vector3.up * mouseX * mouseSense);
            rotationX -= mouseY * mouseSense;
            rotationX = Mathf.Clamp(rotationX, lookUp, lookDown);
        }
        transform.localRotation = Quaternion.Euler(rotationX, 0f, 0f);
        HandleCameraShake();
        if (Input.GetKeyDown(KeyCode.F5))
        {
            f5();
        }
    }
    void HandleCameraShake()
    {
        if (!isChanging)
        {
            if (shakeDuration > 0)
            {
                shakeOffset = Random.insideUnitSphere * shakeMagnitude;
                shakeDuration -= Time.deltaTime * dampingSpeed;
            }
            else
            {
                shakeDuration = 0f;
                shakeOffset = Vector3.zero;
            }
            transform.localPosition = originalLocalPos + shakeOffset;
        }
    }
    public void TriggerShake(float duration, float magnitude)
    {
        shakeDuration = duration;
        shakeMagnitude = magnitude;
    }
    public void changeSelf(int self)
    {
        isChanging = true;
        if (this_self == 1)
        {
            transform.position = one_self.transform.position;
            transform.rotation = one_self.transform.rotation;
            if (GetComponentInParent<Inventory>().cross != null)
            {
                GetComponentInParent<Inventory>().cross.SetActive(true);
            }
        }
        else
        {
            transform.position = three_self.transform.position;
            transform.rotation = three_self.transform.rotation;
            if (GetComponentInParent<Inventory>().cross != null)
            {
                GetComponentInParent<Inventory>().cross.SetActive(false);
            }
        }
        originalLocalPos = transform.localPosition;
        isChanging = false;
    }
    public void f5()
    {
        if (this_self == 2)
        {
            this_self = 1;
        }
        else
        {
            this_self = 2;
        }
        PlayerPrefs.SetInt("self", this_self);
        changeSelf(this_self);
    }
}
