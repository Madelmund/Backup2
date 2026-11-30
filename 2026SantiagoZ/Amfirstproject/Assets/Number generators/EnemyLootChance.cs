using UnityEngine;


public class EnemyLootChance : MonoBehaviour
{
    int AtkDamage = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AtkDamage = Random.Range(1, 201);
        Debug.Log(AtkDamage);
        if (AtkDamage > 100)
        {
            Debug.Log("Enemy defeated");
            int points = 0;
            points = Random.Range(1, 101);
            Debug.Log(points);
            if (points > 90)
            {
                Debug.Log("SPECIAL WEAPON DROPPED");
                Debug.Log("Legendary weapon");
            }
            else if (points > 70 && points < 89)
            {
                Debug.Log("Rare weapon");
            }
            if (points > 40 && points < 69)
            {
                Debug.Log("Normal weapon dropped");
            }
            else if (points > 1 && points < 39)
            {
                Debug.Log("No weapon");

            }
        }
        if (AtkDamage < 100)
        {
            Debug.Log("Higher damage required");
        }
    }
    // Update is called once per frame
    void Update()
    {
       
    }
}
