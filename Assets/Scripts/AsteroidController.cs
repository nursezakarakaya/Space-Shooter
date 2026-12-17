using UnityEngine;

public class AsteroidController : MonoBehaviour
{
    float rotateSpeed = 20.0f;
    [SerializeField] GameObject explosionPrefab;
    SpawnManager_sc sm;
    bool isDestroyed = false;

    void Start()
    {
        sm = GameObject.Find("SpawnManager").GetComponent<SpawnManager_sc>();
        if (sm == null)
        {
            Debug.LogError("AsteroidController: SpawnManager_sc sm is NULL.");
        }
    }

    void Update()
    {
        transform.Rotate(Vector3.forward * rotateSpeed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isDestroyed) return; //zaten yok olduysa tekrar yok etme
        if(other.tag == "Laser")
        {
            isDestroyed = true;
            Destroy(other.gameObject); //lazeri de yok ediyoz
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            sm.StartSpawning();
            Destroy(this.gameObject, 2.4f);
        }
    }
}
