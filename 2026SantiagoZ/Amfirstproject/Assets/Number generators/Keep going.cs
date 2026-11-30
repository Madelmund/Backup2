using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class Keepgoing : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int score = 0;
        score = Random.Range(1, 201);
        Debug.Log(score);
        if (score > 100)
        {
            Debug.Log("Reward Unlocked");
        }
        if (score < 100)
        {
            Debug.Log("Keep playing");
        }
    }
    private int value = 0;
    // Update is called once per frame
    void Update()
    {
       
    }
}
