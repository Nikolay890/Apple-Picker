using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public int lives = 3;
    public int score = 0;

    private void OnEnable()
    {
        GameEvents.OnAppleCaught += AddScore;
        GameEvents.OnAppleMissed += LoseLife;
    }

    private void OnDisable()
    {
        GameEvents.OnAppleCaught -= AddScore;
        GameEvents.OnAppleMissed -= LoseLife;
    }

    void AddScore(int amount)
    {
        score += amount;

        // Обновляем рекорд
        if (score > PlayerPrefs.GetInt("HighScore", 0))
            PlayerPrefs.SetInt("HighScore", score);
    }

    void LoseLife()
    {
        lives--;

        if (lives <= 0)
        {
            SceneManager.LoadScene("_Scene_0");
        }
    }
}