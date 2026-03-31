using System.Collections;
using UnityEngine;
using UnityEngine.UI;
[System.Serializable]
public class weponProperties
{
    public float coolDown;
    public int maxInAmmo;
    public int damage;
    public bool autoMode;
    public bool lineMode;
    public int weponItemID;
    public int ammos;
    public int patrons;
    public int dalnost;
    public float reloadTime;
    public int linePatronsCount;
    public int nowMode = 1;
    public int type = 1;
}
public class rifle : MonoBehaviour
{
    [SerializeField] AudioClip reloadAud, shootAud, changeMode;
    Inventory inv;
    public bool weponIsReady = true;
    public bool nowReloading = false;
    public AudioSource shootSound;
    public weponProperties[] weponProperties;
    public Text ammosText;
    public weponProperties nowWepon;
    private Coroutine shootingCoroutine;
    public Animator anim;
    public void updateWepon(int weponItemID)
    {
        anim.SetInteger("weponType", 0);
        if (weponItemID >= 0)
        {
            foreach (var weapon in weponProperties)
            {
                if (weapon.weponItemID == weponItemID)
                {
                    GetComponent<player>().torch.SetActive(false);
                    nowWepon = weapon;
                    updateUI();
                    weponIsReady = true;
                }
            }
        }
        else
        {
            weponIsReady = false;
            nowWepon = null;
            ammosText.text = "";
        }
    }

    public void shoot()
    {
        if (!weponIsReady || nowWepon == null || nowReloading) return;
        if (nowWepon.nowMode == 2)
        {
            StartCoroutine(BurstFire());
        }
        else if (nowWepon.nowMode == 1)
        {
            FireSingleShot();
        }
        else if (nowWepon.nowMode == 3)
        {
            FireSingleShot();
        }
    }

    private IEnumerator WeaponCooldown()
    {
        yield return new WaitForSeconds(nowWepon.coolDown);
        weponIsReady = true;
    }

    private IEnumerator reload()
    {
        if (nowReloading || nowWepon.ammos <= 0) yield break;
        nowReloading = true;
        weponIsReady = false;
        shootSound.clip = reloadAud;
        shootSound.Play();
        float soundLeght = reloadAud.length;
        float pitch = nowWepon.reloadTime / soundLeght;
        shootSound.pitch = pitch;
        yield return new WaitForSeconds(nowWepon.reloadTime);
        shootSound.pitch = 1;
        nowWepon.ammos--;
        nowWepon.patrons = nowWepon.maxInAmmo;
        updateUI();
        weponIsReady = true;
        nowReloading = false;
    }

    private void Update()
    {
        if (nowWepon != null && inv.inventory.active == false && FindObjectOfType<pouse>().pouseMenu.active == false && FindObjectOfType<pouse>().setingsMenu.active == false)
        {
            if (Input.GetKeyDown(KeyCode.Mouse0) && weponIsReady)
            {
                shoot();
            }
            if (Input.GetKey(KeyCode.Mouse0) && weponIsReady && nowWepon.autoMode && nowWepon.nowMode == 3)
            {
                if (shootingCoroutine == null)
                {
                    shootingCoroutine = StartCoroutine(AutoShoot());
                }
            }
            else if (Input.GetKeyUp(KeyCode.Mouse0))
            {
                if (shootingCoroutine != null)
                {
                    StopCoroutine(shootingCoroutine);
                    shootingCoroutine = null;
                }
            }
            if (Input.GetKeyDown(KeyCode.Mouse2))
            {
                SwitchFireMode();
                updateUI();
            }
            if (Input.GetKeyDown(KeyCode.R))
            {
                StartCoroutine(reload());
            }
        }
    }

    private IEnumerator AutoShoot()
    {
        while (true)
        {
            shoot();
            yield return new WaitForSeconds(nowWepon.coolDown);
        }
    }

