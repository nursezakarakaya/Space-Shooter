using UnityEngine;

public class AsteroidController : MonoBehaviour
{
    float rotateSpeed = 20.0f;
    [SerializeField] GameObject explosionPrefab;

    void Update()
    {
        transform.Rotate(Vector3.forward * rotateSpeed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag == "Laser")
        {
            Destroy(other.gameObject); //lazeri de yok ediyoz
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            Destroy(this.gameObject, 2.4f);
        }
    }
}
