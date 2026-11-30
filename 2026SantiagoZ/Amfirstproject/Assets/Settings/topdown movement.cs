using UnityEngine;
using UnityEngine.InputSystem;

public class topdownmovement : MonoBehaviour
{
        //first check for user input to see if we should move
        //user input in type down: checks vertical and horizonal imput
        //w, s should move the player up/down
        //a, d should move the player side to side
        //float moveX = Input.GetAxis("Horizontal");
        //if we have user imput, move the player based on that input
       
    
    public float moveSpeed = 10f;
    public void OnMove(InputValue value)
    {
        //Vector2 is a special variable that stores x, y as floats
        //Debug.Log(value.Get<Vector2>());
        //we need to use this vector2 to make the player move
        //we multiply the input by a speed variable to make us go faster
        //the speed variable depends on the type of game you're making
        GetComponent<Rigidbody2D>().linearVelocity = value.Get<Vector2>() * moveSpeed;

    }
}
