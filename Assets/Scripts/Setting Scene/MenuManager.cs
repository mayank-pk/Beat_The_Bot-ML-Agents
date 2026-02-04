using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public static MenuManager Instance;

    public GameType currentMode = GameType.SinglePlayer;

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

    public void SetSinglePlayer()
    {
        currentMode = GameType.SinglePlayer;
    }

    public void SetTwoPlayer()
    {
        currentMode = GameType.TwoPlayer;
    }
}
