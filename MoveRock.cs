using UnityEngine;

public class MoveRock : MonoBehaviour
{
    private float moveSpeed;

    void Start()
    {
        moveSpeed = Random.Range(5f, 10f);
    }

    void Update()
    {
        if (!StartGame.IsGameStarted) return;

        transform.Translate(Vector2.left * (moveSpeed * Time.deltaTime));

        if (transform.position.x < -12.4f)
        {
            Destroy(gameObject);
        }
    }
}
