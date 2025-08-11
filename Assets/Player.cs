using System;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Windows;
using Input = UnityEngine.Input;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;

public class Player : MonoBehaviour
{
    // Start is called before the first frame update

    public int maxHealth = 100;
    public int currentHealth;

    public Healthbar healthBar;

    private int jumps;
    public int maxJumps = 2;
    private float moveforce = 6f;

    private float jumpforce = 6f;

    private float movementx;

    private Rigidbody2D mybody;

    private SpriteRenderer sr;

    private Animator anim;
    private string run_anim = "run";
    private string jump_anim = "jump";
    private string attack_anim = "attack";

    public float speed = 5f;
    private bool Counterr = true;
    private bool Counter2 = true;
    private bool isgrounded = true;
    private string ground_tag = "ground";

    private Vector3 respawnPoint;
    public GameObject fallDetector;


    private bool isDashing = false;
    public float dashSpeed = 10f;
    public float dashTime = 0.5f;


    void Awake()
    {
        mybody = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }


    void Start()
    {
        currentHealth = maxHealth;
        healthBar.SetMaxHealth(maxHealth);

        respawnPoint = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        speedy();
        AAttack();
        PlayerJump();
        PlayerMoveKeyboard();
        AnimatePlayer();
        PlayerDash();
        fallDetector.transform.position = new Vector2(transform.position.x, fallDetector.transform.position.y);
    }



    void PlayerMoveKeyboard()
    {
      
        Vector3 newPosition = transform.position + new Vector3(movementx, 0f, 0f) * moveforce * Time.deltaTime;

        // Check for collision with walls
        Vector2 start = transform.position;
        Vector2 end = newPosition;

        RaycastHit2D[] hits = Physics2D.LinecastAll(start, end);

        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider.CompareTag("wall_right") && movementx > 0)
            {
                // If there is a collision with the right wall and moving right, don't move the player
                return;
            }
            if (hit.collider.CompareTag("wall_left") && movementx < 0)
            {
                // If there is a collision with the left wall and moving left, don't move the player
                return;
            }
        }

        // Move the player if there is no collision
        transform.position = newPosition;
    }





    void speedy()
    {
        if (Input.GetKey(KeyCode.D) && Input.GetKey(KeyCode.RightShift))
        {
            moveforce = 20f;
        }
        if (Input.GetKey(KeyCode.A) && Input.GetKey(KeyCode.RightShift))
        {
            moveforce = 20f;
        }
    }




    void AnimatePlayer()
    {
        if (movementx > 0)//right
        {
            anim.SetBool("run", true);

            if (Counter2 == false)
            {

                transform.eulerAngles = new Vector3(
         transform.eulerAngles.x,
         transform.eulerAngles.y + 180,
         transform.eulerAngles.z);

                Counter2 = true;
                //sr.flipX = false;
            }
        }

        else if (movementx < 0)// left
        {
            anim.SetBool("run", true);

            if (Counter2 == true)
            {

                transform.eulerAngles = new Vector3(
         transform.eulerAngles.x,
         transform.eulerAngles.y + 180,
         transform.eulerAngles.z);

                Counter2 = false;
                //sr.flipX = false;
            }


        }
        else
        {
            anim.SetBool("run", false);
        }

    }
    void AAttack()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            anim.SetBool("attack", true);
        }
        else
        {
            anim.SetBool("attack", false);
        }
    }


    void PlayerJump()
    {
        if (Input.GetButtonDown("Jump"))
        {
            if (jumps > 0)
            {
                mybody.AddForce(new Vector2(0f, jumpforce), ForceMode2D.Impulse);
                isgrounded = false;
                jumps = jumps - 1;
                anim.SetBool("jump", true);
            }
            if (jumps == 0)
            {
                return;
            }
        }


    }




    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(ground_tag))
        {
            jumps = maxJumps;
            isgrounded = true;
            moveforce = 6F;
            anim.SetBool("jump", false);
        }

    }



    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "FallDetector")
        {
            transform.position = respawnPoint;
        }
        if (collision.tag == "level2")
        {
            SceneManager.LoadScene("level2");
        }
        if (collision.tag == "tof")
        {
            SceneManager.LoadScene("zenariobeforeved");
        }
    }




    void PlayerDash()
    {

        if (Input.GetButtonDown("Fire1"))
        {
            StartCoroutine(Dash());
        }
    }

    IEnumerator Dash()
    {
        isDashing = true;

        // Store the current velocity
        Vector2 originalVelocity = mybody.velocity;

        // Apply the dash velocity only on the x-axis
        mybody.velocity = new Vector2(originalVelocity.x > 0 ? dashSpeed : -dashSpeed, originalVelocity.x);

        // Wait for the specified dash time
        yield return new WaitForSeconds(dashTime);

        // Reset the velocity to the original velocity
        mybody.velocity = originalVelocity;

        // Reset the dash flag
        isDashing = false;
    }



 

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        healthBar.SetHealth(currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        // Perform actions for player's death, e.g., disable controls, play death animation, etc.
        SceneManager.LoadScene("mainmenu");
        // You can add more actions here as needed.
    }


}
















