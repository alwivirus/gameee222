using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public sealed class PlayerMovement : MonoBehaviour
{
    [Header("Settings Gerakan")]
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float climbSpeed = 5f;

    [Header("Settings Deteksi")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask ladderLayer; // Pastikan ini nanti diisi 'Ladder'

    [Header("Settings UI")]
    public TextMeshProUGUI scoreText;
    private int scoreCount = 0;
    private int totalBirdsInLevel;

    private Rigidbody2D rb;
    private Animator anim;
    private bool isGrounded;
    private bool isClimbing;
    private float verticalInput;
    private float initialGravity;
    private bool facingRight = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        initialGravity = rb.gravityScale;
        
        totalBirdsInLevel = GameObject.FindGameObjectsWithTag("Point").Length;
        UpdateScoreUI();
    }

    void Update()
    {
        float horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        // Deteksi apakah sedang menyentuh tangga
        bool isTouchingLadder = Physics2D.OverlapCircle(transform.position, 0.3f, ladderLayer);

        if (isTouchingLadder && Mathf.Abs(verticalInput) > 0.1f)
        {
            isClimbing = true;
        }

        if (!isTouchingLadder)
        {
            isClimbing = false;
        }

        // --- Gerakan ---
        if (isClimbing)
        {
            rb.gravityScale = 0f;
            rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, verticalInput * climbSpeed);
        }
        else
        {
            rb.gravityScale = initialGravity;
            rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);
            
            if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            }
        }

        // --- Animasi & Flip ---
        if (anim != null)
        {
            anim.SetFloat("Speed", Mathf.Abs(horizontalInput));
            anim.SetBool("isGrounded", isGrounded);
            // Kamu bisa tambah parameter 'isClimbing' di Animator jika punya animasinya
        }

        if (horizontalInput > 0 && !facingRight) Flip();
        else if (horizontalInput < 0 && facingRight) Flip();

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Trap")) Mati();
        
        if (collision.CompareTag("Point"))
        {
            scoreCount++;
            UpdateScoreUI();
            Destroy(collision.gameObject);
            if (scoreCount >= totalBirdsInLevel) Menang();
        }
    }

    void UpdateScoreUI()
    {
        if (scoreText != null) scoreText.text = "Burung: " + scoreCount + " / " + totalBirdsInLevel;
    }

    void Menang()
    {
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(nextSceneIndex);
        else
            SceneManager.LoadScene(0);
    }

    void Mati() => SceneManager.LoadScene(SceneManager.GetActiveScene().name);

    void Flip()
    {
        facingRight = !facingRight;
        Vector3 scaler = transform.localScale;
        scaler.x *= -1;
        transform.localScale = scaler;
    }
}