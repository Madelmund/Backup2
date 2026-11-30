using TMPro;
using UnityEngine;

public class Pickups : MonoBehaviour
{
    public GameObject Penny;
    public GameObject Nickle;
    public static int coins = 0;
    public static int MaxCoins = 100;
    public TMP_Text text;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        text.text = ":" + coins;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Penny"))
        {
            coins += 1;
            if (coins > MaxCoins)
            {
                coins = MaxCoins;
            }
            text.text = ": " + coins;
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.CompareTag("Nickle"))
        {
            coins += 5;
            if (coins > MaxCoins)
            {
                coins = MaxCoins;
            }
            text.text = ": " + coins;
            Destroy(collision.gameObject);

        }

    }

}
