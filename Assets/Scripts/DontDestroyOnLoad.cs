using UnityEngine;

public class DontDestroyOnLoad : MonoBehaviour
{
    //static DontDestroyOnLoad instance;

    //private void Awake()
    //{
    //    if (instance == null)
    //    {
    //        instance = this;
    //    }
    //    else
    //    {
    //        Destroy(this);
    //    }
    //}

    //public static DontDestroyOnLoad Instance => instance;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DontDestroyOnLoad(gameObject.transform.root);
    }
}
