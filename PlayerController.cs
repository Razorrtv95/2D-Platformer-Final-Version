using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{

    public float speed = 5.0f;
    public float jumpSpeed = 8.0f;
    private float direction = 0f;
    private Rigidbody2D player;

    public Transform groundCheck;
    public float groundCheckRadius;
    public LayerMask groundLayer;
    private bool isTouchingGround;
    private Animator playerAnimation;

    public Vector3 respawnPoint;
    public GameObject fallDetector;
    public TextMeshProUGUI scoreText;

    public HealthBar healthBar;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GetComponent<Rigidbody2D>();
        playerAnimation = GetComponent<Animator>();
        respawnPoint = transform.position;
        scoreText.text = "Score: " + Scripting.totalScore;
    }

    // Update is called once per frame
    void Update()
    {
        isTouchingGround = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        direction = Input.GetAxis("Horizontal");


        if (direction > 0f)
        {
            player.linearVelocity = new Vector2(direction * speed, player.linearVelocity.y);
            transform.localScale = new Vector2(0.435036f, 0.4866289f);
        }

        else if (direction < 0f)
        {
            player.linearVelocity = new Vector2(direction * speed, player.linearVelocity.y);
            transform.localScale = new Vector2(-0.435036f, 0.4866289f);
        }
        else
        {
            player.linearVelocity = new Vector2(0, player.linearVelocity.y);
        }

        if (Input.GetButtonDown("Jump") && isTouchingGround)
        {
            player.linearVelocity = new Vector2(player.linearVelocity.x, jumpSpeed);
            SoundEffectManager.Play("Jump");
        }

        playerAnimation.SetFloat("SpeedX", Mathf.Abs(player.linearVelocity.x));
        playerAnimation.SetBool("OnGroundX", isTouchingGround);

        // fallDetector.transform.position = new Vector2(transform.position.x, fallDetector.transform.position.y);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.tag == "FallDetector")
        {
            SoundEffectManager.Play("Lose");
            transform.position = respawnPoint;
        }

        else if (collision.tag == "Checkpoint")
        {
            SoundEffectManager.Play("Checkpoint");
            respawnPoint = transform.position;
        }

        else if (collision.tag == "NextLevel")
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);

            respawnPoint = transform.position;
        }
        else if (collision.tag == "PreviousLevel")
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
            respawnPoint = transform.position;
        }

        else if (collision.tag == "Crystal")
        {
            Scripting.totalScore += 1;
            scoreText.text = "Score: " + Scripting.totalScore;
            collision.gameObject.SetActive(false);
            SoundEffectManager.Play("Gem");
        }

        transform.Translate(Vector2.right * direction * speed * Time.deltaTime);

    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        
        if (collision.tag == "Spike")
        {
            healthBar.Damage(0.002f);

            if (Health.totalHealth <= 0f)
            {
                transform.position = respawnPoint;
                healthBar.ResetHealth();
                SoundEffectManager.Play("Regen");
            }
        }

    }


}
