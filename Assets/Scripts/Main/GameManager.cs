using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour 
{
    /// <summary>
    /// public static GameManager instance;
    /// </summary>
    static GameManager instance;
    private void Awake() {
        if (instance == null) {
            Debug.Log("Creating new game manager singleton");
            instance = this;
            DontDestroyOnLoad(gameObject);
        } else if ( instance != this ) {
            Debug.Log("There's already a game manager singleton - destroying new manager");
            Destroy(this);
        }
    }



    public static GameManager Instance => instance;


    // the eveything dont work correctly yet because of the destroy replace bug check with one of the PF teachers

    //Time
    //S1
    //public float TimeSpentInMazeZ { get; private set; } // property
    //public static float TimeSpentInMaze;
    private float TimeSpentInMaze;


    private TMP_Text InGameTimeText;
    //S2
    private TMP_Text timeText;
    private float min;
    private float sec;

    //seperat sec and min for in game
    private float InGameMin;
    private float InGameSec;

    private TMP_Text distanceToFinish;
    private float Distance;

    private TMP_Text StagesTillBossAppearsText;


    //MazeCount
    private TMP_Text MazeResultText;
    //[HideInInspector] 
    public int MazeCount = 0;
    [HideInInspector] public int FinishedMazes = 0;
    [HideInInspector] public int FailedMazes = 0;
    //public static int MazeCount = 0;
    //public static int FinishedMazes = 0;
    //public static int FailedMazes = 0;

    //Stage
    [HideInInspector] public int Stage = 1;
    [HideInInspector] public int BossStage;

    //public static int Stage = 1;
    //public static int BossStage;

    //Scene Number
    [HideInInspector] public int SceneNumber;
    //still double check if this^ works
    //public static int SceneNumber;

    //Difficulty Shit
    [HideInInspector] public int EnemySpawnMult = 0;
    [HideInInspector] public int PowerUpSpawnMult = 20;

    //public static int EnemySpawnMult = 0;
    //public static int PowerUpSpawnMult = 20;

    //enemies
    public GameObject[] Enemy;
    public GameObject[] BossEnemies;

    //player
    private GameObject Player;
    private Transform playerTransform;

    //finishes
    /*[SerializeField]*/ private GameObject[] Finishes;
    /*[SerializeField]*/ private List<Transform> finishTransforms = new List<Transform>();

    //Game Pause
    public bool GamePaused = false;
    //still double check if this^ works
    //public static bool GamePaused = false;
    private GameObject SettingsMenu;
    [HideInInspector] public bool settingMenuDeactivated = false;
    [HideInInspector] public TMP_Text MazeSizeText;

    //Audio
    public AudioMixer MasterVolume;
    public float SavedVolume;
    //public static float SavedVolume;

    //settings menu reset
    [HideInInspector] public bool GetSettingsMenu = true;
    void Start()
    {
        Instance.SceneNumber = SceneManager.GetActiveScene().buildIndex;

        if (Instance.SceneNumber == 1)
        {
            MasterVolume.SetFloat("MusicVolume", Instance.SavedVolume);
            Instance.TimeSpentInMaze = 0;
            Debug.Log("Maze Count = " + Instance.MazeCount + "+1");
            Instance.MazeCount++;
            Debug.Log("Maze Count = " + Instance.MazeCount);

            UpdateMazeSizeMultText();
        }
        else if (Instance.SceneNumber == 2)
        {
            Debug.Log("second start is run");
            MasterVolume.GetFloat("MusicVolume", out float Volume);
            Instance.SavedVolume = Volume;
            MasterVolume.SetFloat("MusicVolume", 0);
            //Time
            CalculateTime();
            timeText.text = "you did it in " + min + " minutes and " + sec + " seconds";
            //Count
            MazeResultText.text = "you have played: \n" +
                  Instance.MazeCount + " mazes\n" +
                  Instance.FinishedMazes + " finished\n" +
                  Instance.FailedMazes + " failed";
        }
        else
        {
            MasterVolume.GetFloat("MusicVolume", out float Volume);
            Instance.SavedVolume = Volume;
            MasterVolume.SetFloat("MusicVolume", 0);
        }
    }

    void Update()
    {
        Instance.SceneNumber = SceneManager.GetActiveScene().buildIndex;

        Debug.Log("scene number = " + Instance.SceneNumber);
        if (Instance.SceneNumber == 1)
        {
            GatherSceneObjects(1);

            //if (Instance.GamePaused != true)
            //{
                
            //    if (SettingsMenu.activeSelf != false)
            //    {
            //        SettingsMenu.SetActive(false);
            //    }
            //}

            switch (Instance.GamePaused)
            {
                case true:
                    SettingsMenu.SetActive(true);
                    Instance.settingMenuDeactivated = false;
                    break;
                case false:
                    if (Instance.settingMenuDeactivated == false)
                    {
                        SettingsMenu.SetActive(false);
                        Instance.settingMenuDeactivated = true;
                    }
                    Instance.TimeSpentInMaze += Time.deltaTime;
                    TimerTextInGame();
                    break;

            }

            GetClosestFinish();
            DistanceToFinishText();
            StagesTillBossAppears();

            if (Input.GetKeyDown(KeyCode.Tab))
            {
                //Debug.Log("tab pressed");
                DevStageChange();
                Instance.GamePaused = false;
                //Instance.GetSettingsMenu = true;
                GatherSceneObjects(1);
            }
            else if (Input.GetKeyDown(KeyCode.F11))
            {
                DevSpawnEnemy();
            }
            else if (Input.GetKeyDown(KeyCode.F12)) 
            { 
                DevSpawnBossEnemy();
            } 
            else if (Input.GetKeyDown(KeyCode.Escape))
            {
                switch (Instance.GamePaused)
                {
                    case true:
                        Instance.GamePaused = false; // maybe: Time.timeScale
                        //SettingsMenu.SetActive(false);
                        break;
                    case false:
                        Instance.GamePaused = true;
                        //SettingsMenu.SetActive(true);
                        break;

                }
            }
        }
        else if (Instance.SceneNumber == 2) 
        {
            int i = 0;
            if (i < 1)
            {
                GatherSceneObjects(2);

                MasterVolume.GetFloat("MusicVolume", out float Volume);
                Instance.SavedVolume = Volume;
                MasterVolume.SetFloat("MusicVolume", 0);
                //Time
                CalculateTime();
                timeText.text = "you did it in " + min + " minutes and " + sec + " seconds";
                min = 0;
                sec = 0;
                //Count
                MazeResultText.text = "you have played: \n" +
                      Instance.MazeCount + " mazes\n" +
                      Instance.FinishedMazes + " finished\n" +
                      Instance.FailedMazes + " failed";
            }
        }
    }

    public void CalculateTime()
    {
        sec = Instance.TimeSpentInMaze;

        while (sec >= 60)
        {
            sec -= 60;
            min += 1;
        }

        sec = Mathf.Round(sec);
    }

    void TimerTextInGame()
    {
        InGameSec = Instance.TimeSpentInMaze;

        while (InGameSec >= 60)
        {
            InGameSec -= 60;
            InGameMin++;
        }

        InGameSec = Mathf.Round(InGameSec);
        InGameTimeText.text = InGameMin + "m : " + InGameSec + "s";

        InGameSec = 0;
        InGameMin = 0;
    }

    void GetClosestFinish()
    {
        Vector3 PT = playerTransform.position;
        Vector3 FT1 = finishTransforms[0].position;
        Vector3 FT2 = finishTransforms[1].position;
        float Distance1 = Vector3.Distance(PT, FT1);
        float Distance2 = Vector3.Distance(PT, FT2);

        if (Distance1 < Distance2) 
        { 
            Distance = Distance1;
        }
        else
        {
            Distance = Distance2;
        }
    }

    void DistanceToFinishText()
    {
        distanceToFinish.text = "Distance toward the exit = " + Math.Round(Distance);
    }
    
    void StagesTillBossAppears()
    {
        float BossAppearsIn = 5 - (Instance.Stage % 5);
        if (BossAppearsIn == 5)
        {
            BossAppearsIn = 0;
        }
        StagesTillBossAppearsText.text = "Stages until a boss appears:" + (BossAppearsIn);
    }

    public void MazeSizeMultPlus1()
    {
        BetterMazeMaker.ChangeMazeMult++;
        UpdateMazeSizeMultText();
    }
    public void MazeSizeMultMinus1()
    {
        BetterMazeMaker.ChangeMazeMult--;
        UpdateMazeSizeMultText();
    }


    void UpdateMazeSizeMultText()
    {
        MazeSizeText.text = "The maze will be multiplied by " + BetterMazeMaker.ChangeMazeMult + " in size when you enter the next stage \n(default 1 = 5x5 maze)";
    }

    void GatherSceneObjects(int i)
    {
        switch (i)
        {
            case 1:
                Player = GameObject.FindGameObjectWithTag("Player");
                if (Player != null)
                {
                    playerTransform = Player.transform;
                }

                Finishes = GameObject.FindGameObjectsWithTag("Finish");
                if (Finishes != null)
                {
                    finishTransforms.Clear();
                    for (int j = 0; j < Finishes.Length; j++)
                    {
                        Debug.Log("trying to set finish transform " + j + " to finishes.transform" + j);
                        finishTransforms.Add(Finishes[j].transform);
                    }
                }

                InGameTimeText = GameObject.FindGameObjectWithTag("MainTimeText").GetComponent<TMP_Text>();
                distanceToFinish = GameObject.FindGameObjectWithTag("DistanceText").GetComponent<TMP_Text>();
                StagesTillBossAppearsText = GameObject.FindGameObjectWithTag("BossStageText").GetComponent<TMP_Text>();

                if (Instance.GetSettingsMenu == true)
                {
                    SettingsMenu = GameObject.FindGameObjectWithTag("SettingsMenu");
                    MazeSizeText = GameObject.FindGameObjectWithTag("MainMazeSizeText").GetComponent<TMP_Text>();
                    //SettingsMenu.SetActive(false);
                    Instance.GetSettingsMenu = false;
                }
                break;

            case 2:
                timeText = GameObject.FindGameObjectWithTag("EndTimeText").GetComponent<TMP_Text>();
                MazeResultText = GameObject.FindGameObjectWithTag("EndMazeText").GetComponent<TMP_Text>();
                break;
        }
    }

    public void ToMainScene()
    {
        Instance.GamePaused = false;
        Instance.GetSettingsMenu = true;
    }

    public static void DevStageChange()
    {
        Instance.Stage += 1;
        Instance.FinishedMazes++;
        Instance.EnemySpawnMult++;
        Instance.PowerUpSpawnMult--;

        //boss stage management
        if (Instance.Stage % 5 == 0)
        {
            Instance.BossStage = 1;
            Debug.Log("Boss Instance.Stage Activated its now = " + Instance.BossStage);
        }
        else
        {
            Instance.BossStage = 0;
        }
        //
        Debug.Log("the stage changed to " + Instance.Stage + " by dev key");
        SceneManager.LoadScene(1);
    }

    public void DevSpawnEnemy()
    {
        Vector3 playPos = playerTransform.position;
        float xPos = playPos.x;
        float yPos = playPos.y;
        float zPos = playPos.z;
        Instantiate(Enemy[UnityEngine.Random.Range(0, Enemy.Length)], new Vector3(xPos, yPos, zPos + 8), Quaternion.identity);
    }

    public void DevSpawnBossEnemy()
    {
        Vector3 playPos = playerTransform.position;
        float xPos = playPos.x;
        float yPos = playPos.y;
        float zPos = playPos.z;
        Instantiate(BossEnemies[UnityEngine.Random.Range(0, BossEnemies.Length)], new Vector3(xPos, yPos, zPos + 16), Quaternion.identity);
    }
}
