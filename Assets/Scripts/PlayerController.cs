using TMPro;
using UnityEngine;

/// <summary>
/// Controls the player's movement via joystick input and handles collisions with obstacles and coins.
/// </summary>
public class PlayerController : MonoBehaviour
{
    [Header("Component References")]
    public Rigidbody rb;
    public UIManager uiManager;
    public FixedJoystick joystick;

    [Header("Movement Settings")]
    public float forwardSpeed = 500f;
    public float turnSpeed = 500f;

    [Header("Audio Settings")]
    public AudioSource audioSource;
    public AudioClip playAudio;
    public AudioClip coinCollectAudio;
    public AudioClip gameOverAudio;

    [Header("UI")]
    public TextMeshProUGUI collectCoins;

    void Start()
    {

        rb = GetComponent<Rigidbody>();
        audioSource.clip = playAudio;
        audioSource.loop = true;
        audioSource.Play();
    }

    void FixedUpdate()
    {
        if (uiManager.currentState == gameState.playing)
        {
            // Move forward constantly
            Vector3 forwardMove = new Vector3(0, 0, forwardSpeed * Time.fixedDeltaTime);
            rb.MovePosition(rb.position + forwardMove);

            // Get horizontal input from joystick
            float horizontalInput = joystick.Horizontal;

            // Determine target X position based on input
            float targetX = 0f;
            if (horizontalInput < 0)
                targetX = -2f;
            else if (horizontalInput > 0)
                targetX = 2.2f;

            // Smooth transition to new horizontal position
            Vector3 targetPosition = new Vector3(targetX, rb.position.y, rb.position.z);
            Vector3 smoothedPosition = Vector3.Lerp(rb.position, targetPosition, 10f * Time.fixedDeltaTime);
            rb.MovePosition(smoothedPosition);
        }
    }

    /// <summary>
    /// Triggered when the player collides with an obstacle.
    /// </summary>
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag=="Obstacle")
        {
            Debug.Log("Game Over");
            audioSource.PlayOneShot(gameOverAudio);
            uiManager.gameOver();
        }
    }

    /// <summary>
    /// Triggered when the player collects a coin.
    /// </summary>
    public int collectCoin;
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag=="Coin")
        {
            audioSource.PlayOneShot(coinCollectAudio);
            uiManager.coinCount(1);
            other.gameObject.SetActive(false);
            collectCoin++;
            PlayerPrefs.SetInt("Collected Coins", collectCoin);
            collectCoins.text = collectCoin.ToString();
        }
    }
}
