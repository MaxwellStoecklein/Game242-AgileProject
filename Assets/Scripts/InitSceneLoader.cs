using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class InitSceneLoader : MonoBehaviour
{
    public List<GameObject> toLoad = new List<GameObject>();

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Load();
    }

    IEnumerator Waiter()
    {
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene("WinCondition");
    }

    public void Reload()
    {
        SceneManager.LoadScene("InitScene");
    }
    
    public void Load()
    {
        GameObject tmp;
        foreach (GameObject go in toLoad)
        {
            tmp = Instantiate(go);
        }

        StartCoroutine(Waiter());
    }

    // Update is called once per frame
    void Update()
    {
    }
}
