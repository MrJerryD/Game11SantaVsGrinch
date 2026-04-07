using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveCreateRocks : MonoBehaviour
{
    // private float waitTime = Random.Range(1f, 2f);
    public GameObject rockPrefab;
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

            Instantiate(rockPrefab, new Vector2(12.5f, Random.Range(4.5f, -4.5f)), Quaternion.identity);
            float waitTime = Random.Range(1f, 2f);
            yield return new WaitForSeconds(waitTime);
        }
    }
}