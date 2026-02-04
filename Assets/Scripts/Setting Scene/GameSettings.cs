using UnityEngine;

public class GameSettings : MonoBehaviour
{
    public static GameSettings Instance;

    public GameType gameType;   // Single / Two Player
    public bool isEndless;
    public int goalLimit = 5;
    public float ballSpeed = 5f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    public void SetBallSpeed(float speed)
    { 
        ballSpeed = Mathf.Max(speed, 5f);
    }
}
