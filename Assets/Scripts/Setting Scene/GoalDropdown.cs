using UnityEngine;

public class GoalDropdown : MonoBehaviour
{
    // Called by TMP_Dropdown (int)
    public void OnGoalChanged(int index)
    {
        int[] goalOptions = { 5, 10, 15, 20 };
        GameSettings.Instance.goalLimit = goalOptions[index];
    }
}
