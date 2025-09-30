using UnityEngine;
using UnityEngine.Rendering;

public class Player : MonoBehaviour
{
    private Rigidbody rb;

    private float Spd;
    private float RotToggle;
    private int RotState;
    private Quaternion PlayerRot;

    public float MVSpd;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        rb.transform.rotation = Quaternion.Euler(0, 0, 0);
        RotState = 1;
    }

    // Update is called once per frame
    void Update()
    {
        Spd = Input.GetAxis("Vertical");
        Movement();


        if (Input.GetKeyDown("a") && Spd == 0)
        {
            rb.transform.Rotate(0, -90, 0);
        }

        if (Input.GetKeyDown("d") && Spd == 0)
        {
            rb.transform.Rotate(0, 90, 0);
        }
    }

    void Movement()
    {
        Vector3 movement = transform.forward * Spd * MVSpd;
        rb.AddForce(movement);
    }

}
