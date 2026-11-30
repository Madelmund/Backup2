using UnityEngine;

public class CustomFunction : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Levelup();
    }

    // Update is called once per frame
    void Update()
    {
        Levelup();
    }
    //I can create my own custom function right here
    int xp = 10000;
    int level = 1;
    void Levelup()
    {
        //when we level up, we increase our player level if xp is high enough, then reduce xp
        //two variables we really care about: Xp and level (maybe: xp cap, stats, etc)
        if(xp >= 100)
        {
            //increase level, reset xp
            level = level + 1;
            //level++;
            //level+=1:
            xp = xp - 100;
            Debug.Log("DING! You leveled up! Congrats"); 
        }
    }
}
