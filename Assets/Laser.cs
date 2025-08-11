using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Laser : MonoBehaviour
{
  
    public int damageAmount = 10; // Define the damage amount the enemy deals

    private float speed= 2;
    public int startingPoint;
    public Transform[] points;

    private int i;

    // Start is called before the first frame update
    void Start()
    {
        transform.position = points[startingPoint].position;
    }

    // Update is called once per frame
    void Update()
    {
        MoveBetweenPoints();
    }

    void MoveBetweenPoints()
    {
        if (Vector2.Distance(transform.position, points[i].position) < 0.02f)
        {
            i++;
            transform.eulerAngles = new Vector3(
                transform.eulerAngles.x,
                transform.eulerAngles.y + 180,
                transform.eulerAngles.z);
            if (i == points.Length)
            {
                i = 0;
            }
        }

        transform.position = Vector2.MoveTowards(transform.position, points[i].position, speed * Time.deltaTime);
    }

   

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) // Check if collided with the player
        {
            Player player = other.GetComponent<Player>(); // Get the Player script component
            if (player != null)
            {
                player.TakeDamage(damageAmount); // Deal damage to the player

            }
        }
    }
}
