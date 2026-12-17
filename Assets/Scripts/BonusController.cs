using UnityEngine;

public class BonusController : MonoBehaviour
{
    [SerializeField] float moveSpeed = 4.0f;
    [SerializeField] float bottomY = -5.5f;
    [SerializeField] int bonusID; // 0: Triple Shot, 1: Speed Boost, 2: Shield
    [SerializeField] AudioClip AudioClip;

    void Update()
    {
        this.transform.Translate(Vector3.down * moveSpeed * Time.deltaTime);
        HandleBottomBoundary();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {            
            PlayerController pc;
            pc = other.transform.GetComponent<PlayerController>();

            //triple shot etkinleştir
            if (pc != null)
            {
                if(bonusID == 0)      pc.enableTripleShot();
                else if(bonusID == 1) pc.enableSpeedBoost();
                else if(bonusID == 2) pc.enableShield();
            }
            
            AudioSource.PlayClipAtPoint(AudioClip, Camera.main.transform.position); //sen kimsin? ben kiminim? ben kimim? sen kimsin? ben kiminim? ben kimim?
            Destroy(this.gameObject);
        }
    }

    void HandleBottomBoundary()
    {
        if (this.transform.position.y < bottomY)
        {
            Destroy(this.gameObject);
        }
    }
}
