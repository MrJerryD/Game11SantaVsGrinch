using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveGrinch : MonoBehaviour
{
    private float moveSpeed = 10f;

    void Start()
    {
        // moveSpeed = Random.Range(2f, 5f);
    }

    void Update()
    {
        if (!StartGame.IsGameStarted) return;

        transform.Translate(Vector2.left * (moveSpeed * Time.deltaTime));

        if (transform.position.x < -14.4f)
        {
            Destroy(gameObject);
        }
    }
}
