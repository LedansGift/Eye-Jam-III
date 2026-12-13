using System.Collections;
using UnityEngine;

public class EnthrallMinigameSpawner : MonoBehaviour
{
    private bool spawnerActive = false;

    private int targetIndex = 0;

    private EnthrallMinigameManager minigameManager;

    [SerializeField]
    private float minSpawnDelay = 2f;

    [SerializeField]
    private float maxSpawnDelay = 5f;

    [SerializeField]
    private EnthrallTarget[] availableTargets;

    [SerializeField]
    private Transform[] spawnPoints;

    public void SetupSpawner(EnthrallMinigameManager minigameManager)
    {
        this.minigameManager = minigameManager;

        foreach (EnthrallTarget target in availableTargets)
        {
            target.SetupTarget(this);
        }

        targetIndex = Random.Range(0, availableTargets.Length);
    }

    public void TargetEnthralled(bool hostileTarget)
    {
        minigameManager.EnthrallTarget(hostileTarget);
    }

    private void SpawnTarget()
    {
        if (!spawnerActive)
        {
            return;
        }

        Vector3 spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)].position;
        Vector2 moveDirection = Vector2.right;

        if (spawnPoint.x > 0f)
        {
            moveDirection = Vector2.left;
        }

        availableTargets[targetIndex].ActivateTarget(spawnPoint, moveDirection);

        targetIndex = (int)AdditionalMath.Modulus(targetIndex + 1, availableTargets.Length);
    }

    private IEnumerator SpawnerLoop(float spawnDelay)
    {
        yield return new WaitForSeconds(spawnDelay);

        SpawnTarget();

        float randomSpawnDelay = Random.Range(minSpawnDelay, maxSpawnDelay);
        StartCoroutine(SpawnerLoop(randomSpawnDelay));
    }

    public void StartSpawner()
    {
        spawnerActive = true;
        StartCoroutine(SpawnerLoop(minSpawnDelay));
    }

    public void StopSpawner()
    {
        spawnerActive = false;
        StopAllCoroutines();
    }

    public void CleanupSpawner()
    {
        foreach (EnthrallTarget target in availableTargets)
        {
            target.CleanupTarget();
        }
    }
}
