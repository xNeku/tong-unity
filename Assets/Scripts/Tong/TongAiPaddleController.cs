using UnityEngine;

namespace Tong
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class TongAiPaddleController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TongBallController ball;

        [Header("Movement")]
        [SerializeField] private float moveSpeed = 8.5f;
        [SerializeField] private float topLimit = 3.7f;
        [SerializeField] private float bottomLimit = -3.7f;
        [SerializeField] private float deadZone = 0.08f;
        [SerializeField] private float trackingLead = 0.08f;
        [SerializeField] private float homeReturnLerp = 0.06f;

        private Rigidbody2D body;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.gravityScale = 0f;
            body.freezeRotation = true;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }

        private void FixedUpdate()
        {
            if (ball == null)
            {
                return;
            }

            Vector2 currentPosition = body.position;
            Vector2 ballVelocity = ball.Velocity;
            bool ballIsComingToAi = ballVelocity.x > 0.01f;

            float targetY = Mathf.Lerp(currentPosition.y, 0f, homeReturnLerp);

            if (ballIsComingToAi)
            {
                targetY = ball.transform.position.y + (ballVelocity.y * trackingLead);
            }

            if (Mathf.Abs(targetY - currentPosition.y) < deadZone)
            {
                return;
            }

            float nextY = Mathf.MoveTowards(currentPosition.y, targetY, moveSpeed * Time.fixedDeltaTime);
            nextY = Mathf.Clamp(nextY, bottomLimit, topLimit);
            body.MovePosition(new Vector2(currentPosition.x, nextY));
        }
    }
}
