using UnityEngine;

public class MoveBackground : MonoBehaviour
{
    private float speed = 1.5f;
    private float _restPosition;
    private float wight;

    void Start()
    {
        wight = GetComponent<SpriteRenderer>().bounds.size.x;
        _restPosition = -wight;
    }

    void Update()
    {
        if (!StartGame.IsGameStarted) return;

        transform.Translate(Vector2.left * (speed * Time.deltaTime), Space.World);

        if (transform.position.x <= _restPosition)
        {
            // НЕ ставим в фиксированную точку, а сдвигаем относительно текущей позиции
            transform.position = new Vector3(transform.position.x + wight * 2f, transform.position.y, transform.position.z);
        }
    }
}