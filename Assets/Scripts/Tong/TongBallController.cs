using UnityEngine;

namespace Tong
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class TongBallController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float startSpeed = 8f;
        [SerializeField] private float maxSpeed = 18f;
        [SerializeField] private float speedGainOnPaddleHit = 0.4f;
        [SerializeField] private float speedGainOnWallHit = 0.2f;
        [SerializeField] private float minHorizontalDirection = 0.45f;
        [SerializeField] private float minVerticalDirectionOnWallBounce = 0.28f;
        [SerializeField] private float wallBounceVariation = 0.08f;
        [SerializeField] private float verticalBounceInfluence = 0.85f;

        private Rigidbody2D body;
        private float currentSpeed;

        public Vector2 Velocity => body != null ? body.linearVelocity : Vector2.zero;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            body.freezeRotation = true;
            body.linearDamping = 0f;
            body.angularDamping = 0f;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }

        private void FixedUpdate()
        {
            if (body.linearVelocity.sqrMagnitude < 0.001f)
            {
                return;
            }

            body.linearVelocity = body.linearVelocity.normalized * currentSpeed;
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.collider.CompareTag("Paddle"))
            {
                HandlePaddleBounce(collision);
                return;
            }

            HandleWallBounce(collision);
        }

        public void Launch()
        {
            Launch(new Vector2(Random.value > 0.5f ? 1f : -1f, Random.Range(-0.65f, 0.65f)));
        }

        public void Launch(Vector2 direction)
        {
            currentSpeed = startSpeed;

            if (Mathf.Abs(direction.x) < minHorizontalDirection)
            {
                direction.x = Mathf.Sign(direction.x == 0f ? 1f : direction.x) * minHorizontalDirection;
            }

            direction.Normalize();
            body.linearVelocity = direction * currentSpeed;
        }

        public void ResetBall(Vector3 worldPosition)
        {
            transform.position = worldPosition;
            body.position = worldPosition;
            body.linearVelocity = Vector2.zero;
            currentSpeed = startSpeed;
        }

        private void HandlePaddleBounce(Collision2D collision)
        {
            currentSpeed = Mathf.Min(currentSpeed + speedGainOnPaddleHit, maxSpeed);

            float paddleCenterY = collision.transform.position.y;
            float paddleHalfHeight = collision.collider.bounds.extents.y;
            float offset = (transform.position.y - paddleCenterY) / Mathf.Max(paddleHalfHeight, 0.01f);
            float horizontalSign = transform.position.x >= collision.transform.position.x ? 1f : -1f;
            float paddleVelocityY = 0f;

            if (collision.rigidbody != null)
            {
                paddleVelocityY = collision.rigidbody.linearVelocity.y * 0.03f;
            }

            Vector2 direction = new(horizontalSign, (offset * verticalBounceInfluence) + paddleVelocityY);

            if (Mathf.Abs(direction.x) < minHorizontalDirection)
            {
                direction.x = horizontalSign * minHorizontalDirection;
            }

            direction.Normalize();
            body.linearVelocity = direction * currentSpeed;
        }

        private void HandleWallBounce(Collision2D collision)
        {
            if (collision.contactCount == 0)
            {
                return;
            }

            currentSpeed = Mathf.Min(currentSpeed + speedGainOnWallHit, maxSpeed);

            Vector2 normal = collision.GetContact(0).normal;
            Vector2 incoming = body.linearVelocity.normalized;
            Vector2 direction = Vector2.Reflect(incoming, normal);

            if (Mathf.Abs(direction.x) < minHorizontalDirection)
            {
                direction.x = Mathf.Sign(direction.x == 0f ? incoming.x : direction.x) * minHorizontalDirection;
            }

            if (Mathf.Abs(direction.y) < minVerticalDirectionOnWallBounce)
            {
                direction.y = Mathf.Sign(normal.y) * minVerticalDirectionOnWallBounce;
            }

            direction.y += Random.Range(-wallBounceVariation, wallBounceVariation);

            direction.Normalize();
            body.position += normal * 0.03f;
            body.linearVelocity = direction * currentSpeed;
        }
    }
}
