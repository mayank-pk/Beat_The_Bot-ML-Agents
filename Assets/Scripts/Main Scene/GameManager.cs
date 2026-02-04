using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Ball")]
    public Rigidbody2D ballPrefab;      // prefab from Project
    private Rigidbody2D currentBall;    // active ball instance
    public Transform spawnPoint;

    [Header("Random Spawn Settings")]
    public float maxSpawnYOffset = 2f;   // how far up/down from spawnPoint
    public float maxLaunchAngle = 30f;   // degrees away from pure left/right

    [Header("UI")]
    public TextMeshProUGUI RightScoreText;
    public TextMeshProUGUI LeftScoreText;

    [Header("Scores")]
    public int Right_score = 0;
    public int Left_score = 0;
    
    [Header("Pong Agents")]
    public PongAgent leftAgent;
    public PongAgent rightAgent;
    PongAgent scorer;                   // test1 begin
    PongAgent loser;                    // test1 end

    void Start()
    {
        UpdateUI();

        Vector2 firstDir = (Random.value < 0.5f) ? Vector2.left : Vector2.right;
        SpawnBall(firstDir);
    }

    // public void OnGoalScored(bool scoredOnRightGoal)         | commented out for test 1
    // {
    //     if (currentBall != null)
    //         Destroy(currentBall.gameObject);

    //     if (scoredOnRightGoal)
    //     {
    //         Left_score++;
    //         leftAgent.AddReward(+1f);
    //         rightAgent.AddReward(-1f);
    //         SpawnBall(Vector2.left);
    //     }
    //     else
    //     {
    //         Right_score++;
    //         rightAgent.AddReward(+1f);
    //         leftAgent.AddReward(-1f);
    //         SpawnBall(Vector2.right);
    //     }

    //     UpdateUI();

    //     leftAgent.EndEpisode();
    //     rightAgent.EndEpisode();
    // }                                                         | commented out for test 1 end

    //test1 begin
    // public void OnGoalScored(bool scoredOnRightGoal)
    // {
        
        
    //      if (currentBall != null)
    //         Destroy(currentBall.gameObject);
     
    //     if (scoredOnRightGoal)
    //     {
    //         Left_score++;
    //         scorer = leftAgent;
    //         loser = rightAgent;
    //         SpawnBall(Vector2.left);
    //         CheckWinCondition();
    //     }
    //     else
    //     {
    //         Right_score++;
    //         scorer = rightAgent;
    //         loser = leftAgent;
    //         SpawnBall(Vector2.right);
    //         CheckWinCondition();
    //     }

    //     // Base rewards
    //     scorer.AddReward(+1f);
    //     loser.AddReward(-1f);

    //     // Bonus reward for GOOD shot
    //     if (scorer.validShot)
    //     {
    //         float bonus =
    //             0.3f * scorer.lastShotAngleScore +
    //             0.2f * scorer.lastShotSpeedScore;

    //         scorer.AddReward(bonus);
    //     }

    //     UpdateUI();

    //     scorer.EndEpisode();
    //     loser.EndEpisode();
    // }
 //test1

 //test 1 + menu start
    public void OnGoalScored(bool scoredOnRightGoal)
    {
        if (currentBall != null)
            Destroy(currentBall.gameObject);

        if (scoredOnRightGoal)
        {
            Left_score++;
            SpawnBall(Vector2.left);
        }
        else
        {
            Right_score++;
            SpawnBall(Vector2.right);
        }

        CheckWinCondition();
        UpdateUI();

        //  ML-AGENTS LOGIC (ONLY IN SINGLE PLAYER)
        if (GameSettings.Instance.gameType != GameType.SinglePlayer)
            return;

        if (scoredOnRightGoal)
        {
            scorer = leftAgent;
            loser  = rightAgent;
        }
        else
        {
            scorer = rightAgent;
            loser  = leftAgent;
        }

        if (scorer == null || loser == null)
            return;

        // Base rewards
        scorer.AddReward(+1f);
        loser.AddReward(-1f);

        if (scorer.validShot)
        {
            float bonus =
                0.3f * scorer.lastShotAngleScore +
                0.2f * scorer.lastShotSpeedScore;

            scorer.AddReward(bonus);
        }

        scorer.EndEpisode();
        loser.EndEpisode();
    }
 // test 1 + menu end

    // void SpawnBall(Vector2 baseDirection)
    // {
    //     Vector3 pos = spawnPoint != null ? spawnPoint.position : Vector3.zero;
    //     float yOffset = Random.Range(-maxSpawnYOffset, maxSpawnYOffset);
    //     pos.y += yOffset;

    //     currentBall = Instantiate(ballPrefab, pos, Quaternion.identity);

    //     // leftAgent.ballRb = currentBall;
    //     // rightAgent.ballRb = currentBall;

    //     if (leftAgent != null && leftAgent.enabled)
    //     leftAgent.ballRb = currentBall;

    //      if (rightAgent != null && rightAgent.enabled)
    //     rightAgent.ballRb = currentBall;

    //     Vector2 dir = baseDirection.normalized;
    //     float angle = Random.Range(-maxLaunchAngle, maxLaunchAngle);
    //     Quaternion rot = Quaternion.Euler(0f, 0f, angle);
    //     Vector2 randomizedDir = rot * dir;

    //     // var bm = currentBall.GetComponent<BallMovement>();
    //     // if (bm != null)
    //     // {
    //     //     currentBall.velocity = randomizedDir.normalized * bm.BallSpeed;
    //     // }
    //     // else
    //     // {
    //     //     currentBall.velocity = randomizedDir.normalized * 8f;
    //     // }
    //     Rigidbody2D rb = currentBall.GetComponent<Rigidbody2D>();

    //     float speed = GameSettings.Instance != null
    //         ? Mathf.Max(GameSettings.Instance.ballSpeed, 5f)
    //         : 8f;

    //     rb.velocity = randomizedDir.normalized * speed;

    // }

    // void SpawnBall(Vector2 baseDirection)
    // {
    //     currentBall = Instantiate(ballPrefab, spawnPoint.position, Quaternion.identity);

    //     Rigidbody2D rb = currentBall.GetComponent<Rigidbody2D>();

    //     float speed = GameSettings.Instance != null
    //         ? GameSettings.Instance.ballSpeed
    //         : 8f;

    //     Vector2 dir = baseDirection.normalized;
    //     rb.velocity = dir * speed;

    //     // Debug.Log("Ball spawned with speed: " + speed);
    // }

    void SpawnBall(Vector2 baseDirection)
    {
        Vector3 pos = spawnPoint.position;
        pos.y += Random.Range(-maxSpawnYOffset, maxSpawnYOffset);

        currentBall = Instantiate(ballPrefab, pos, Quaternion.identity);

        if (leftAgent != null && leftAgent.enabled)
            leftAgent.ballRb = currentBall;

        if (rightAgent != null && rightAgent.enabled)
            rightAgent.ballRb = currentBall;


        float speed = Mathf.Clamp(
            GameSettings.Instance != null ? GameSettings.Instance.ballSpeed : 8f,
            6f,
            12f
        );

        float angle = Random.Range(-maxLaunchAngle, maxLaunchAngle);
        Vector2 dir = Quaternion.Euler(0, 0, angle) * baseDirection.normalized;

        currentBall.velocity = dir * speed;
    }

    void UpdateUI()
    {
        LeftScoreText.text  = "Left Player's Score: "  + Left_score;
        RightScoreText.text = "Right Player's Score: " + Right_score;
    }

    void CheckWinCondition()
    {
        // If Endless mode do nothing
        if (GameSettings.Instance.isEndless)
            return;

        // Goal-based mode
        if (Left_score >= GameSettings.Instance.goalLimit)
        {
            EndGame("Left Player Wins!");
        }
        else if (Right_score >= GameSettings.Instance.goalLimit)
        {
            EndGame("Right Player Wins!");
        }
    }

    void EndGame(string winner)
    {
        Debug.Log(winner);

        // Pause game
        Time.timeScale = 0f;

        // Optional: show win UI
        // WinnerText.text = winner;
   }
}
