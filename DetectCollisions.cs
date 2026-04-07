using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DetectCollisions : MonoBehaviour
{
    public GameObject gameInMenu;
    // public Text scoreText;
    public TMP_Text scoreText;

    private int hearts = 3;
    public Image[] heartImages;

    private SpriteRenderer _santaRenderer;
    public AudioSource audioFind;
    public AudioSource audioLose;
    public AudioSource audioHP;
    public AudioSource audioGrinch;

    private short Score = 0;

    void Start()
    {
        _santaRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, -7f, 7f);
        pos.y = Mathf.Clamp(pos.y, -4f, 4f);
        transform.position = pos;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Present"))
        {
            Destroy(collision.gameObject); // уничтожаем обьект
            Score++; // счет
            scoreText.text = "Score: " + Score.ToString();
            if (!audioFind.isPlaying)
            {
                audioFind.Play();
            }
        }

        if (collision.gameObject.CompareTag("SnowBall"))
        {
            hearts--;                          // 3 -> 2 -> 1 -> 0
            heartImages[hearts].enabled = false; // сразу скрываем нужное сердце
            Destroy(collision.gameObject);
            if (hearts > 0)
            {
                audioHP.Play();      // звук урона пока есть хп
            }

            if (hearts <= 0)
            {
                StartGame.IsGameStarted = false;
                MenuInGame();
                audioLose.Play();
            }
        }
        // if (collision.gameObject.CompareTag("SnowBall"))
        // {
        //     StartGame.IsGameStarted = false;
        //     Destroy(collision.gameObject);
        //     _santaRenderer.color = Color.red;
        //     if (!audioLose.isPlaying)
        //     {
        //         audioLose.Play();
        //         // Debug.Log("Here u are");
        //     }
        // }

        // if (collision.gameObject.CompareTag("SnowBall") && !StartGame.IsGameStarted)
        // {
        //     MenuInGame();
        // }

        if (collision.gameObject.CompareTag("Grinch"))
        {
            Destroy(collision.gameObject); // уничтожаем обьект
            Score = 0; // счет
            scoreText.text = "Score: " + Score.ToString();
            if (!audioGrinch.isPlaying)
            {
                audioGrinch.Play();
            }
        }
    }
    void MenuInGame()
    {
        gameInMenu.SetActive(true);
    }
}
