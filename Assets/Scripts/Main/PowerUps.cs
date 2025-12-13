using UnityEngine;

public class PowerUps
{
    //Powerup
    private float SpeedUpMovement = 1;
    public float SpeedUpMult = 2;
    public float SpeedUpDuration = 5;
    private float SpeedTimer;
    private int AmountOfSpeedBoosts;

    public static bool ShieldActive = false;
    public float ShieldTimer;
    public float ShieldDeactivateDelay = 1;

    //UI
    private GameObject SpeedBoostUI;
    private GameObject ShieldUI;


    //Audio
    private AudioSource SpeedUpAudio1;
    private GameObject SpeedUpAudioObject1;

    private AudioSource SlowDownAudio1;
    private GameObject SlowDownAudioObject1;

    private AudioSource ShieldUpAudio1;
    private GameObject ShieldUpAudioObject1;

    private AudioSource ShieldHitAudio1;
    private GameObject ShieldHitAudioObject1;

    void Start()
    {
        GatherAudio();

        ShieldActive = false;
        SpeedBoostUI = GameObject.FindGameObjectWithTag("SpeedUI");
        ShieldUI = GameObject.FindGameObjectWithTag("ShieldUI");
    }
    void Update() 
    {
        CheckPowerUps();
        ShieldCheck();
    }
    public void CheckPowerUps()
    {
        if (SpeedTimer > 0)
        {
            SpeedTimer -= Time.deltaTime;
        }
        else
        {
            if (AmountOfSpeedBoosts > 0)
            {
                SpeedUpMovement /= SpeedUpMult;
                AmountOfSpeedBoosts--;
                SlowDownAudio1.Play();
            }
        }

        if (AmountOfSpeedBoosts > 0)
        {
            SpeedBoostUI.SetActive(true);
        }
        else
        {
            SpeedBoostUI.SetActive(false);
        }

        if (ShieldActive == true)
        {
            ShieldUI.SetActive(true);
        }
        else
        {
            ShieldUI.SetActive(false);
        }
    }

    public void ShieldCheck()
    {
        if (Enemy.deactivateShield == true)
        {
            ShieldTimer += Time.deltaTime;
            //Debug.Log("timer = " + ShieldTimer);
            ShieldHitAudio1.Play();
            if (ShieldTimer > ShieldDeactivateDelay)
            {
                ShieldActive = false;
                //Debug.Log("shield active = " + ShieldActive);

                ShieldTimer = 0;
                Enemy.deactivateShield = false;
            }

        }
    }

    public void GatherAudio()
    {
        SpeedUpAudioObject1 = GameObject.FindGameObjectWithTag("SpeedUpAudio1");
        SpeedUpAudio1 = SpeedUpAudioObject1.GetComponent<AudioSource>();

        SlowDownAudioObject1 = GameObject.FindGameObjectWithTag("SlowDownAudio1");
        SlowDownAudio1 = SlowDownAudioObject1.GetComponent<AudioSource>();

        ShieldUpAudioObject1 = GameObject.FindGameObjectWithTag("ShieldUpAudio");
        ShieldUpAudio1 = ShieldUpAudioObject1.GetComponent<AudioSource>();

        ShieldHitAudioObject1 = GameObject.FindGameObjectWithTag("ShieldHitAudio");
        ShieldHitAudio1 = ShieldHitAudioObject1.GetComponent<AudioSource>();
    }


}
