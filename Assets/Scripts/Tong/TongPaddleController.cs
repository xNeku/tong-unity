using UnityEngine;
using UnityEngine.InputSystem;

namespace Tong
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class TongPaddleController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float moveSpeed = 10f;
        [SerializeField] private float topLimit = 3.8f;
        [SerializeField] private float bottomLimit = -3.8f;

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
            Keyboard keyboard = Keyboard.current;

            if (keyboard == null)
            {
                return;
            }

            float inputY = 0f;

            if (keyboard.aKey.isPressed)
            {
                inputY += 1f;
            }

            if (keyboard.dKey.isPressed)
            {
                inputY -= 1f;
            }

            Vector2 currentPosition = body.position;
            float nextY = Mathf.Clamp(currentPosition.y + (inputY * moveSpeed * Time.fixedDeltaTime), bottomLimit, topLimit);
            body.MovePosition(new Vector2(currentPosition.x, nextY));
        }
    }
}
