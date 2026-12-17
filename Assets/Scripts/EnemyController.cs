using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [SerializeField] float moveSpeed = 4.0f;
    // [SerializeField] Vector2 spawnRangeX = new Vector2(-9.4f, 9.4f); //bir random fonksiyonu verirkenverdiğimiz aralık
    [SerializeField] float bottomY = -5.5f;
    // [SerializeField] float respawnY = 7.5f;
    PlayerController pc;
    int hitpoints = 10;

    Animator anim;
    AudioSource audioSource;

    void Start()
    {
        pc = GameObject.Find("Player").GetComponent<PlayerController>();
        audioSource = GetComponent<AudioSource>();
        anim = GetComponent<Animator>();
        if (anim == null)
        {
            Debug.LogError("EnemyController::Start anim is null.");
        }
    }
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
            //PlayerController pc = other.GetComponent<PlayerController>();
            GetComponent<Collider2D>().enabled = false; // Collider'ı kapatarak tekrar çarpışmayı ve sesin tekrar çalmasını engelliyoruz
            pc.TakeDamage();
            audioSource.Play();
            moveSpeed = 0;
            anim.SetTrigger("OnEnemyDeath"); //animasyon tetiklenir
            Destroy(this.gameObject, 1.5f);
        }
        else if(other.CompareTag("Laser"))
        {
            if (pc != null)
            {
                pc.AddScore(hitpoints); //skor ekle
            }

            GetComponent<Collider2D>().enabled = false; // Collider'ı kapatarak tekrar çarpışmayı ve sesin tekrar çalmasını engelliyoruz
            anim.SetTrigger("OnEnemyDeath"); //animasyon tetiklenir
            moveSpeed = 0;
            Destroy(other.gameObject); //lazeri de yok ediyoz
            audioSource.Play();
            Destroy(gameObject, 1.5f);
        }
    }
}
