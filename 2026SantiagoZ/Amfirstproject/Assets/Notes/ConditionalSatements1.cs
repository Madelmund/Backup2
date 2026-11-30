using UnityEngine;

public class Conditinoal : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //if statement check to see if a value is true or false
        //if the value is false, the contained code is executed
        //if the value is false, the code is skipped
        if (false)
        {
            //this code will be run if the condition is true
            Debug.Log("This code is running");
        }
        int health = 0;
        if (health > 0)
        {
            Debug.Log("I'm alive!");
        }
        if (health <= 0)
        {
            Debug.Log("I'm dead!");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
