using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Door : MonoBehaviour
{
    public static string SpawnPoint;
    [SerializeField] private string sceneToLoad;
    [SerializeField] private string spawnPoint;
    public void LoadTargetScene()
    {
        SceneManager.LoadScene(sceneToLoad);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {

        if (other.gameObject.CompareTag("Player"))
        {
            SpawnPoint = spawnPoint;
            LoadTargetScene();
        }

    }

}
