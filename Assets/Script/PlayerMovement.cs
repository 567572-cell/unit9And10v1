using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Running")]
    public float forwardSpeed = 10f;    
    public float speedIncrease = 0.1f;  
    public float maxSpeed = 30f;       

    [Header("Lanes")]
    public Transform leftPos;           
    public Transform middlePos;         
    public Transform rightPos;          
    public float laneChangeSpeed = 10f; 

    [Header("Jumping")]
    public float jumpForce = 7f;        // bigger number = higher jump

    [Header("Other Objects")]
    public GameManager gameManager;     // drag the GameManager object here

    Rigidbody rb;
    int lane = 1;          // 0 = left, 1 = middle, 2 = right
    bool isDead = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (isDead) return;

        // Change lane
        if (Keyboard.current.aKey.wasPressedThisFrame && lane > 0)
        {
            lane = lane - 1;
        }
        if (Keyboard.current.dKey.wasPressedThisFrame && lane < 2)
        {
            lane = lane + 1;
        }

        // Jump (only when standing on something)
        if (Keyboard.current.spaceKey.wasPressedThisFrame && IsGrounded())
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }

        // Get faster over time
        forwardSpeed = forwardSpeed + speedIncrease * Time.deltaTime;
        if (forwardSpeed > maxSpeed)
        {
            forwardSpeed = maxSpeed;
        }

        // Fell off the edge
        if (transform.position.y < -5f)
        {
            Die();
        }
    }

    // Physics movement goes in FixedUpdate
    void FixedUpdate()
    {
        if (isDead) return;

        // Work out the X position of the lane we want to be in
        float targetX = middlePos.position.x;
        if (lane == 0) targetX = leftPos.position.x;
        if (lane == 2) targetX = rightPos.position.x;

        // Move sideways towards that lane, keep falling/jumping speed, run forward
        float sideSpeed = (targetX - rb.position.x) * laneChangeSpeed;
        rb.linearVelocity = new Vector3(sideSpeed, rb.linearVelocity.y, forwardSpeed);
    }

    bool IsGrounded()
    {
        // Fire an invisible line 1.1 units down from the middle of the player.
        // If it hits something, the player is standing on the ground.
        return Physics.Raycast(transform.position, Vector3.down, 1.1f);
    }

    // Runs when the player bumps into something solid
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            Die();
        }
    }

    // Runs when the player goes through a trigger (coins)
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Coin"))
        {
            gameManager.AddCoin();
            Destroy(other.gameObject);
        }
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;
        rb.linearVelocity = Vector3.zero;
        rb.isKinematic = true;   // freezes the player where they are
        gameManager.GameOver();
    }
}