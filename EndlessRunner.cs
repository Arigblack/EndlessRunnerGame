EndlessRunner.cs
using UnityEngine;
using UnityEngine.UI;

public class EndlessRunner : MonoBehaviour
{
    [Header("PLAYER")]
    public float forwardSpeed = 8f;
    public float laneDistance = 3f;
    public float jumpForce = 7f;

    private int currentLane = 1;
    private Rigidbody rb;
    private bool isGrounded = true;

    [Header("CAMERA")]
    public Transform cameraTransform;
    public Vector3 cameraOffset = new Vector3(0, 5, -8);
    public float cameraSmooth = 5f;

    [Header("ROAD")]
    public GameObject roadTile;
    public Transform player;
    public float tileLength = 30f;
    public int tilesOnScreen = 5;
    private float spawnZ = 0f;

    [Header("UI")]
    public Text scoreText;

    [Header("SWIPE")]
    private Vector2 startTouch;
    private Vector2 endTouch;
    private float swipeThreshold = 50f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Spawn starting road
        for (int i = 0; i < tilesOnScreen; i++)
            SpawnTile();
    }

    void Update()
    {
        // Forward movement
        transform.Translate(Vector3.forward * forwardSpeed * Time.deltaTime);

        // Speed increase
        forwardSpeed += 0.001f;

        // Score
        if (scoreText)
            scoreText.text = "Score : " + Mathf.FloorToInt(transform.position.z);

        // Mobile swipe input
        HandleSwipe();

        // Endless road
        if (player.position.z - 35 > spawnZ - (tilesOnScreen * tileLength))
            SpawnTile();
    }

    void LateUpdate()
    {
        // Camera follow
        Vector3 desiredPos = transform.position + cameraOffset;
        cameraTransform.position = Vector3.Lerp(
            cameraTransform.position,
            desiredPos,
            cameraSmooth * Time.deltaTime
        );
    }

    // ================= MOVEMENT =================

    void ChangeLane(int direction)
    {
        currentLane = Mathf.Clamp(currentLane + direction, 0, 2);

        Vector3 targetPos = transform.position.z * Vector3.forward;

        if (currentLane == 0)
            targetPos += Vector3.left * laneDistance;
        else if (currentLane == 2)
            targetPos += Vector3.right * laneDistance;

        transform.position = targetPos;
    }

    void Jump()
    {
        if (!isGrounded) return;

        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        isGrounded = false;
    }

    // ================= SWIPE =================

    void HandleSwipe()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
                startTouch = touch.position;

            if (touch.phase == TouchPhase.Ended)
            {
                endTouch = touch.position;
                DetectSwipe();
            }
        }
    }

    void DetectSwipe()
    {
        Vector2 swipe = endTouch - startTouch;

        if (Mathf.Abs(swipe.x) > Mathf.Abs(swipe.y))
        {
            if (swipe.x > swipeThreshold)
                ChangeLane(1);
            else if (swipe.x < -swipeThreshold)
                ChangeLane(-1);
        }
        else
        {
            if (swipe.y > swipeThreshold)
                Jump();
        }
    }

    // ================= ROAD =================

    void SpawnTile()
    {
        Instantiate(roadTile, Vector3.forward * spawnZ, Quaternion.identity);
        spawnZ += tileLength;
    }

    // ================= COLLISIONS =================

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Ground")
            isGrounded = true;

        if (collision.gameObject.tag == "Obstacle")
        {
            Time.timeScale = 0;
            Debug.Log("GAME OVER");
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Coin")
        {
            Destroy(other.gameObject);
            Debug.Log("Coin Collected");
        }
    }
}
