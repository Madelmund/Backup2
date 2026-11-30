using UnityEngine;

public class random : MonoBehaviour
{
    internal static int Next(int v1, int v2)
    {
        throw new System.NotImplementedException();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int r = 0;
        //Random.Range for integers is exclusive on the min,
        //exclusive omn the maz. so (1,100) can give value from 1-99
        r = Random.Range(1, 101);
        Debug.Log(r);
        //floats using Random.Range are inclusive on the min AND the max
        //so (1f, 100f) can give any value from 1.0-100.0
        float rand = Random.Range(1f, 100f);
        Debug.Log(rand);
        if(rand > 50f)
        {
            Debug.Log("Special loot drop!");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
