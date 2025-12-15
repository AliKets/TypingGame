using System.Collections;
using UnityEngine;

public class WorderSpawner : MonoBehaviour
{
    [SerializeField] protected GameObject worderPrefab;

    [SerializeField] protected float value;//could be the frequence, after how much time passed or event after certain amount of points
    [SerializeField] protected int spawnX;
    [SerializeField] protected int spawnY;
    [SerializeField] protected int totalAmountOfSpawnables;

    private int spawnedCount = 0;

    void Start()
    {
        StartCoroutine(spawn(value, worderPrefab));
    }
    private IEnumerator spawn(float val, GameObject worder)
    {
        while (spawnedCount < totalAmountOfSpawnables)
        {
            yield return new WaitForSeconds(val);

            Vector3 spawnPosition = new Vector3(Random.Range(spawnX - 250, spawnX + 250), spawnY, 1);
            Instantiate(worder, spawnPosition, Quaternion.identity);

            spawnedCount++;
        }
    }
}
