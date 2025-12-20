using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.XR;
using static UnityEngine.GraphicsBuffer;

[Serializable]
public class SteeringInstuction
{
    public float rotationSpeed;
    public float duration;
}
public class InstructorEnemy : Enemy
{
    public List<SteeringInstuction> steeringInstructions;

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

    void HPCheck()
    {
        if (HP <= 0)
        {
            Destroy(gameObject);
        }

        HPText.text = HP + "/" + MaxHP;
    }

}
