using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveCreateGrinch : MonoBehaviour
{
    // private float waitTime = Random.Range(1f, 2f);
    public GameObject grinchPrefab;
    private bool isSpawned = false; // куратина с генерацией префаба

    void Update()
    {
        if (StartGame.IsGameStarted && !isSpawned)
        {
            isSpawned = true;
            StartCoroutine(Spawn());
        }
        //
        // if (!isSpawned)
        // {
        //     isSpawned = true;
        //     StartCoroutine(Spawn());
        // }
    }

    IEnumerator Spawn()
    {
        while (true)
        {
            if(!StartGame.IsGameStarted) break;

            Instantiate(grinchPrefab, new Vector2(14.5f, Random.Range(4.5f, -4.5f)), Quaternion.identity);
            float waitTime = Random.Range(3f, 5f);
            yield return new WaitForSeconds(waitTime);
        }
    }
}
