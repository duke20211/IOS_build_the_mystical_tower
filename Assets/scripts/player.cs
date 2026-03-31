using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;
using UnityEngine.Rendering.PostProcessing;
public class player : MonoBehaviour
{
    public float flySpeedWalk = 10;
    public float flySpeedRun = 20;
    public float flySpeedWalkGround = 5;
    public float flySpeedRunGround = 10;
    public Vector3 lastChecPoint;
    public Color startVingetColor;
    public Color deadVingetColor;
    private bool isDeading;
    public PostProcessVolume PostVolume;
    Vignette vignette;
    public GameObject startSpawnPoint;
    public GameObject torch;
    public float stepCheckDistance = 0.5f;
    public float stepMaxHeight = 0.5f;
    public float stepCheckIncrement = 0.05f;
    public float stepSmooth = 4f;
    public Transform stepRayLeft;
    public Transform stepRayRight;
    public Slider healthSlider, eatSlider, waterSlider;
    public float eat, water, health;
    bool isJumping;
    public AudioClip[] gameMusics;
    public AudioSource gameMusicSrc;
    float angle;
    float speedF;
    float speedS;
    public Text moneyText;
    int money;
    Vector3 direction;
    Vector3 spawn;
    [DoNotSerialize] public Animator anim;
    Rigidbody rb;
    public AudioClip eatSound;
    public AudioSource audioSrc;
    [SerializeField] Joystick joi;
    [SerializeField] int speedWalk;
    public int speedRun;
    public int speed;
    public int jumpSpeed;
    public float raycastDistance = 2f;
    bool isCanMoveing = true;
    itemsBase itemBase;
    bool isHilling;
    Inventory inv;
    bool isEating;
    private void HandleStepUp()
    {
        TryStep(stepRayLeft);
        TryStep(stepRayRight);
    }

    private void TryStep(Transform rayOrigin)
    {
        Vector3 direction = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z).normalized;
        if (direction == Vector3.zero) return;

