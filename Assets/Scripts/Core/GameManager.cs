using UnityEngine;

public class GameManager : MonoBehaviour
{
    private void OnEnable()
    {
        GameEvents.OnFinishReached += FinishGame;
    }

    private void OnDisable()
    {
        GameEvents.OnFinishReached -= FinishGame;
    }

    private void FinishGame()
    {
        Debug.Log("Level Complete!");
        Time.timeScale = 0f;
    }
}