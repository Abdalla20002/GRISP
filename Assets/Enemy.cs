using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int health = 100;
    public GameObject deathEffect;
    public int damageAmount = 10; // Define the damage amount the enemy deals

    public float speed;
    public int startingPoint;
    public Transform[] points;
    public float chaseRange = 5f; // Range within which the enemy starts chasing the player
    public float attackRange = 1f; // Range within which the enemy attacks the player

    private int i;
    private Transform player;
    private bool isChasing = false;

    // Start is called before the first frame update
    void Start()
    {
        transform.position = points[startingPoint].position;
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    // Update is called once per frame
    void Update()
    {
        if (player == null)
            return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer <= chaseRange)
        {
            isChasing = true;
        }
        else if (distanceToPlayer > chaseRange)
        {
            isChasing = false;
        }

        if (isChasing)
        {
            ChasePlayer();
        }
        else
        {
            MoveBetweenPoints();
        }

        if (distanceToPlayer <= attackRange)
        {
            AttackPlayer();
        }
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

    void ChasePlayer()
    {
        transform.position = Vector2.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
    }

    void AttackPlayer()
    {
        Player playerScript = player.GetComponent<Player>();
        if (playerScript != null)
        {
            playerScript.TakeDamage(damageAmount);
        }
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        // Instantiate(deathEffect, transform.position, Quaternion.identity);
        Destroy(gameObject);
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
    private void OnDrawGizmosSelected()
    {
        // Draw the chase range in blue
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, chaseRange);

        // Draw the attack range in red
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }

}
