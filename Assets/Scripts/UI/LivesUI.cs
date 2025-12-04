using UnityEngine;
using UnityEngine.UI;

public class LivesUI : MonoBehaviour
{
    [SerializeField] private Text livesText;

    private void Start()
    {
        GameManager.Instance.OnLivesChanged += UpdateLives;
        UpdateLives(GameManager.Instance.Lives);
    }


    private void UpdateLives(int lives)
    {
        livesText.text = "Lives: " + lives;
    }
}
