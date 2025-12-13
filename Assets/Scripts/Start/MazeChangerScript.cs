using TMPro;
using UnityEngine;

public class MazeChangerScript : MonoBehaviour
{
    //Size
    public TMP_Text MazeSize;

    void Start()
    {
        UpdateMazeSizeMultText();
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
        MazeSize.text = "The maze is now multiplied by " + BetterMazeMaker.ChangeMazeMult + " in size \n(default 1 = 5x5 maze)";
    }

}
