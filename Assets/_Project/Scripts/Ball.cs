using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class Ball : MonoBehaviour
{
    [SerializeField] private float baseSpeed = 15;
    [SerializeField] private float maxLaunchSlope = 0.25f;
    [SerializeField] private float maxBounceAngle = 60f;
    [SerializeField] private float launchDelay = 1f;
    [SerializeField] private float speedIncreasePerHit = 2f;

    private Rigidbody2D body;
    private Collider2D bodyCollider;
    private float currentSpeed;
    private float maxSpeed = 30;
    private Vector2 initialPosition = new Vector2(0f, -10f);

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();
    }

    void Start()
    {
        StartCoroutine(LaunchAfterDelay());
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent(out Paddle _))
        {
            float normalizedLocationOnPaddle = GetNormalizedHitPosition(collision);
            float angle = 90f - normalizedLocationOnPaddle * maxBounceAngle;

            Vector2 direction = (MathUtils.DirectionFromAngle(angle));

            currentSpeed = Mathf.Min(currentSpeed + speedIncreasePerHit, maxSpeed);
            body.linearVelocity = direction * currentSpeed;
        }
    }

    private float GetNormalizedHitPosition(Collision2D collision)
    {
        float ballHalf = bodyCollider.bounds.extents.x;
        float paddleHalf = collision.collider.bounds.extents.x;

        float maxOffset = ballHalf + paddleHalf;

        float ballPosition = body.position.x;
        float paddlePosition = collision.rigidbody.position.x;

        float offset = ballPosition - paddlePosition;

        return Mathf.Clamp(offset / maxOffset, -1f, 1f);
    }

    public void Launch()
    {
        Vector2 launchDirection;

        launchDirection = new Vector2(Random.Range(-maxLaunchSlope, maxLaunchSlope), 1f);
        currentSpeed = baseSpeed;
        body.linearVelocity = launchDirection.normalized * currentSpeed;
    }

    public void ResetBall()
    {
        body.position = initialPosition;
        body.linearVelocity = Vector2.zero;
        StartCoroutine(LaunchAfterDelay());
    }

    private IEnumerator LaunchAfterDelay()
    {
        yield return new WaitForSeconds(launchDelay);
        Launch();
    }
}
