using UnityEngine;

public class LaserController : MonoBehaviour
{
    [SerializeField] float moveSpeed = 10f;
    [SerializeField] float destroyY = 6.4f;
    // Start fonksiyonuna gerek yok.
    void Update()
    {
        this.transform.Translate(Vector3.up * moveSpeed * Time.deltaTime);

        //lazer objesi ekranın üst sınırına ulaştığında yok et.
        if (this.transform.position.y > destroyY)
        {
            Destroy(this.gameObject);
        }
    }
}
