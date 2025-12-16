using UnityEngine.SceneManagement;
using UnityEngine;

public class BetterMazeMaker : MonoBehaviour
{
    //SpawnParents
    public Transform WallParent;
    public Transform MazeParent;
    public Transform PlayerParent;
    public Transform EnemiesParent;
    public Transform FinishesParent;
    public Transform PowerUpsParent;

    public GameObject wall;
    public GameObject Finish;
    public GameObject Player;
    public GameObject[] PowerUps;

    //Maybe changing this to private because of breakage when you change this;
    private int GridXZ = 100;
    //
    public GameObject[] WallCombo;

    public GameObject[] Enemy;
    public GameObject[] BossEnemies;

    private int GridOffset;
    private int WallHeight = 50;
    private float EnemyHeight = 5.5f;
    private int PlayerHeight = 3;

    //MazeChangerMult
    public static int ChangeMazeMult = 1;

    private void Awake()
    {
        GridOffset = GridXZ * 10;
        GridOffset *= ChangeMazeMult;
    }
    void Start()
    {
        MakeMazeTestNew();
    }
    void MakeMazeTestNew()
    {
        //BorderWalls
        for (int x = 0; x < 2; x++)
        {
            for (int z = 0; z < (GridXZ) * ChangeMazeMult + 5; z += 5)
            {
                Instantiate(wall, new Vector3((x * GridOffset) - (GridOffset / 2), WallHeight, (z * 10) - (GridOffset / 2)), Quaternion.identity, WallParent);
            }
        }

        for (int z = 0; z < 2; z++)
        {
            for (int x = 0; x < (GridXZ) * ChangeMazeMult + 5; x += 5)
            {
                if (x != GridXZ / 2 * ChangeMazeMult)
                {
                    Instantiate(wall, new Vector3((x * 10) - (GridOffset / 2), WallHeight, (z * GridOffset) - (GridOffset / 2)), Quaternion.Euler(0, 90, 0), WallParent);
                }
                else
                {
                    Instantiate(Finish, new Vector3((x * 10) - (GridOffset / 2), -.9f, (z * GridOffset) - (GridOffset / 2)), Quaternion.identity, FinishesParent);
                }

            }
        }

        //Actual Maze

        //removed grid - 50
        for (int x = 0; x < (GridXZ / 2) * ChangeMazeMult - 5; x += 10)  // Hardcoded numbers :-( 
        {
            for (int z = 0; z < (GridXZ / 2) * ChangeMazeMult - 5; z += 10)
            {
                // Hardcoded numbers :-( 
                // Would be great if your code works for any room size (or even position!) :-)

                // from .9 to 1 and 18 to 20

                // changing x * 20 and z distance between wallcombos

                // deleting the ofsetss ... vector3 (x - Ofset,y,z - ofset)
                //now testing - 30 && - 50

                //testing y 45 to 50
                Instantiate(WallCombo[Random.Range(0, WallCombo.Length)], new Vector3((x * 20) - GridOffset / 2 - GridXZ / 2, WallHeight - 5, (z * 20) - GridOffset / 2 - GridXZ / 2), Quaternion.identity, MazeParent);

                if (x == 20 * ChangeMazeMult && z == 20 * ChangeMazeMult)
                {
                    Instantiate(Player, new Vector3((x * 20) - GridOffset / 2 + GridXZ, PlayerHeight, (z * 20) - GridOffset / 2 + GridXZ), Quaternion.identity, PlayerParent);
                    //Instantiate(Player, new Vector3((x * 27.5f) - GridOffset / 2 - GridXZ / 2, 3, (z * 27.5f) - GridOffset / 2 - GridXZ / 2), Quaternion.identity);
                }

                //PowerUps
                float PowerUpChance = Random.Range(1, 101);
                if (PowerUpChance >= 100 /*0 testing purposes*/  - 5 * GameManager.Instance.PowerUpSpawnMult)
                {
                    if (!(x == 20 * ChangeMazeMult && z == 20 * ChangeMazeMult))
                    {
                        Instantiate(PowerUps[Random.Range(0, PowerUps.Length)], new Vector3((x * 20) - GridOffset / 2 + GridXZ, PlayerHeight, (z * 20) - GridOffset / 2 + GridXZ), Quaternion.identity, PowerUpsParent);
                    }
                }

                //Enemies

                //Deleting enemy offset Vector3 - enemyoffset
                if (GameManager.Instance.BossStage == 1)
                {
                    if (!(x == 20 * ChangeMazeMult && z == 20 * ChangeMazeMult))
                    {

                        Instantiate(BossEnemies[Random.Range(0, BossEnemies.Length)], new Vector3((x * 20) - GridOffset / 2 + GridXZ, EnemyHeight, (z * 20) - GridOffset / 2 + GridXZ), Quaternion.identity, EnemiesParent);
                    }
                }
                else
                { 
                    float EnemyChance = Random.Range(1, 101);
                    if (EnemyChance >= 75 /*0 testing purposes*/  - 5 * GameManager.Instance.EnemySpawnMult)
                    {
                        if (!(x == 20 * ChangeMazeMult && z == 20 * ChangeMazeMult))
                        {
                            Instantiate(Enemy[Random.Range(0, Enemy.Length)], new Vector3((x * 20) - GridOffset / 2 + GridXZ, EnemyHeight, (z * 20) - GridOffset / 2 + GridXZ), Quaternion.identity, EnemiesParent);
                        }
                    }
                }
            }
        }
    }
}
