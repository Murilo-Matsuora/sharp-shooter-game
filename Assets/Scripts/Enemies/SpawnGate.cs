using System.Collections;
using UnityEngine;

public class SpawnGate : MonoBehaviour
{
    [SerializeField] GameObject robotPrefab;
    [SerializeField] float spawnTime = 5f;
    [SerializeField] Transform spawnPoint;

    PlayerHealth player;

    void Start()
    {
        player = FindFirstObjectByType<PlayerHealth>();
        StartCoroutine(SpawnRobotsRoutine());
    }

    IEnumerator SpawnRobotsRoutine()
    {
        while (player)
        {
            yield return new WaitForSeconds(spawnTime);
            if (player)
            {
                Instantiate(robotPrefab, spawnPoint.position, Quaternion.identity);
            }
        }

    }

}
