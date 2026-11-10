using UnityEngine;
using System.Collections;

public class SpawnManager_sc : MonoBehaviour
{
    [SerializeField] GameObject enemyContainer; // Düşmanların spawn edileceği boş GameObjecti buraya da tanımladım
    [SerializeField] GameObject[] enemyPrefabs; //dizi yaptıgım için birden fazla düşman prefabı ekleyebiliyorum :O
    [SerializeField] GameObject tripleShotBonusPrefab; 
    Vector2 spawnRangeX = new Vector2(-9.4f, 9.4f);
    [SerializeField] float spawnY = 7.5f;
    [SerializeField] Vector2 timeRange = new Vector2(1.0f, 2.0f); // Düşmanların kaç saniyede bir doğacağını belirler
    [SerializeField] int bonusWaitTime = 10;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpawnEnemyRoutine()); //Coroutine, bir fonksiyonun belirli bir süre boyunca çalışmasını sağlar. Bu sayede spawn işlemini sürekli olarak yapabiliriz.
        StartCoroutine(SpawnBonusRoutine());
    }

    IEnumerator SpawnEnemyRoutine()
    {
        while (GameObject.FindWithTag("Player") != null)
        {
            Vector3 position = new Vector3(Random.Range(spawnRangeX.x, spawnRangeX.y), spawnY, 0);
            GameObject newEnemy = Instantiate(enemyPrefabs[Random.Range(0, enemyPrefabs.Length)], position, Quaternion.identity);
            newEnemy.transform.parent = enemyContainer.transform;
            yield return new WaitForSeconds(Random.Range(timeRange.x, timeRange.y));
        }
    }

    IEnumerator SpawnBonusRoutine()
    {
        while (GameObject.FindWithTag("Player") != null)
        {
            Vector3 position = new Vector3(Random.Range(spawnRangeX.x, spawnRangeX.y), spawnY, 0);
            Instantiate(tripleShotBonusPrefab, position, Quaternion.identity);
            yield return new WaitForSeconds(bonusWaitTime);
        }
    }

    public void OnPlayerDeath()
    {
    }
}
