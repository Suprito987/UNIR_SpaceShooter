using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Esquinas")]
    [SerializeField] Transform TopLeft;
    [SerializeField] Transform BottonRight;

    [Space(5)]

    [Header("Valores")]
    [SerializeField] float EnemySpawnFrequency;

    [Space(5)]

    [Header("Enemigos")]
    [SerializeField] GameObject EnemyBaseP;


    void Start()
    {
        StartCoroutine(EnemySpawn());
    }

    IEnumerator EnemySpawn()
    {
        while (true)
        {
            yield return new WaitForSeconds(EnemySpawnFrequency);
            float randomX = Random.Range(TopLeft.position.x, BottonRight.position.x);
            float randomY = Random.Range(TopLeft.position.y, BottonRight.position.y);
            Vector2 randomPosition = new Vector2(randomX, randomY);
            Instantiate(EnemyBaseP, randomPosition, Quaternion.identity);
        }
        yield return null;
    }
}
