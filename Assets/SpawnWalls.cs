using UnityEngine;

public class SpawnWalls : MonoBehaviour
{
    public GameObject wall;
    public int GridX;
    public int GridZ;

    public GameObject [] WallCombo;
    public GameObject [] SectionTest;

    public GameObject Enemy;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //BorderWalls
        for (int x = 0; x < 2; x++)
        {
            for (int z = 0; z < GridZ - 5; z += 5)
            {
                Instantiate(wall, new Vector3((x * 900) - 450, 50, (z * 10) - 450), Quaternion.identity);
            }
        }

        for (int z = 0; z < 2; z++)
        {
            for (int x = 0; x < GridX - 5; x += 5)
            {
                if (x != 45)
                {
                    Instantiate(wall, new Vector3((x * 10) - 450, 50, (z * 900) - 450), Quaternion.Euler(0, 90, 0));
                }

            }
        }

        //Actual Maze
        for (int x = 0; x < GridX - 50; x += 10)
        {
            for (int z = 0; z < GridZ - 50; z += 10)
            {
                Instantiate(WallCombo[Random.Range(0,2)], new Vector3((x * 18) - 675, 45, (z * 18) - 675), Quaternion.identity);

                float EnemyChance = Random.Range(1, 101);
                if (EnemyChance > 75)
                {
                    Instantiate(Enemy, new Vector3((x * 18) -360, 5.5f, (z * 18) -360), Quaternion.identity);
                }
            }
        }


        //for (int x = 0; x < GridX - 50; x += 10)
        //{
        //    for (int z = 0; z < GridZ - 50; z += 10)
        //    {
        //        Instantiate(SectionTest[0], new Vector3((x * 18) - 675, 50, (z * 18) - 675), Quaternion.identity);
        //    }
        //}

        //for (int x = 0; x < GridX - 50; x += 10)
        //{
        //    for (int z = 0; z < GridZ - 50; z += 10)
        //    {
        //        Instantiate(SectionTest[0], new Vector3((x * 18) - 720, 40, (z * 18) - 710), Quaternion.identity);
        //    }
        //}
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
