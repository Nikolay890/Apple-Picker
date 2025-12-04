using UnityEngine;

public class AppleTreeMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 1f; // Скорость движения яблок
    public float leftAndRightEdge = 10f; // Расстояние, на котором должно изменяться направление движения яблони
    public float chanceToChangeDirections = 0.1f; // Вероятность случайного изменения направления движения

    void Update()
    {
        // Простое перемещение 
        Vector3 pos = transform.position;
        pos.x += speed * Time.deltaTime;
        transform.position = pos;

        // Изменение направления
        if (pos.x < -leftAndRightEdge)
        {
            speed = Mathf.Abs(speed); // Начать движение направо
        }
        else if (pos.x > leftAndRightEdge)
        {
            speed = -Mathf.Abs(speed); // Начать движение влево
        }
    }
    void FixedUpdate()
    {
        if (Random.value < chanceToChangeDirections)
        {
            speed *= -1; // Изменение направления
        }
    }
}
