using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[System.Serializable]
public class Wave
{
    public string waveName;
    public int numberEnemy;
    public EnemyProperty[] typeEnemies;
    public float spawnInterval;
}

[System.Serializable]
public class EnemyProperty
{
    public GameObject EnemyPrefab;
    public float Health;
}

public class WaveSpawner : MonoBehaviour
{
    public Wave[] waves;
    public Transform[] spawnPoints;

    private Wave currentWave;
    private int currentWaveNumber;

    private bool canSpawn = true;
    private bool canAnimate = false;
    private float nextSpawnTime;

    [SerializeField] GameObject nextSpawnButton;
    [SerializeField] GameObject finalSpawnButton;

    private void Start()
    {
        nextSpawnButton.gameObject.SetActive(false);
    }

    private void Update()
    {
        currentWave = waves[currentWaveNumber];
        SpawnWave();
        GameObject[] totalEnemies = GameObject.FindGameObjectsWithTag("Enemy");
        if (totalEnemies.Length == 0)
        {
            if (currentWaveNumber + 1 != waves.Length)
            {
                if (canAnimate)
                {
                    if(currentWaveNumber == 6)
                    {
                        finalSpawnButton.gameObject.SetActive(true);
                        nextSpawnButton.gameObject.SetActive(false);
                    }
                    else
                    {
                        nextSpawnButton.gameObject.SetActive(true);
                    }
                    

                }

            }
            else
            {
                SceneManager.LoadScene(2);
            }


        }

    }

    public void SpawnNextWave()
    {
        currentWaveNumber++;
        canSpawn = true;
    }

    void SpawnWave()
    {
        if (canSpawn && nextSpawnTime < Time.time)
        {
            EnemyProperty randomEnemy = currentWave.typeEnemies[Random.Range(0, currentWave.typeEnemies.Length)];
            Transform randomPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
            GameObject enemyHealth = Instantiate(randomEnemy.EnemyPrefab, randomPoint.position, Quaternion.identity);
            enemyHealth.GetComponent<EnemyHealth>().SetHealth(randomEnemy.Health);
            currentWave.numberEnemy--;
            nextSpawnTime = Time.time + currentWave.spawnInterval;

            if (currentWave.numberEnemy == 0)
            {
                canSpawn = false;
                canAnimate = true;
            }
        }

    }
}
