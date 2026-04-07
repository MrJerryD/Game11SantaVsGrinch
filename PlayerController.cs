using Unity.VisualScripting.Dependencies.NCalc;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    private Vector3 _targetPosition;

    void Update()
    {
        if (!StartGame.IsGameStarted)
        {
            return;
        }

        // Клавиши
        float moveX = Input.GetAxis("Horizontal");
        float moveY = Input.GetAxis("Vertical");

        // Тач для мобильного
        if (Input.touchCount > 0)
        {
            Vector3 touchPos = Camera.main.ScreenToWorldPoint(Input.GetTouch(0).position);
            touchPos.z = 0;
            Vector3 direction = (touchPos - transform.position).normalized;
            moveX = direction.x;
            moveY = direction.y;
        }

        transform.Translate(new Vector3(moveX, moveY, 0) * (speed * Time.deltaTime));

        // Мышка
        // if (Input.GetMouseButton(0))
        // {
        //     Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        //     mousePos.z = 0;
        //     transform.position = Vector3.Lerp(transform.position, mousePos, speed * Time.deltaTime);
        // }
    }
}