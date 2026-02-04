using UnityEngine;
using Unity.MLAgents;

public class GameModeApplier : MonoBehaviour
{
    public PongAgent leftAgent;
    public PongAgent rightAgent;

    public PlayerMovement leftPlayer;
    public PlayerMovement rightPlayer;

    public DecisionRequester leftDecision;
    public DecisionRequester rightDecision;

    void Start()
    {
        if (GameSettings.Instance.gameType == GameType.TwoPlayer)
        {
            //  Disable ML
            leftAgent.enabled = false;
            rightAgent.enabled = false;

            leftDecision.enabled = false;
            rightDecision.enabled = false;

            //  Enable player control
            leftPlayer.enabled = true;
            rightPlayer.enabled = true;
        }
        else
        {
            //  Enable ML
            leftAgent.enabled = true;
            rightAgent.enabled = true;

            leftDecision.enabled = true;
            rightDecision.enabled = true;

            //  Disable second player input
            rightPlayer.enabled = false;
            // leftPlayer.enabled = false;
        }
    }
}
