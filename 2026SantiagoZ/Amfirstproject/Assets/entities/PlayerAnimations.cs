using UnityEngine;

public class PlayerAnimations : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 vel = GetComponent<Rigidbody2D>().linearVelocity;
        vel.Normalize();
        float xInput = vel.x;
        float yInput = vel.y;
        //tell the animator component the values for x, and y
        GetComponent<Animator>().SetFloat("x", xInput);
        GetComponent<Animator>().SetFloat("y", yInput);
    }
}
