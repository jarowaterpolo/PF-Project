using UnityEngine;

public class DoubleWallChecker : MonoBehaviour
{
    public Collider[] overlaps;
    void Start()
    {
        if (!CompareTag("Wall")) return;
       

        overlaps = Physics.OverlapBox(
            transform.position,
            transform.localScale / 3f * 0.9f, 
            transform.rotation
        );

        foreach (Collider col in overlaps)
        {
            if (col.gameObject != this.gameObject && col.CompareTag("Wall"))
            {
                // If there is another wall at the same place, destroy one of them
                if (GetInstanceID() > col.GetInstanceID())
                {
                    Destroy(gameObject); // delete this wall
                }
                else
                {
                    Destroy(col.gameObject); // delete the other one
                }
                //break;
            }
        }
    }
}
