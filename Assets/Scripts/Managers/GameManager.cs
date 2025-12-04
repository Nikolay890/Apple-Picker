using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int Score {  get; private set; }
    public int Lives { get; private set; } = 3;


    public event System.Action<int> OnScoreChanged;
    public event System.Action<int> OnLivesChanged;
    public event System.Action OnGameOver;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }


    public void AddScore(int amount)
    {
        Score += amount;
        OnScoreChanged?.Invoke(Score);
    }

    public void LoseLife()
    {
        Lives--;
        OnLivesChanged?.Invoke(Lives);

        // ”дал€ем все €блоки при потере жизни
        FindObjectOfType<AppleCleaner>()?.DestroyAllApples();

        if (Lives <= 0)
            OnGameOver?.Invoke();
    }
}
