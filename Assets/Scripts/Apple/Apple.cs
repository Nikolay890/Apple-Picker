using UnityEngine;

public class Apple : MonoBehaviour
{
    public int scoreValue = 100;
    public float bottomY = -20f;

    private void Update()
    {
        if (transform.position.y < bottomY)
        {
            GameManager.Instance.LoseLife();
            Destroy(gameObject);
        }
    }
}
