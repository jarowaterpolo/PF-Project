using System;
using UnityEngine;
using UnityEngine.Rendering;


public class Player : MonoBehaviour
{
    private Rigidbody rb;

    private float VerticalInput;
    private float HorizontalInput;

    public float MVSpd = 5;

    //public EnumRegistry.CameraMovementType currentCameraMovement = EnumRegistry.CameraMovementType.Immediate;
    //public EnumRegistry.PlayerMovementType currentPlayerMovement = EnumRegistry.PlayerMovementType.Force;

    public float CameraMVSpd = 30;

    private float RotationAmount = 90;
    public float RotationSpd = 5;

    public Transform debugHat;

    //Powerup
    private float SpeedUpMovement = 1;
    public float SpeedUpMult;
    public float SpeedUpDuration = 3;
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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GatherAudio();

        ShieldActive = false;

        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        rb.transform.rotation = Quaternion.Euler(0, 0, 0);

        SpeedBoostUI = GameObject.FindGameObjectWithTag("SpeedUI");
        ShieldUI = GameObject.FindGameObjectWithTag("ShieldUI");
    }

    void Update()
    {
        if (GameManager.Instance.GamePaused == true)
        {
            return;
        }
        VerticalInput = Input.GetAxisRaw("Vertical");
        debugHat.localScale = new Vector3(1, VerticalInput, 1);
        Camera();
        CheckPowerUps();
        ShieldCheck();

        if (Input.GetKeyDown(KeyCode.F1))
        {
            DevGainSpeedPower();
        }
        else if (Input.GetKeyDown(KeyCode.F2))
        {
            DevGainShieldPower();
        }
    }
    // Update is called once per frame
    void FixedUpdate()
    {
        if (GameManager.Instance.GamePaused == true)
        {
            return;
        }
        VerticalInput = Input.GetAxis("Vertical");
        Movement();
    }

    void Movement()
    {
        Vector3 movement = transform.forward * VerticalInput * MVSpd * SpeedUpMovement;

        switch (PlayerMovementScript.currentPlayerMovement)
        {
            case EnumRegistry.PlayerMovementType.Force:
                rb.AddForce(movement);
                break;

            case EnumRegistry.PlayerMovementType.LinearVelocity:
                rb.linearVelocity = movement;
                break;
        }
    }

    void Camera()
    {
        switch (PlayerMovementScript.currentCameraMovement)
        {
            case EnumRegistry.CameraMovementType.Immediate:
                //Debug.Log("I'm immediate");
                if (Input.GetKeyDown("a") && VerticalInput == 0)
                {
                    //Quaternion OldRot = Quaternion.Euler(0f, rb.transform.rotation.y, 0f);

                    //float TargetYRot = rb.transform.rotation.y - RotationAmount;

                    //Quaternion NewRot = Quaternion.Euler (0f, rb.transform.rotation.y - RotationAmount, 0f);

                    //rb.transform.rotation = Quaternion.Lerp(OldRot, NewRot, 1);

                    //Quaternion TargetRotation = Quaternion.Euler(0, TargetYRot, 0);

                    //rb.transform.rotation = Quaternion.RotateTowards(rb.transform.rotation, TargetRotation, 5);

                    transform.Rotate(0, -RotationAmount, 0);

                    //rb.angularVelocity = (0, -RotationAmount, 0);
                }

                if (Input.GetKeyDown("d") && VerticalInput == 0)
                {
                    //Quaternion OldRot = Quaternion.Euler(0f, rb.transform.rotation.y, 0f);
                    //Quaternion NewRot = Quaternion.Euler(0f, rb.transform.rotation.y + RotationAmount, 0f);
                    //rb.transform.rotation = Quaternion.Lerp(OldRot, NewRot, 1);

                    transform.Rotate(0, RotationAmount, 0);
                }

                break;

            case EnumRegistry.CameraMovementType.Slow:
                Debug.Log("I'm slow");
                HorizontalInput = Input.GetAxis("Horizontal");
                transform.Rotate(0, HorizontalInput * CameraMVSpd * Time.deltaTime, 0);
                break;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("SpeedUpPickup"))
        {
            SpeedUpAudio1.Play();
            SpeedUpMovement *= SpeedUpMult;
            Destroy(other.gameObject);
            SpeedTimer += SpeedUpDuration;
            AmountOfSpeedBoosts++;
        }

        if (other.gameObject.CompareTag("ShieldPickup"))
        {
            ShieldUpAudio1.Play();
            ShieldActive = true;
            Destroy(other.gameObject);
        }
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

    public void DevGainSpeedPower()
    {
        SpeedUpAudio1.Play();
        SpeedUpMovement *= SpeedUpMult;
        SpeedTimer += SpeedUpDuration;
        AmountOfSpeedBoosts++;
    }

    public void DevGainShieldPower()
    {
        ShieldUpAudio1.Play();
        ShieldActive = true;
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
