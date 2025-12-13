using UnityEngine;

public class BorderChecker : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Collider[] overlaps = Physics.OverlapBox(
            transform.position,
            transform.localScale / 3f * 0.9f,
            transform.rotation
        );

        foreach (Collider col in overlaps)
        {
            if (col.gameObject != this.gameObject && col.CompareTag("Wall"))
            {
                Destroy(col.gameObject);
                break;
            }
        }
    }
}
