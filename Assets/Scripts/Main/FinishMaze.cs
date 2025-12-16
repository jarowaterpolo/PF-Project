using System.Collections;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class FinishMaze : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            GameManager.Instance.FinishedMazes++;
            GameManager.Instance.EnemySpawnMult++;
            GameManager.Instance.PowerUpSpawnMult--;
            GameManager.Instance.Stage++;
            GameManager.Instance.MazeCount++;

            //boss stage management
            if (GameManager.Instance.Stage % 5 == 0)
            {
                GameManager.Instance.BossStage = 1;
                Debug.Log("Boss Instance.Stage Activated its now = " + GameManager.Instance.BossStage);
            }
            else
            {
                GameManager.Instance.BossStage = 0;
            }
            //
            SceneManager.LoadScene(GameManager.Instance.SceneNumber + 1);
            StartCoroutine(InvokeAfterLoaded());

        }
    }

    private IEnumerator InvokeAfterLoaded()
    {
        // Wait until the scene is fully loaded
        yield return null;

        yield return new WaitForSeconds(1f);

        GameManager.Instance.ToMainScene();
    }
}