    private void updateUI()
    {
        if (nowWepon != null)
        {
            if(nowWepon.lineMode || nowWepon.autoMode)
            {
                string mode = "";
                switch (nowWepon.nowMode)
                {
                    case 1:
                        switch(PlayerPrefs.GetInt("LanguageIndex"))
                        {
                            case 0:
                                mode = "Одиночный";
                                break;
                            case 1:
                                mode = "Single";
                                break;
                            case 2:
                                mode = "Simple";
                                break;
                            case 3:
                                mode = "Simple";
                                break;
                        }
                        break;
                    case 2:
                        switch (PlayerPrefs.GetInt("LanguageIndex"))
                        {
                            case 0:
                                mode = "Очередь";
                                break;
                            case 1:
                                mode = "Burst";
                                break;
                            case 2:
                                mode = "Rafale";
                                break;
                            case 3:
                                mode = "Ráfaga";
                                break;
                        }
                        break;
                    case 3:
                        switch (PlayerPrefs.GetInt("LanguageIndex"))
                        {
                            case 0:
                                mode = "Автоматический";
                                break;
                            case 1:
                                mode = "Automatic";
                                break;
                            case 2:
                                mode = "Automatique";
                                break;
                            case 3:
                                mode = "Automático";
                                break;
                        }
                        break;
                }
                switch (PlayerPrefs.GetInt("LanguageIndex"))
                {
                    case 0:
                        ammosText.text = "Обойм: " + nowWepon.ammos + "x" + nowWepon.maxInAmmo + "\n" + "Патронов в обойме: " + nowWepon.patrons + "\n" + "Режим: " + mode;
                        break;
                    case 1:
                        ammosText.text = "Magazines: " + nowWepon.ammos + "x" + nowWepon.maxInAmmo + "\n" + "Rounds in the magazine: " + nowWepon.patrons + "\n" + "Mode: " + mode;
                        break;
                    case 2:
                        ammosText.text = "Chargeurs: " + nowWepon.ammos + "x" + nowWepon.maxInAmmo + "\n" + "Munitions dans le chargeur: " + nowWepon.patrons + "\n" + "Режим: " + mode;
                        break;
                    case 3:
                        ammosText.text = "Revistas: " + nowWepon.ammos + "x" + nowWepon.maxInAmmo + "\n" + "Cartuchos en la revista: " + nowWepon.patrons + "\n" + "Режим: " + mode;
                        break;
                }
            }
            else
            {
                switch (PlayerPrefs.GetInt("LanguageIndex"))
                {
                    case 0:
                        ammosText.text = "Обойм: " + nowWepon.ammos + "x" + nowWepon.maxInAmmo + "\n" + "Патронов в обойме: " + nowWepon.patrons;
                        break;
                    case 1:
                        ammosText.text = "Magazines: " + nowWepon.ammos + "x" + nowWepon.maxInAmmo + "\n" + "Rounds in the magazine: " + nowWepon.patrons;
                        break;
                    case 2:
                        ammosText.text = "Chargeurs: " + nowWepon.ammos + "x" + nowWepon.maxInAmmo + "\n" + "Munitions dans le chargeur: " + nowWepon.patrons;
                        break;
                    case 3:
                        ammosText.text = "Revistas: " + nowWepon.ammos + "x" + nowWepon.maxInAmmo + "\n" + "Cartuchos en la revista: " + nowWepon.patrons;
                        break;
                }
            }

            anim.SetInteger("weponType", nowWepon.type);    
        }
    }

    private void FireSingleShot()
    {
        if (!weponIsReady || nowWepon == null || nowReloading) return;
        if (nowWepon.patrons > 0)
        {
            weponIsReady = false;
            nowWepon.patrons--;
            updateUI();
            shootSound.clip = shootAud;
            shootSound.Play();
            ProcessShot();
            StartCoroutine(WeaponCooldown());
        }
    }

    private IEnumerator BurstFire()
    {
        weponIsReady = false;
        int shotsFired = 0;
        while (shotsFired < nowWepon.linePatronsCount && nowWepon.patrons > 0 && !nowReloading)
        {
            nowWepon.patrons--;
            updateUI();
            shootSound.clip = shootAud;
            shootSound.Play();
            ProcessShot();
            shotsFired++;
            yield return new WaitForSeconds(nowWepon.coolDown);
        }
        StartCoroutine(WeaponCooldown());
    }

    private void ProcessShot()
    {
        cmera camera = GetComponentInChildren<cmera>();
        Vector3 origin = camera.one_self.transform.position;
        RaycastHit hit;
        if (Physics.Raycast(origin, camera.transform.forward, out hit, nowWepon.dalnost))
        {
            if (hit.collider.CompareTag("vrag"))
            {
                // Урон врагу
            }
        }
    }
    private void SwitchFireMode()
    {
        if(nowWepon.lineMode || nowWepon.autoMode)
        {
            shootSound.clip = changeMode;
            shootSound.Play();
            if (nowWepon.autoMode && nowWepon.lineMode)
            {
                if (nowWepon.nowMode == 3)
                    nowWepon.nowMode = 1;
                else
                    nowWepon.nowMode++;
            }
            else if (nowWepon.autoMode)
            {
                if (nowWepon.nowMode == 3)
                    nowWepon.nowMode = 1;
                else
                    nowWepon.nowMode++;
            }
            else if (nowWepon.lineMode)
            {
                if (nowWepon.nowMode == 2)
                    nowWepon.nowMode = 1;
                else
                    nowWepon.nowMode = 2;
            }
        } 
    }
    public void Start()
    {
        inv = GetComponent<Inventory>();
        load();
    }
    public void save()
    {
        for(int i = 0; i < weponProperties.Length; i++)
        {
            weponProperties nwWepon = weponProperties[i];
            PlayerPrefs.SetInt(i + "ammos", nwWepon.ammos);
            PlayerPrefs.SetInt(i + "patrons", nwWepon.patrons);
            PlayerPrefs.SetInt(i + "mode", nwWepon.nowMode);
        }
    }
    public void load()
    {
        for (int i = 0; i < weponProperties.Length; i++)
        {
            weponProperties nwWepon = weponProperties[i];
            if(PlayerPrefs.HasKey(i + "ammos"))
            {
                nwWepon.ammos = PlayerPrefs.GetInt(i + "ammos");
            }
            else
            {
                nwWepon.ammos = 100;
            }
            if (PlayerPrefs.HasKey(i + "patrons"))
            {
                nwWepon.ammos = PlayerPrefs.GetInt(i + "patrons");
            }
            else
            {
                nwWepon.patrons = nwWepon.maxInAmmo;
            }
            if (PlayerPrefs.HasKey(i + "mode"))
            {
                nwWepon.ammos = PlayerPrefs.GetInt(i + "mode");
            }
            else
            {
                nwWepon.nowMode = 1;
            }
        }
        updateUI();
    }
}
