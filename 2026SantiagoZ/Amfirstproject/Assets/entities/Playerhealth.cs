using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
public class PlayerHealth : MonoBehaviour
{
    public GameObject Fullheart;
    public static int health = 20;
    public static int Maxhealth = 20;
    //the text object we want to update
    public TMP_Text text;
    //when the player hits an enemy
    //reduce the player health
    //then, if health is too low, you die, aka reload the level
    void Start()
    {
        text.text = "Health: " + health;
        //uses static to make sure it doesn't change back when transitioning scenes

        //CHALLENGE
        //update your player collectable code to display how many collectables you have

        //Change player shoot to have a fixed amount of ammo. Display ammo on the canvas, don't shoot if you don't have ammo

    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            Debug.Log("I hit an enemy!");
            health -= 1;
            //update my health text
            text.text = "Health: " + health;

            if (health <= 0)
            {
                Debug.Log("You died!");
                health = Maxhealth;
                Pickups.coins = 0;
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
        if (collision.gameObject.CompareTag("Fullheart"))
        {
            if (health != Maxhealth)
            {
                health += 2;
                Destroy(collision.gameObject);
                if (health > Maxhealth)
                {
                    health = Maxhealth;
                }
            }
 
            text.text = "Health:" + health;
        }
    }
}