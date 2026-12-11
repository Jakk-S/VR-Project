using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnController : MonoBehaviour
{
    [SerializeField] private GameObject enemy;
    [SerializeField] private List<GameObject> spawnPoints;
    [SerializeField] private float SpawnDelay = 3f;

    private void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            int spawnPoint = Random.Range(0, spawnPoints.Count);

            Instantiate(enemy, spawnPoints[spawnPoint].transform.position, transform.rotation);

            yield return new WaitForSeconds(SpawnDelay);
        }
    }
}
