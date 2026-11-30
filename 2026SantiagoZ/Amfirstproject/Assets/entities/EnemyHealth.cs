using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public GameObject Penny;
    public GameObject Nickle;
    public GameObject Fullheart;
    public int health = 2;
    public int Itemchance = 0;

    //if enemy is hit by a bullet, reduce its health
    //if enemy health gets too low, they should die

    //this function doesn't run if the collider is set to trigger

    //this function DOES run if the collider is set to trigger
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log(collision.gameObject.name);

        // If the enemy hits a bullet (or player)
        if (collision.gameObject.tag == "Player")
        {
            Debug.Log("Hit!");
            health -= 1;

            // If enemy health gets too low, destroy them
            if (health <= 0)
            {
                Itemchance = Random.Range(1, 20);
                Debug.Log(Itemchance);


                if (Itemchance <= 3)
                {
                    Debug.Log("item dropped");
                    GameObject droppedNickle = Instantiate(Nickle, transform.position, Quaternion.identity, null);

                    Collider2D enemyCollider = GetComponent<Collider2D>();
                    Collider2D NickleCollider = droppedNickle.GetComponent<Collider2D>();
                    if (enemyCollider != null && NickleCollider != null)
                    {
                        Physics2D.IgnoreCollision(enemyCollider, NickleCollider);
                    }

                    GameObject playerObj = GameObject.FindWithTag("Player");
                    Rigidbody2D CoinsRB = droppedNickle.GetComponent<Rigidbody2D>();

                    if (CoinsRB != null && playerObj != null)
                    {
                        Vector2 pushDirection = (transform.position - playerObj.transform.position).normalized;
                        // Example push force: uncomment and adjust strength if you want to push it
                        // heartRB.AddForce(pushDirection * 5f, ForceMode2D.Impulse);
                    }
                }
                else if (Itemchance <= 6)
                {
                    Debug.Log("item dropped");
                    GameObject droppedPenny = Instantiate(Penny, transform.position, Quaternion.identity, null);

                    Collider2D enemyCollider = GetComponent<Collider2D>();
                    Collider2D CoinsCollider = droppedPenny.GetComponent<Collider2D>();
                    if (enemyCollider != null && CoinsCollider != null)
                    {
                        Physics2D.IgnoreCollision(enemyCollider, CoinsCollider);
                    }

                    GameObject playerObj = GameObject.FindWithTag("Player");
                    Rigidbody2D CoinsRB = droppedPenny.GetComponent<Rigidbody2D>();

                    if (CoinsRB != null && playerObj != null)
                    {
                        Vector2 pushDirection = (transform.position - playerObj.transform.position).normalized;
                        // Example push force: uncomment and adjust strength if you want to push it
                        // heartRB.AddForce(pushDirection * 5f, ForceMode2D.Impulse);
                    }
                }

                else if (Itemchance <= 8)
                {
                    Debug.Log("item dropped");
                    GameObject droppedHealth = Instantiate(Fullheart, transform.position, Quaternion.identity, null);

                    Collider2D enemyCollider = GetComponent<Collider2D>();
                    Collider2D heartCollider = droppedHealth.GetComponent<Collider2D>();
                    if (enemyCollider != null && heartCollider != null)
                    {
                        Physics2D.IgnoreCollision(enemyCollider, heartCollider);
                    }

                    GameObject playerObj = GameObject.FindWithTag("Player");
                    Rigidbody2D heartRB = droppedHealth.GetComponent<Rigidbody2D>();

                    if (heartRB != null && playerObj != null)
                    {
                        Vector2 pushDirection = (transform.position - playerObj.transform.position).normalized;
                        // Example push force: uncomment and adjust strength if you want to push it
                        // heartRB.AddForce(pushDirection * 5f, ForceMode2D.Impulse);
                    }
                }
                Destroy(gameObject);
            }
        }
    }
}
