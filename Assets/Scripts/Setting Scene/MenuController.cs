using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    public GameObject SettingPanel;
    public GameObject modeOptionsPanel;
   
    void Start()
    {
        SettingPanel.SetActive(true);
        modeOptionsPanel.SetActive(false);
    }
    
    public void PlaySinglePlayer()
    {
        GameSettings.Instance.gameType = GameType.SinglePlayer;
        
        ShowModeOptions();
    }

    public void PlayTwoPlayer()
    {
        GameSettings.Instance.gameType = GameType.TwoPlayer;
        ShowModeOptions();
    }

    void ShowModeOptions()
    {
        SettingPanel.SetActive(false);
        modeOptionsPanel.SetActive(true);
    }

    public void StartGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainScene");
    }

    public void SelectGoalMode()
    {
        GameSettings.Instance.isEndless = false;
    }

    public void SelectEndlessMode()
    {
        GameSettings.Instance.isEndless = true;
    }

    // public void SetBallSpeed(float speed)
    // {
    //     speed = Mathf.Max(speed, 5f);
    //     GameSettings.Instance.ballSpeed = speed;
    // }
    // public void SetBallSpeed(float speed)
    // {
    //     GameSettings.Instance.ballSpeed = Mathf.Max(speed, 5f);
    // }

    public void CloseSetting()
    {
        int prevScene = SceneManager.GetActiveScene().buildIndex - 1;
        SceneManager.LoadScene(prevScene);
    }

    public void CloseModePanel()
    {
        ShowModeOptions2();
    }

    void ShowModeOptions2()
        {
            SettingPanel.SetActive(true);
            modeOptionsPanel.SetActive(false);
        }
}
