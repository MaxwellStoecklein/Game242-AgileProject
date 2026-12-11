using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Cleaner : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        List<GameObject> objects = new List<GameObject>();
        foreach (var sceneObj in GetComponents<Transform>())
        {
            if (sceneObj.gameObject != this.gameObject)
            {
                Destroy(sceneObj.gameObject);
            }
        }

        SceneManager.LoadScene("InitScene");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
