using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Rigidbody rb;

    public float Spd;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();

        //Debug.Log("Bullet direction: " + transform.forward);
    }

    // Update is called once per frame
    void Update()
    {
        //float time = 
        //GameManager.Instance.TimeSpentInMazeZ = 4; 
        if (GameManager.Instance.GamePaused == true)
        {
            return;
        }
        rb.linearVelocity = transform.forward * Spd; // TODO?: I would do velocity based movement (=constant speed)
        // (Just set rb.linearVelocity)
    }

    private void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject);
    }
}
