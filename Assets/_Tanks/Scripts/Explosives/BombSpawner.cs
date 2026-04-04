using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombSpawner : MonoBehaviour
{
    [SerializeField] private Bomb[] allBombs;
    [SerializeField] private float spawnDelay = 5f;

    private int activeBombIndex = -1;

    public void SpawnNextBomb()
    {
        SpawnNextRandom();
    }

    public void BombExploded()
    {
        if (activeBombIndex >= 0)
        {
            allBombs[activeBombIndex].OnExploded -= BombExploded;
            allBombs[activeBombIndex].gameObject.SetActive(false);
        }

        StartCoroutine(SpawnAfterDelay());
    }

    private IEnumerator SpawnAfterDelay()
    {
        yield return new WaitForSeconds(spawnDelay);
        SpawnNextRandom();
    }

    private void SpawnNextRandom()
    {
        if (allBombs.Length == 0) return;

        List<int> candidates = new List<int>();
        for (int i = 0; i < allBombs.Length; i++)
        {
            if (i != activeBombIndex)
                candidates.Add(i);
        }

        if (candidates.Count == 0)
            candidates.Add(activeBombIndex);

        int randomIndex = candidates[Random.Range(0, candidates.Count)];
        activeBombIndex = randomIndex;
        allBombs[activeBombIndex].gameObject.SetActive(true);

        allBombs[activeBombIndex].OnExploded += BombExploded;
    }

    public void ResetAndSpawn()
    {
        StopAllCoroutines();
        foreach (var bomb in allBombs)
            bomb.gameObject.SetActive(false);

        activeBombIndex = -1;
        SpawnNextRandom();
    }
}
