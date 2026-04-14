using UnityEngine;

namespace Tong
{
    [RequireComponent(typeof(BoxCollider2D))]
    public class TongGoalZone : MonoBehaviour
    {
        public enum GoalSide
        {
            Left,
            Right
        }

        [SerializeField] private TongGameManager gameManager;
        [SerializeField] private GoalSide goalSide;

        private void Reset()
        {
            BoxCollider2D collider = GetComponent<BoxCollider2D>();
            collider.isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            TongBallController ball = other.GetComponent<TongBallController>();

            if (ball == null || gameManager == null)
            {
                return;
            }

            gameManager.HandleGoal(goalSide);
        }
    }
}
