using UnityEngine;

public class AppleSpawner : MonoBehaviour
{
    [Header("Spawning")]
    public GameObject applePrefab;
    public float secondsBetweenAppleDrops = 1f;

    private float timer;

    private void Start()
    {
        timer = secondsBetweenAppleDrops;
    }

    private void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            SpawnApple();
            timer = secondsBetweenAppleDrops;
        }
    }

    private void SpawnApple()
    {
        GameObject apple = Instantiate(applePrefab);
        apple.transform.position = transform.position;
    }
}
