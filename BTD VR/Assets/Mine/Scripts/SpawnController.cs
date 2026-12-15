using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnController : MonoBehaviour
{
    [SerializeField] private GameObject enemy;
    [SerializeField] private List<GameObject> spawnPoints;
    
    public float SpawnDelay { get; set; }

    public bool Spawning { get; private set; } = false;

    private void Start()
    {
        //StartCoroutine(SpawnLoop());
    }

    private IEnumerator SpawnLoop(int spawnAmount)
    {
        int spawned = 0;
        while (spawned < spawnAmount)
        {
            if (GameManager.instance.Lost) yield break;

            int spawnPoint = Random.Range(0, spawnPoints.Count);

            Instantiate(enemy, spawnPoints[spawnPoint].transform.position, transform.rotation);

            spawned++;

            yield return new WaitForSeconds(SpawnDelay);
        }
        Spawning = false;
    }

    public void StartSpawning(int spawnAmount)
    {
        Spawning = true;
        StartCoroutine(SpawnLoop(spawnAmount));
    }
}
