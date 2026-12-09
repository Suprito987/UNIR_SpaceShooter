using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using static Unity.Tutorials.Editor.RichTextParser;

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
    private int previousDifficulty;
    public int DifficultyLevel;
    private TMP_Text TextDifficulty;


    void Start()
    {
        enemiesSpawned = 0;
        DifficultyLevel = 0;
        previousDifficulty = 0;
        TextDifficulty = GameObject.Find("TextDifficulty").GetComponent<TMP_Text>();
        StartCoroutine(EnemySpawn());
    }

    private void CheckDifficulty()
    { // Cada diez enemigos, la velocidad de spawn es un 10% más rápida
        DifficultyLevel = (int)enemiesSpawned / 20;
        if (previousDifficulty != DifficultyLevel)
        {
            previousDifficulty = DifficultyLevel;
            EnemySpawnFrequency = EnemySpawnFrequency * 0.9f;
            TextDifficulty.text = (DifficultyLevel + 1).ToString();
        }
    } // No he encontrado una fórmula satisfactoria para hacerlo más lindo :P
    // Lo negativo es que se vuelve injugable pasado cierto tiempo

    IEnumerator EnemySpawn()
    {
        GameObject EnemySpawned;
        while (true)
        {
            yield return new WaitForSeconds(EnemySpawnFrequency);
            float randomX = Random.Range(TopLeft.position.x, BottonRight.position.x);
            float randomY = Random.Range(TopLeft.position.y, BottonRight.position.y);
            Vector2 randomPosition = new (randomX, randomY);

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
            CheckDifficulty();
        }
        //yield return null; // Si me da tiempo me gustaría quitar el spawn de enemigos en cierto punto
                           // con la condición del bucle para que aparezca un jefe
    }
}
