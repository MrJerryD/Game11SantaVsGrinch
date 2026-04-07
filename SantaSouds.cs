using System.Collections;
using UnityEngine;

public class SantaSouds : MonoBehaviour
{
    private float _waitTime = 3f;
    private AudioSource _sound;

    void Start()
    {
        StartCoroutine(SpawnSound());
        _sound = GetComponent<AudioSource>();
    }

    IEnumerator SpawnSound()
    {
        while (true)
        {
            yield return new WaitForSeconds(_waitTime);

            if (StartGame.IsGameStarted)
            {
                _sound.Play();
            }
        }
    }
}