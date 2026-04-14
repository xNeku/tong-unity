using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Tong
{
    public class TongGameManager : MonoBehaviour
    {
        private enum MatchState
        {
            Serving,
            Playing,
            GameOver
        }

        [Header("References")]
        [SerializeField] private TongBallController ball;
        [SerializeField] private TongPaddleController playerPaddle;
        [SerializeField] private TongAiPaddleController enemyPaddle;
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI stateText;

        [Header("Rules")]
        [SerializeField] private int targetScore = 11;
        [SerializeField] private int minimumLeadToWin = 2;
        [SerializeField] private float serveDelay = 0.8f;

        private MatchState matchState = MatchState.Serving;
        private int playerScore;
        private int enemyScore;
        private float serveTimer;

        private void Start()
        {
            StartNewMatch();
        }

        private void Update()
        {
            if (matchState == MatchState.GameOver)
            {
                if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
                {
                    StartNewMatch();
                }

                return;
            }

            if (matchState != MatchState.Serving)
            {
                return;
            }

            serveTimer -= Time.deltaTime;

            if (serveTimer <= 0f)
            {
                ball.Launch();
                matchState = MatchState.Playing;
                UpdateStateLabel(string.Empty);
            }
        }

        public void HandleGoal(TongGoalZone.GoalSide goalSide)
        {
            if (matchState == MatchState.GameOver)
            {
                return;
            }

            if (goalSide == TongGoalZone.GoalSide.Left)
            {
                enemyScore++;
            }
            else
            {
                playerScore++;
            }

            UpdateScoreLabel();

            if (HasWinner())
            {
                matchState = MatchState.GameOver;
                ball.ResetBall(Vector3.zero);
                UpdateStateLabel(playerScore > enemyScore ? "GANAS  |  SPACE para reiniciar" : "PIERDES  |  SPACE para reiniciar");
                return;
            }

            StartServe();
        }

        private void StartNewMatch()
        {
            playerScore = 0;
            enemyScore = 0;
            UpdateScoreLabel();
            StartServe();
        }

        private void StartServe()
        {
            matchState = MatchState.Serving;
            serveTimer = serveDelay;
            ball.ResetBall(Vector3.zero);
            UpdateStateLabel("Preparado...");
        }

        private bool HasWinner()
        {
            int highestScore = Mathf.Max(playerScore, enemyScore);
            return highestScore >= targetScore && Mathf.Abs(playerScore - enemyScore) >= minimumLeadToWin;
        }

        private void UpdateScoreLabel()
        {
            if (scoreText != null)
            {
                scoreText.text = $"{playerScore:00}   {enemyScore:00}";
            }
        }

        private void UpdateStateLabel(string message)
        {
            if (stateText != null)
            {
                stateText.text = message;
            }
        }
    }
}