        Ray lowerRay = new Ray(rayOrigin.position, direction);
        if (Physics.Raycast(lowerRay, out RaycastHit hitLower, stepCheckDistance))
        {
            float stepPlusHeight = 0;
            for (float i = stepCheckIncrement; i <= stepMaxHeight; i += stepCheckIncrement)
            {
                Vector3 upperOrigin = rayOrigin.position + Vector3.up * i;
                Ray upperRay = new Ray(upperOrigin, direction);

                if (!Physics.Raycast(upperRay, stepCheckDistance))
                {
                    stepPlusHeight = i;
                    break;
                }
            }
            if (stepPlusHeight >= 0.05 && stepPlusHeight <= 0.5 && Input.GetKey(KeyCode.W) && hitLower.collider.tag != "ground")
            {
                transform.position = new Vector3(transform.position.x, transform.position.y + stepPlusHeight + 0.1f, transform.position.z);
            }
        }
    }
    void Start()
    {
        inv = GetComponent<Inventory>();
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
        itemBase = FindObjectOfType<itemsBase>();
        StartCoroutine(Eat());
        StartCoroutine(hungry());
        load();
        eatSlider.interactable = false;
        healthSlider.interactable = false;
        waterSlider.interactable = false;
        PostVolume.profile.TryGetSettings(out vignette);

    }
    public void endTolk()
    {
        anim.SetBool("talk", false);
        anim.Play("idle");
        GetComponent<Inventory>().cross.SetActive(true);
        GetComponent<Inventory>().hotbar.SetActive(true);
        moneyText.gameObject.SetActive(true);
        GetComponentInChildren<cmera>().enabled = true;
        isCanMoveing = true;
    }
    void Update()
    {
        if(PlayerPrefs.GetInt("developMode") == 1 && rb.useGravity)
        {
            rb.useGravity = false;
            rb.linearVelocity = Vector3.zero;
        }
        else if(PlayerPrefs.GetInt("developMode") == 0 && !rb.useGravity)
        {
            rb.useGravity = true;
        }
        if (PlayerPrefs.GetInt("developMode") == 1)
        {
            float moveX = Input.GetAxis("Horizontal");
            float moveZ = Input.GetAxis("Vertical");
            float moveY = 0f;
            if (Input.GetKey(KeyCode.Space)) moveY += 1f;
            if (Input.GetKey(KeyCode.LeftControl)) moveY -= 1f;
            Vector3 move = new Vector3(moveX, moveY, moveZ).normalized;
            Vector3 worldMove = transform.TransformDirection(move);
            float currentSpeed;
            if (isGrounded())
            {
                if (Input.GetKey(KeyCode.LeftShift))
                {
                    currentSpeed = flySpeedRunGround;
                }
                else
                {
                    currentSpeed = flySpeedWalkGround;
                }
            }
            else
            {
                if (Input.GetKey(KeyCode.LeftShift))
                {
                    currentSpeed = flySpeedRun;
                }
                else
                {
                    currentSpeed = flySpeedWalk;
                }   
            }
            rb.linearVelocity = worldMove * currentSpeed;
        }
        if (health <= 0)
        {
            FindObjectOfType<deadMenu>().startDead();
        }
        if(transform.position.y <= -20)
        {
            health = 0;
            healthSlider.value = health;
        }
        if (Input.GetKeyDown(KeyCode.F))
        {
            if(torch.active == true)
            {
                torch.SetActive(false);
            }
            else if(torch.active == false && GetComponent<rifle>().nowWepon == null)
            {
                torch.SetActive(true);
            }
        }
        if (Input.GetKeyDown(KeyCode.K) && PlayerPrefs.GetInt("developMode") == 1)
        {
            spawn = transform.position;
        }
        if (Input.GetKeyDown(KeyCode.X) && PlayerPrefs.GetInt("developMode") == 1)
        {
            StartCoroutine(FindObjectOfType<deadMenu>().activePouseVinget(true));
        }
        if (Input.GetKeyDown(KeyCode.L) && PlayerPrefs.GetInt("developMode") == 1)
        {
            transform.position = spawn;
        }
        else if (Input.GetKeyDown(KeyCode.L))
        {
            transform.position = lastChecPoint;
        }
        if (FindObjectOfType<pouse>().setingsMenu.active == false && FindObjectOfType<pouse>().pouseMenu.active == false && inv.inventory.active == false)
        {
            if (Input.GetKey(KeyCode.Z) && !isHilling)
            {
                StartCoroutine(hilling());
            }
            else if (Input.GetKeyDown(KeyCode.Z))
            {
                hill();
            }
            else if (Input.GetKeyUp(KeyCode.Z))
            {
                StopCoroutine(hilling());
            }
            if (Input.GetKey(KeyCode.Mouse0) && !isEating && inv.inventory.active == false && FindObjectOfType<pouse>().pouseMenu.active == false)
            {
                StartCoroutine(Eating());
            }
            else if (Input.GetKeyDown(KeyCode.Mouse0) && inv.inventory.active == false && FindObjectOfType<pouse>().pouseMenu.active == false)
            {
                eatHill();
            }
            else if (Input.GetKeyUp(KeyCode.Mouse0) && inv.inventory.active == false && FindObjectOfType<pouse>().pouseMenu.active == false)
            {
                StopCoroutine(Eating());
            }
        }
        if(isJumping == true)
        {
            if(isGrounded() == true && PlayerPrefs.GetInt("developMode") == 0)
            {
                isJumping = false;
                anim.SetTrigger("jump");           
            }
        }
        cmera camera = GetComponentInChildren<cmera>();
        Vector3 origin = camera.one_self.transform.position;
        RaycastHit hit;
        if (Physics.Raycast(origin, camera.transform.forward, out hit, 5))
        {
            if (hit.collider.CompareTag("npc"))
            {
                Transform npcTransform = hit.collider.transform;
                Vector3 direction = (transform.position - npcTransform.position).normalized;
                direction.y = 0f;
                if (direction != Vector3.zero)
                {
                    Quaternion rotation = Quaternion.LookRotation(direction);
                    npcTransform.rotation = Quaternion.Lerp(npcTransform.rotation, rotation, Time.deltaTime * 3);
                }
                if (hit.collider.GetComponent<npc>().headNpcNameText.gameObject.active == false && !hit.collider.GetComponent<npc>().isTalking)
                {
                    hit.collider.GetComponent<npc>().headNpcNameText.gameObject.SetActive(true);
                }
                if (Input.GetMouseButtonDown(1) && GetComponent<Inventory>().inventory.active == false)
                {
                    hit.collider.GetComponent<npc>().startTalking();
                    anim.SetBool("talk", true);
                    GetComponent<Inventory>().cross.SetActive(false);
                    GetComponent<Inventory>().hotbar.SetActive(false);
                    moneyText.gameObject.SetActive(false);
                    GetComponentInChildren<cmera>().enabled = false;
                    anim.SetBool("run", false);
                    anim.SetBool("walk", false);
                    isCanMoveing = false;
                }
                else if (Input.GetKeyDown(KeyCode.Escape))
                {
                    hit.collider.GetComponent<npc>().endTalking();
                    endTolk();
                }
            }
            else
            {
                npc[] npcs = FindObjectsOfType<npc>();
                for (int i = 0; i < npcs.Length; i++)
                {
                    npcs[i].headNpcNameText.gameObject.SetActive(false);
                }
            }
            if (hit.collider.CompareTag("mainDoor"))
            {
                if (Input.GetKeyDown(KeyCode.Mouse1) && inv.slots[inv.nowSlot].GetComponent<slot>().ID == 21)
                {
                    inv.slots[inv.nowSlot].GetComponent<slot>().count = 0;
                    StartCoroutine(FindObjectOfType<deadMenu>().activePouseVinget(true));
                }
            }
        }
        if (isCanMoveing)
        {
            if (PlayerPrefs.GetInt("mobbile") == 0)
            {
                float x_pc = Input.GetAxis("Horizontal");
                float z_pc = Input.GetAxis("Vertical");
                direction = transform.TransformDirection(x_pc, 0, z_pc);
                speedF = rb.linearVelocity.magnitude;
                speedS = rb.linearVelocity.magnitude;
            }
            else
            {
                float x_mob = joi.Horizontal;
                float z_mob = joi.Vertical;
                direction = transform.TransformDirection(x_mob, 0, z_mob);
                speedF = rb.linearVelocity.magnitude;
                speedS = rb.linearVelocity.magnitude;
            }
            if (speedF > 0.1f)
            {
                angle = Vector3.SignedAngle(transform.forward, rb.linearVelocity, Vector3.up);
                if (rb.linearVelocity.y > -0.1 && rb.linearVelocity.y < 0.1)
                {
                    if (angle < 10 && angle > -10)
                    {
                        anim.SetFloat("speedF", speedF);
                        anim.SetFloat("speedS", 0);
                    }
                    else if (angle < 100 && angle > 80)
                    {
                        anim.SetFloat("speedF", 0);
                        anim.SetFloat("speedS", speedS);
                    }
                    else if (angle < -80 && angle > -100)
                    {
                        anim.SetFloat("speedF", 0);
                        anim.SetFloat("speedS", -speedS);
                    }
                    else if ((angle < 190 && angle > 170) || (angle < -170 && angle > -190))
                    {
                        anim.SetFloat("speedF", -speedF);
                        anim.SetFloat("speedS", 0);
                    }
                    else if (angle < 55 && angle > 35)
                    {
                        anim.SetFloat("speedF", speedF);
                        anim.SetFloat("speedS", speedS);
                    }
                    else if (angle < -35 && angle > -55)
                    {
                        anim.SetFloat("speedF", speedF);
                        anim.SetFloat("speedS", -speedS);
                    }
                    else if (angle < 145 && angle > 125)
                    {
                        anim.SetFloat("speedF", -speedF);
                        anim.SetFloat("speedS", speedS);
                    }
                    else if (angle < -125 && angle > -145)
                    {
                        anim.SetFloat("speedF", -speedF);
                        anim.SetFloat("speedS", -speedS);
                    }
                }
            }
            else
            {
                angle = 0;
                anim.SetFloat("speedF", 0);
                anim.SetFloat("speedS", 0);
            }
            if (Input.GetKeyDown(KeyCode.Space))
            {
                jump();
            }
            Shift();
        }
        if (!gameMusicSrc.isPlaying)
        {
            gameMusicSrc.clip = gameMusics[Random.Range(0, gameMusics.Length)];
            gameMusicSrc.Play();
        }
    }
    private void FixedUpdate()
    {
        HandleStepUp();
        if (isCanMoveing)
        {
            rb.AddForce(direction * speed, ForceMode.Force);
        }
    }
    public void jump()
    {
        if (isGrounded() == true && eat > 0 && PlayerPrefs.GetInt("developMode") == 0)
        {
            isJumping = true;
            rb.AddForce(new Vector3(0, jumpSpeed, 0), ForceMode.Impulse);
            eat -= 0.5f;
            eatSlider.value = eat;
        }
    }
    public void Shift()
    {
        if (Input.GetKey(KeyCode.LeftShift) && eat > 20 && !isEating)
        {
            speed = speedRun;
        }
        else
        {
            speed = speedWalk;
        }
    }
    private bool isGrounded()
    {
        RaycastHit hit;
        if(PlayerPrefs.GetInt("developMode") == 0)
        {
            if (Physics.Raycast(transform.position, Vector3.down, out hit, raycastDistance))
            {
                return true;
            }
        }
        else
        {
            if (Physics.Raycast(transform.position, Vector3.down, out hit, raycastDistance * 2))
            {
                return true;
            }
        }
        return false;
    }
    public void getMoney(int moneyCount)
    {
        money += moneyCount;
        switch (PlayerPrefs.GetInt("LanguageIndex"))
        {
            case 0:
                moneyText.text = "Монет: " + money.ToString();
                break;
            case 1:
                moneyText.text = "Coins: " + money.ToString();
                break;
            case 2:
                moneyText.text = "Pièces: " + money.ToString();
                break;
            case 3:
                moneyText.text = "Monedas: " + money.ToString();
                break;
        }
    }
    public void save()
    {
        PlayerPrefs.SetInt("money", money);
        Vector3 pos = transform.position;
        int scene = SceneManager.GetActiveScene().buildIndex;
        Inventory inv = GetComponent<Inventory>();
        string keyPosX = "X " + scene + " sc";
        string keyPosY = "Y " + scene + " sc";
        string keyPosZ = "Z " + scene + " sc";
        PlayerPrefs.SetFloat(keyPosX, pos.x);
        PlayerPrefs.SetFloat(keyPosY, pos.y);
        PlayerPrefs.SetFloat(keyPosZ, pos.z);
        for(int i = 0; i < inv.slots.Length; i++)
        {
            slot slot = inv.slots[i].GetComponent<slot>();
            PlayerPrefs.SetInt("slotIndexID: " + slot.slotIndex, slot.ID);
            PlayerPrefs.SetInt("slotIndexCount: " + slot.slotIndex, slot.count);
        }
        PlayerPrefs.SetInt("nowSlot", inv.nowSlot);
        PlayerPrefs.SetFloat("health", health);
        PlayerPrefs.SetFloat("eat", eat);
        PlayerPrefs.SetFloat("water", water);
        PlayerPrefs.SetFloat("lastChecX", lastChecPoint.x);
        PlayerPrefs.SetFloat("lastChecY", lastChecPoint.y);
        PlayerPrefs.SetFloat("lastChecZ", lastChecPoint.z);
    }
    public void load()
    {
        getMoney(PlayerPrefs.GetInt("money"));
        int scene = SceneManager.GetActiveScene().buildIndex;
        Inventory inv = GetComponent<Inventory>();
        string keyPosX = "X " + scene + " sc";
        string keyPosY = "Y " + scene + " sc";
        string keyPosZ = "Z " + scene + " sc";
        if (PlayerPrefs.HasKey(keyPosX) && PlayerPrefs.HasKey(keyPosY) && PlayerPrefs.HasKey(keyPosZ))
        {
            Vector3 pos = new Vector3(PlayerPrefs.GetFloat(keyPosX), PlayerPrefs.GetFloat(keyPosY), PlayerPrefs.GetFloat(keyPosZ));
            transform.position = pos;
        }
        else
        {
            transform.position = startSpawnPoint.transform.position;
        }
        for (int i = 0; i < inv.slots.Length; i++)
        {
            slot slot = inv.slots[i].GetComponent<slot>();
            if (PlayerPrefs.GetInt("slotIndexID: " + slot.slotIndex) != -1 && PlayerPrefs.GetInt("slotIndexCount: " + slot.slotIndex) != 0)
            {
                InventoryItem invItem = itemBase.getItemWithID(PlayerPrefs.GetInt("slotIndexID: " + slot.slotIndex));
                slot.count = PlayerPrefs.GetInt("slotIndexCount: " + slot.slotIndex);
                slot.ID = PlayerPrefs.GetInt("slotIndexID: " + slot.slotIndex);
                slot.icon.sprite = invItem.icon;
                slot.nameItemRu = invItem.itemName;
                slot.nameItemEn = invItem.itemNameEn;
                slot.nameItemFr = invItem.itemNameFr;
                slot.nameItemSp = invItem.itemNameSp;
            }
        }
        inv.nowSlot = PlayerPrefs.GetInt("nowSlot");
        inv.updateActiveSlot(inv.nowSlot);
        if (PlayerPrefs.HasKey("health"))
        {
            health = PlayerPrefs.GetFloat("health");
            healthSlider.value = health;
        }
        else
        {
            health = 100;
            healthSlider.value = health;
        }
        if (PlayerPrefs.HasKey("eat"))
        {
            eat = PlayerPrefs.GetFloat("eat");
            eatSlider.value = eat;
        }
        else
        {
            eat = 100;
            eatSlider.value = eat;
        }
        if (PlayerPrefs.HasKey("water"))
        {
            water = PlayerPrefs.GetFloat("water");
            waterSlider.value = water;
        }
        else
        {
            water = 100;
            waterSlider.value = water;
        }
        if (PlayerPrefs.HasKey("lastChecX"))
        {
            lastChecPoint.x = PlayerPrefs.GetFloat("lastChecX");
            lastChecPoint.y = PlayerPrefs.GetFloat("lastChecY");
            lastChecPoint.z = PlayerPrefs.GetFloat("lastChecZ");
        }
        else
        {
            lastChecPoint = startSpawnPoint.transform.position;
        }
    }
    public IEnumerator Eat()
    {
        while (true)
        {
            if(speedF > 0.1f)
            {
                if (speed == speedWalk && eat >= 0.05 && water >= 0.05)
                {
                    eat -= 0.05f;
                    water -= 0.05f;
                    waterSlider.value = water;
                    eatSlider.value = eat;
                }
                else if(speed == speedWalk && eat >= 0.05 && water < 0.05)
                {
                    water = 0;
                    waterSlider.value = water;
                    eat -= 0.05f;
                    eatSlider.value = eat;
                }
                else if (speed == speedWalk && water >= 0.05 && eat < 0.05)
                {
                    eat = 0;
                    eatSlider.value = eat;
                    water -= 0.05f;
                    waterSlider.value = water;
                }
                else if (speed == speedRun && eat >= 0.5 && water >= 0.7)
                {
                    eat -= 0.5f;
                    water -= 0.7f;
                    waterSlider.value = water;
                    eatSlider.value = eat;
                }
                else if(speed == speedRun && water >= 0.7 && eat < 0.7)
                {
                    eat = 0;
                    eatSlider.value = eat;
                    water -= 0.7f;
                    waterSlider.value = water;
                }
                else if (speed == speedRun && eat >= 0.5 && water < 0.7)
                {
                    water = 0;
                    waterSlider.value = water;
                    eat -= 0.5f;
                    eatSlider.value = eat;
                }
            }
            yield return new WaitForSeconds(1);
        }
    }
    public IEnumerator hungry()
    {
        while(true)
        {
            if(eat <= 0 && health >= 1)
            {
                health--;
                healthSlider.value = health;
            }
            else if(eat <= 0 && health < 1)
            {
                health = 0;
                healthSlider.value = health;
            }
            else if (water <= 0 && health >= 1)
            {
                health--;
                healthSlider.value = health;
            }
            else if (water <= 0 && health < 1)
            {
                health = 0;
                healthSlider.value = health;
            }
            yield return new WaitForSeconds(3);
        }
    }
    public IEnumerator hilling()
    {
        isHilling = true;
        while (Input.GetKey(KeyCode.Z))
        {
            hill();
            yield return new WaitForSeconds(0.2f);
        }
        isHilling = false;
    }
    public void hill()
    {
        if(health < 100 && !anim.GetBool("talking") && eat >= 3 && water >= 0.3f)
        {
            eat -= 3;
            water -= 0.3f;
            health += 2;
            eatSlider.value = eat;
            healthSlider.value = health;
            waterSlider.value = water;
        }
    }
    public IEnumerator Eating()
    {
        isEating = true;
        while (Input.GetKey(KeyCode.Mouse0))
        {
            eatHill();
            yield return new WaitForSeconds(2);
        }
        isEating = false;
    }
    public void eatHill()
    {
        InventoryItem item = itemBase.getItemWithID(inv.slots[inv.nowSlot].GetComponent<slot>().ID);
        if(item != null && !anim.GetBool("talking"))
        {
            if (item.eat && (eat < 100 || (health < 100 && item.healthHilCount > 0) || (water < 100 && item.waterHilCount > 0)))
            {
                audioSrc.clip = eatSound;
                audioSrc.Play();
                eat += item.eatHillCount;
                water += item.waterHilCount;
                health += item.healthHilCount;
                eatSlider.value = eat;
                waterSlider.value = water;
                healthSlider.value = health;
                inv.slots[inv.nowSlot].GetComponent<slot>().count--;
            }
        }
    }
    public IEnumerator dead()
    {
        vignette.color.value = deadVingetColor;
        vignette.intensity.value = 0.3f;
        yield return new WaitForSeconds(5);
        if (isDeading)
        {
            health = 0;
            healthSlider.value = health;
        }
        vignette.color.value = startVingetColor;
        vignette.intensity.value = 0.2f;
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("dead"))
        {
            isDeading = true;
            StartCoroutine(dead());
        }
        if (collision.gameObject.CompareTag("momentDead"))
        {
            checPoint[] checPoints = FindObjectsOfType<checPoint>();
            for (int i = 0; i < checPoints.Length; i++)
            {
                if (checPoints[i].index == 4 && checPoints[i].isActive == 2)
                {
                    return;
                }
            }
            health = 0;
            healthSlider.value = health;
        }
    }
    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("dead"))
        {
            isDeading = false;
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("checPoint"))
        {
            if(other.GetComponent<checPoint>().isActive == 1)
            {
                lastChecPoint = other.transform.position;
                spawn = other.transform.position;
                other.GetComponent<checPoint>().isActive = 2;
            }
        }
    }
}
