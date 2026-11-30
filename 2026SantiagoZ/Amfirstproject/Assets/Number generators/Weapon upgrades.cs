using UnityEngine;
public class WeaponUpgrades : MonoBehaviour
{


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SwordUpgrades();
    }

    // Update is called once per frame
    void Update()
    {
        SwordUpgrades();
    }
    public int coins = 200;
    public int swordlevel = 1;
    void SwordUpgrades()
    {
        if (coins > 49)
        {
            swordlevel += 1;
            coins -= 50;
            Debug.Log("Sword upgraded!!");
        }
        else if(coins < 49)
        {
            Debug.Log("Requires more coins to upgrade");
        }
    }
}
