using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SwitchScene : MonoBehaviour
{
    public int SceneNumberChange;
    public void DoSwitchScene()
    {
        SceneManager.LoadScene(SceneNumberChange);
        StartCoroutine(InvokeAfterLoaded());

    }

    private IEnumerator InvokeAfterLoaded()
    {
        // Wait until the scene is fully loaded
        yield return null;

        // Wait until GameManager.Instance exists
        while (GameManager.Instance == null)
            yield return null;

        GameManager.Instance.ToMainScene();
    }

}
