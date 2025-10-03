using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class Enemy : MonoBehaviour
{
    private Rigidbody rb;

    private float Spd;

    public float MVSpd;

    public float Timer;
    public float Delay = 2f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        rb.transform.rotation = Quaternion.Euler(0, 0, 0);
    }

    // Update is called once per frame
    void Update()
    {
        Timer += Time.deltaTime;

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
                rb.transform.Rotate(0, -90, 0);
            }
            else if (RandomRot == 2)
            {
                rb.transform.Rotate(0, 90, 0);
            }

            Timer = 0;
        }

        Movement();
    }

    void Movement()
    {
        Vector3 movement = transform.forward * Spd * MVSpd;
        rb.AddForce(movement);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name.Contains("Player"))
        {
            SceneManager.LoadScene(1);
        }
    }
}
