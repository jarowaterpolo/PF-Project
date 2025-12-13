using UnityEngine;

public class Shoot : MonoBehaviour
{
    public GameObject Bullet;
    public float Timer;
    public float ShootDelay = 2;

    //shoot
    public bool ShootQueued;

    private AudioSource ShootSound;
    private GameObject ShootAudioObject;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ShootAudioObject = GameObject.FindGameObjectWithTag("ShootAudio");
        ShootSound = ShootAudioObject.GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.Instance.GamePaused == true)
        {
            return;
        }
        if (Input.GetKey("space"))
        {
            ShootQueued = true;
        }

        Timer += Time.deltaTime;
    }

    void FixedUpdate()
    {
        if (GameManager.Instance.GamePaused == true)
        {
            return;
        }
        if (ShootQueued == true)
        {
            ShootBullet();
            ShootQueued = false;
        }
    }

    void ShootBullet()
    {
        if (Timer >= ShootDelay)
        {
            Vector3 Playerpos = transform.position;
            Vector3 BulletSpawnPos = Playerpos + transform.forward * 6;
            Quaternion BulletRot = transform.rotation;

            Instantiate(Bullet, BulletSpawnPos, BulletRot);
            ShootSound.Play();
            Timer = 0;
        }
    }
}
