using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    private GameObject Player;
    public Transform target;
    public float rotationSpeedDegreesPerSecond = 90;

    //private Vector3 CameraOffset = new Vector3(0, 7, -10);
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player");
        target = Player.transform;
        //transform.position = target.position + new Vector3(0, 1.4f, -2);
        //transform.position = target.position + CameraOffset;
        transform.position = target.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (target != null)
        {
            //transform.position = target.position + CameraOffset;
            transform.position = target.position;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, target.rotation, rotationSpeedDegreesPerSecond * Time.deltaTime);
        }
        else
        {
            target = GameObject.FindGameObjectWithTag("Player").transform;
        }
    }
}
