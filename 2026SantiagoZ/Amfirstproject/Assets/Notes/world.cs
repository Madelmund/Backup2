using UnityEngine;

public class world : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    { 
        //this is a code comment
        //Debug is a class someone else wrote
        //Degub has a function called log
        //Log receives any cariables in the () and spits it out to the console
        //The end of this line has a ; which marks the end of a single line of code
        Debug.Log("World!");
        //thius is called a variable declaration. We created a new variable
        //First we say what type ofg variables it is, then we name it and set it
        // to a vallue
        int health = 10;
        //after we decalire health. we dont need to say its type anymore
        health = 17;
        health = health + 1;
        //floats hold decimal values, always ends in an f
        float critChance = 0.1f;
        //any operation we can do to a int, we can do to a float
        critChance = critChance + 0.1f;
        string name = "John";
            Debug.Log("Hello, " + name);
        //bools store a true or falacse value, used in alot of logic checks
        bool isDead = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
