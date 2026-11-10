using UnityEngine;

public class BonusController : MonoBehaviour
{
    [SerializeField] float moveSpeed = 4.0f;
    [SerializeField] float bottomY = -5.5f;

    void Start()
    {
        
    }

    void Update()
    {
        this.transform.Translate(Vector3.down * moveSpeed * Time.deltaTime);
        HandleBottomBoundary();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            //triple shot etkinleştir
            PlayerController pc;
            pc = other.transform.GetComponent<PlayerController>();
            if (pc != null)
            {
                pc.enableTripleShot();
            }
            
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
