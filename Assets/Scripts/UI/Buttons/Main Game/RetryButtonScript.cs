using UnityEngine;

public class RetryButtonScript : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;

    public void Retry()
    {
        gameOverPanel.SetActive(false);
        Time.timeScale = 1;
    }
}
