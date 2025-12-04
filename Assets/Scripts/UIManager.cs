using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    public Text scoreText;
    public Text livesText;

    private void Awake() => Instance = this;

    public void UpdateScore(int score) => 
        scoreText.text = score.ToString();

    public void UpdateLives(int lives) => 
        livesText.text = "Lives: " + lives;
}
