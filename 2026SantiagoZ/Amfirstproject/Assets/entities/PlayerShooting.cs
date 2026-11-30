using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerShoot : MonoBehaviour
{
    public GameObject Bullet;
    public float bulletSpeed = 10;
    public int Ammo = 20;
    public TMP_Text text;

    void Start()
    {
        text.text = "Ammo:" + Ammo;
    }

    void OnFoo(InputValue value)
    {
        Debug.Log("foo");
    }
    public void OnAttack(InputValue value)
    {
        Debug.Log("shoot");
        //check to see if we have ammo to be able to shoot
        //we also want to check to make sure the game is unpaused before we shoot
        //we can use 88 
        if (Ammo > 0)
        {

            //set my ammo text
            Ammo -= 1;
            text.text = "Ammo: " + Ammo;
            Debug.Log("BANG!");
            //when I push the attack button, I want to spawn in a bullet
            //I also want to push the bullet in the direction of the mouse
            //I also want to destroy the bullet after a period of time, so it doesn't live forever
            GameObject shot = Instantiate(Bullet, transform.position, Quaternion.identity);
            //find where the mouse is on the screen
            Vector3 mousePos = Mouse.current.position.ReadValue();
            //need to convert from pixel cordinates to world position in the game
            mousePos = Camera.main.ScreenToWorldPoint(mousePos);
            Debug.Log(mousePos);
            mousePos.z = 0;
            //destination - starting position to calculate the vector from the player to the mouse
            Vector3 shootDir = mousePos - transform.position;
            shootDir.Normalize();
            //push the bullet in the direction calculated
            //CHALLENGE:
            //Make it so the bullets go faster, but still maintain a consistant velocity
            //Try to get Enemy Health that will reduce when hit by a bullet
            shot.GetComponent<Rigidbody2D>().linearVelocity = shootDir;
            Destroy(shot, 3f);
        }
    }
    void OnAttack()
    {
        Debug.Log("foo");
    }

}
