using UnityEngine;
using UnityEngine.UI;

public class ScoreUI : MonoBehaviour
{
    [SerializeField] private Text scoreText;

    private void Start()
    {
        GameManager.Instance.OnScoreChanged += UpdateScore;
        UpdateScore(GameManager.Instance.Score);
    }


    private void UpdateScore(int score)
    {
        scoreText.text = score.ToString();
    }
}
