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
        this.transform.Translate(Vector3.down * moveSpeed * Time.deltaTime); // Vector3.down bir birim aşağı hareket ettirir.
        HandleBottomBoundary();
    }

    void HandleBottomBoundary()
    {
        // Artık SpawnManager olduğu için alt sınırdan çıkan düşman silinmeli
        if (this.transform.position.y < bottomY)
        {
            Destroy(this.gameObject);
        }
    }
}
