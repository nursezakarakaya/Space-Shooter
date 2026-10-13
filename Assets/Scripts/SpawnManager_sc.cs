using UnityEngine;
using System.Collections;

public class SpawnManager_sc : MonoBehaviour
{
    [SerializeField] GameObject[] enemyPrefabs;
    Vector2 spawnRangeX = new Vector2(-9.4f, 9.4f);
    [SerializeField] float spawnY = 5.5f;
    [SerializeField] Vector2 timeRange = new Vector2(1.0f, 2.0f); // Düşmanların kaç saniyede bir doğacağını belirler

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpawnRoutine()); //Coroutine, bir fonksiyonun belirli bir süre boyunca çalışmasını sağlar. Bu sayede spawn işlemini sürekli olarak yapabiliriz.
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator SpawnRoutine()
    {
        while (GameObject.FindWithTag("Player") != null)
        {
            Vector3 position = new Vector3(Random.Range(spawnRangeX.x, spawnRangeX.y), spawnY, 0);
            Instantiate(enemyPrefabs[Random.Range(0, enemyPrefabs.Length)], position, Quaternion.identity);
            yield return new WaitForSeconds(Random.Range(timeRange.x, timeRange.y));
        }
    }
}
