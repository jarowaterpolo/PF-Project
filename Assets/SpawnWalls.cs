using UnityEngine;

public class SpawnWalls : MonoBehaviour
{
    public GameObject wall;

    public int GridX;
    public int GridZ;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int x = 0; x < GridX; x++) 
        {
            for (int z = 0; z < GridZ; z++)
            {
                Instantiate(wall, new Vector3(x * 10, 5, z * 10), Quaternion.identity);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
