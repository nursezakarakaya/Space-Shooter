using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [SerializeField] float moveSpeed = 4.0f;
    // [SerializeField] Vector2 spawnRangeX = new Vector2(-9.4f, 9.4f); //bir random fonksiyonu verirkenverdiğimiz aralık
    [SerializeField] float bottomY = -5.5f;
    // [SerializeField] float respawnY = 7.5f;

    // Update is called once per frame
    void Update()
    {
        this.transform.Translate(Vector3.down * moveSpeed * Time.deltaTime); // Vector3.down bir birim aşağı hareket ettirir.
        HandleBottomBoundary();
    }

    void HandleBottomBoundary()
    {
        // Artık SpawnManager olduğu için alt sınırdan çıkan düşman silinmeli
        if (transform.position.y < bottomY)
        {
            Destroy(gameObject);
        }

        /*
        if(this.transform.position.y > bottomY)
        {
            return;
        }
        if (this.transform.position.y < bottomY)
        {
            float randomX = Random.Range(spawnRangeX.x, spawnRangeX.y); //random bir x değeri verir.
            this.transform.position = new Vector3(randomX, respawnY, this.transform.position.z);
        } */
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            //damage player and destroy self
            Debug.Log("Enemy hit player!");
            PlayerController pController = other.GetComponent<PlayerController>();
            pController.TakeDamage();
            Destroy(this.gameObject);
        }
        else if(other.CompareTag("Laser"))
        {
            Debug.Log("Enemy hit with laser!");
            Destroy(other.gameObject); //lazeri de yok ediyoz
            Destroy(gameObject);
        }
    }
}
