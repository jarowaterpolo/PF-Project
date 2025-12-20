using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using static UnityEngine.GraphicsBuffer;

public class Enemy : MonoBehaviour
{
    protected Rigidbody rb;

    protected float Spd;

    public float MVSpd;

    protected float Timer;
    public float Delay = 2f;

    public float MaxHP;
    public float HP;

    public TMP_Text HPText;

    public AudioSource PlayerHitSound;

    public List<AudioSource> EnemyHitSound;


    public static bool deactivateShield = false;

    //Behavior Type
    [SerializeField] private EnumRegistry.EnemyBehavior currentBehavior = EnumRegistry.EnemyBehavior.Random;

    //player
    protected GameObject player;
    protected Transform playerTransform;

    //Debugging
    public EnumRegistry.EnemyDebugLogging Logging = EnumRegistry.EnemyDebugLogging.Off;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Spd = 1;

        player = GameObject.FindGameObjectWithTag("Player");
        playerTransform = player.transform;

        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        transform.rotation = Quaternion.Euler(0, 0, 0);
        
        GameObject PlayerAudio = GameObject.FindGameObjectWithTag("PlayerAudio");
        PlayerHitSound =  PlayerAudio.GetComponent<AudioSource>();

        GameObject[] EnemyAudio = GameObject.FindGameObjectsWithTag("EnemyAudio");
        for(int i = 0; i < EnemyAudio.Length; i++)
        {
            EnemyHitSound.Add(EnemyAudio[i].GetComponent<AudioSource>());
        }


        HP = MaxHP;
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.Instance.GamePaused == true)
        {
            return;
        }
        Timer += Time.deltaTime;

        switch (currentBehavior)
        {
            case EnumRegistry.EnemyBehavior.Random:
                RotateRandom();
                break;

            case EnumRegistry.EnemyBehavior.Tracking:
                RotateTowardsPlayer();
                break;

            default:
                break;
        }

        HPCheck();
    }

    private void FixedUpdate()
    {
        if (GameManager.Instance.GamePaused == true)
        {
            return;
        }
        ForwardMovement();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHitSound.Play();

            if(Player.ShieldActive == false)
            {
                GameManager.Instance.FailedMazes++;
                // TODO: it would be better to keep track in a "GameManager" script (or something) - public static vars everywhere isn't great
                // Btw, theoretically two enemies could collide with the player in the same (physics) frame. Then what?
                GameManager.Instance.MazeCount++;
                GameManager.Instance.settingMenuDeactivated = false;
                SceneManager.LoadScene(0);
            }
            else
            {
                deactivateShield = true;
                Destroy(gameObject);
                //Debug.Log("deactivating shield = " + deactivateShield);
            }

        }

        if (collision.gameObject.CompareTag("Bullet"))
        {
            HP -= 1;
            EnemyHitSound[0].Play();
        }
    }
    void ForwardMovement()
    {
        //need to be in fixed update
        Vector3 movement = transform.forward * Spd * MVSpd;
        //rb.AddForce(movement);
        rb.linearVelocity = movement;

        if (Logging == EnumRegistry.EnemyDebugLogging.On)
        {
            Debug.Log("Moving");
        }
    }

    void RotateRandom()
    {
        if (Timer > Delay)
        {
            Spd = Random.Range(-2, 3);
            if (Spd == 0)
            {
                Spd = 1;
            }

            int RandomRot = Random.Range(1, 3);
            if (RandomRot == 1)
            {
                transform.Rotate(0, -90, 0);
            }
            else if (RandomRot == 2)
            {
                transform.Rotate(0, 90, 0);
            }

            Timer = 0;
        }
    }

    void RotateTowardsPlayer()
    {
        var rotation = Quaternion.LookRotation(playerTransform.position - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, rotation, Time.deltaTime);

        //transform.LookAt(playerTransform);
        if (Logging == EnumRegistry.EnemyDebugLogging.On)
        {
            Debug.Log("Tracking");
        }
    }
    void HPCheck()
    {
        if (HP <= 0)
        {
            Destroy(gameObject);
        }

        HPText.text = HP + "/" + MaxHP;
    }

}
