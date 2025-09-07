using UnityEngine;
using TMPro;

[RequireComponent(typeof(Rigidbody))]
public class BallController : MonoBehaviour
{
    public float moveForce = 10f;
    public TMP_Text scoreText;
    public int score = 0;
    public int maxScore = 10;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        UpdateScoreText();
    }

    private void FixedUpdate()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        Vector3 movement = new Vector3(horizontal, 0f, vertical);
        rb.AddForce(movement * moveForce, ForceMode.Force);
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Touched: " + other.name);
        if (other.CompareTag("Collectible"))
        {
            AddScore(1);
            Destroy(other.gameObject);
            Debug.Log("Score increased!");
        }
    }

    void AddScore(int value)
    {
        score += value;
        UpdateScoreText();
    }

    void UpdateScoreText()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score + " / " + maxScore;
    }
}
