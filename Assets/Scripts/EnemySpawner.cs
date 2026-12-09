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
    [SerializeField] GameObject EnemyLateralP;
    [SerializeField] GameObject EnemyKamikazeP;

    private int enemiesSpawned;


    void Start()
    {
        enemiesSpawned = 0;
        StartCoroutine(EnemySpawn());
    }

    IEnumerator EnemySpawn()
    {
        GameObject EnemySpawned = EnemyBaseP;
        while (true)
        {
            yield return new WaitForSeconds(EnemySpawnFrequency);
            float randomX = Random.Range(TopLeft.position.x, BottonRight.position.x);
            float randomY = Random.Range(TopLeft.position.y, BottonRight.position.y);
            Vector2 randomPosition = new Vector2(randomX, randomY);

            // Esto sería más lindo y escalable usando listas y otros métodos :P
            if (enemiesSpawned < 10) EnemySpawned = EnemyBaseP;
            else if (enemiesSpawned >= 10 && enemiesSpawned < 20)
            {
                int EnemySelect = Random.Range(1, 3);
                if (EnemySelect == 1) { EnemySpawned = EnemyBaseP; }
                else EnemySpawned = EnemyLateralP;
            }
            else
            {
                int EnemySelect = Random.Range(1, 4);
                if (EnemySelect == 1) { EnemySpawned = EnemyBaseP; }
                else if (EnemySelect == 2) EnemySpawned = EnemyLateralP;
                else EnemySpawned = EnemyKamikazeP;
            }

            Instantiate(EnemySpawned, randomPosition, Quaternion.identity);
            enemiesSpawned += 1;
        }
        //yield return null; // Si me da tiempo me gustaría quitar el spawn de enemigos en cierto punto
                           // con la condición del bucle para que aparezca un jefe
    }
}
